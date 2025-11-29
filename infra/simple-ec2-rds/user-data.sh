#!/bin/bash

# RoomixOS EC2 Bootstrap Script
# This script runs automatically when the EC2 instance starts

set -e

# Redirect output to log file
exec > >(tee /var/log/roomixos-bootstrap.log) 2>&1

echo "🚀 Starting RoomixOS bootstrap at $(date)"

# Variables from Terraform
DOMAIN_NAME="${domain_name}"
DB_ENDPOINT="${db_endpoint}"
DB_NAME="${db_name}"
DB_USERNAME="${db_username}"
DB_PASSWORD="${db_password}"
JWT_SECRET="${jwt_secret}"
SSL_EMAIL="${ssl_email}"
AWS_REGION="${aws_region}"
S3_BUCKET_NAME="${s3_bucket_name}"
ENVIRONMENT="${environment}"

# Update system
echo "📦 Updating system packages..."
apt update && apt upgrade -y

# Install required packages
echo "🔧 Installing required packages..."
apt install -y \
    curl \
    wget \
    git \
    unzip \
    software-properties-common \
    apt-transport-https \
    ca-certificates \
    gnupg \
    lsb-release \
    nginx \
    ufw

# Install Docker
echo "🐳 Installing Docker..."
curl -fsSL https://get.docker.com | sh
usermod -aG docker ubuntu
systemctl enable docker
systemctl start docker

# Install Docker Compose
echo "📦 Installing Docker Compose..."
curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
chmod +x /usr/local/bin/docker-compose

# Install Certbot
echo "🔒 Installing Certbot..."
snap install core; snap refresh core
snap install --classic certbot
ln -sf /snap/bin/certbot /usr/bin/certbot

# Configure firewall
echo "🔥 Configuring firewall..."
ufw --force reset
ufw default deny incoming
ufw default allow outgoing
ufw allow 22/tcp    # SSH
ufw allow 80/tcp    # HTTP
ufw allow 443/tcp   # HTTPS
ufw --force enable

# Create application directory
echo "📁 Setting up application directory..."
mkdir -p /opt/roomixos
cd /opt/roomixos

# Create environment file
echo "⚙️ Creating environment configuration..."
cat > .env.production << EOF
DOMAIN_NAME=$DOMAIN_NAME
RDS_ENDPOINT=$DB_ENDPOINT
DB_NAME=$DB_NAME
DB_USERNAME=$DB_USERNAME
DB_PASSWORD=$DB_PASSWORD
JWT_SECRET_KEY=$JWT_SECRET
JWT_ISSUER=RoomixOS-Production
JWT_AUDIENCE=RoomixOS-API-Production
JWT_EXPIRY_MINUTES=60
JWT_REFRESH_EXPIRY_DAYS=30
AWS_REGION=$AWS_REGION
S3_BUCKET_NAME=$S3_BUCKET_NAME
SSL_EMAIL=$SSL_EMAIL
EOF

# Create docker-compose file
echo "🐳 Creating Docker Compose configuration..."
# Use unquoted EOF to allow variable expansion (${domain_name}, ${db_endpoint}, ${s3_bucket_name}, etc.)
cat > docker-compose.yml << EOF
version: '3.8'

services:
  roomixos-ui:
    image: roomixos-ui:latest
    container_name: roomixos-ui
    restart: unless-stopped
    ports:
      - "80:80"
    environment:
      - API_BASE_URL=/api
      - GUEST_APP_URL=http://${domain_name}
    depends_on:
      - roomixos-api
    networks:
      - app-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost/health"]
      interval: 30s
      timeout: 10s
      retries: 3

  roomixos-api:
    image: roomixos-api:latest
    container_name: roomixos-api
    restart: unless-stopped
    ports:
      - "127.0.0.1:8080:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
      - ConnectionStrings__DefaultConnection=Host=${db_endpoint};Database=${db_name};Username=${db_username};Password=${db_password};Port=5432;SSL Mode=Require;Trust Server Certificate=true
      - JWT__SecretKey=${jwt_secret}
      - JWT__Issuer=RoomixOS-Production
      - JWT__Audience=RoomixOS-API-Production
      - JWT__ExpiryInMinutes=60
      - JWT__RefreshTokenExpiryInDays=30
      - CORS__Origins__0=http://${domain_name}
      - GuestApp__BaseUrl=http://${domain_name}
      - AWS__S3__BucketName=${s3_bucket_name}
      - AWS__S3__Region=${aws_region}
    volumes:
      - ./logs/api:/app/logs
    networks:
      - app-network
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3

networks:
  app-network:
    driver: bridge
EOF

# Configure nginx
echo "🌐 Configuring Nginx..."
if [[ "$DOMAIN_NAME" == "ec2-instance" ]]; then
    # Use default configuration for AWS default domain
    cat > /etc/nginx/sites-available/roomixos << 'EOF'
server {
    listen 80 default_server;
    server_name _;
    
    location / {
        proxy_pass http://localhost:8080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
    
    location /api/ {
        proxy_pass http://localhost:8080/api/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
    
    location /swagger/ {
        proxy_pass http://localhost:8080/swagger/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
    
    location /health {
        return 200 'OK';
        add_header Content-Type text/plain;
    }
}
EOF
else
    # Custom domain configuration
    cat > /etc/nginx/sites-available/roomixos << EOF
server {
    listen 80;
    server_name $DOMAIN_NAME;
    
    location / {
        proxy_pass http://localhost:8080;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
    
    location /api/ {
        proxy_pass http://localhost:8080/api/;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
    
    location /swagger/ {
        proxy_pass http://localhost:8080/swagger/;
        proxy_set_header Host \$host;
        proxy_set_header X-Real-IP \$remote_addr;
        proxy_set_header X-Forwarded-For \$proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto \$scheme;
    }
}
EOF
fi

# Enable nginx site
ln -sf /etc/nginx/sites-available/roomixos /etc/nginx/sites-enabled/
rm -f /etc/nginx/sites-enabled/default
nginx -t
systemctl restart nginx

# Create placeholder Docker images (will be replaced with actual deployment)
echo "📦 Creating placeholder Docker images..."
echo 'FROM nginx:alpine
COPY <<EOF /usr/share/nginx/html/index.html
<html>
<body>
<h1>RoomixOS is starting...</h1>
<p>Please wait while the application is being deployed.</p>
</body>
</html>
EOF
' | docker build -t roomixos-ui:latest -f- .

echo 'FROM ubuntu:22.04
RUN apt-get update && apt-get install -y curl
EXPOSE 8080
COPY <<EOF /start.sh
#!/bin/bash
echo "RoomixOS API starting..."
while true; do
  echo "HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\n\r\nAPI starting..." | nc -l -p 8080 -q 1
done
EOF
RUN chmod +x /start.sh
CMD ["/start.sh"]
' | docker build -t roomixos-api:latest -f- .

# Start services
echo "🚀 Starting services..."
docker-compose --env-file .env.production up -d

# Create monitoring script
echo "📊 Creating monitoring script..."
cat > /usr/local/bin/roomixos-status.sh << 'EOF'
#!/bin/bash
echo "=== RoomixOS Status ==="
echo "Date: $(date)"
echo ""
echo "Docker containers:"
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"
echo ""
echo "System resources:"
echo "Memory: $(free -h | awk 'NR==2{printf "%.1f%%", $3*100/$2 }')"
echo "Disk: $(df -h / | awk 'NR==2{print $5}')"
echo "Load: $(uptime | awk -F'load average:' '{ print $2 }')"
echo ""
echo "Service health:"
curl -s http://localhost:8080/health > /dev/null && echo "✅ API: Healthy" || echo "❌ API: Down"
curl -s http://localhost/health > /dev/null && echo "✅ UI: Healthy" || echo "❌ UI: Down"
EOF

chmod +x /usr/local/bin/roomixos-status.sh

# Create deployment script for actual application
echo "📝 Creating deployment script..."
cat > /usr/local/bin/deploy-roomixos.sh << 'EOF'
#!/bin/bash
set -e

echo "🚀 Deploying RoomixOS application..."

cd /opt/roomixos

# Check if git repo exists
if [ ! -d ".git" ]; then
    echo "📥 Cloning RoomixOS repository..."
    # You'll need to replace this with your actual repository
    # git clone https://github.com/your-username/RoomixOS-dev.git .
    echo "⚠️  Please clone your RoomixOS repository to /opt/roomixos"
    echo "   Example: git clone https://github.com/your-username/RoomixOS-dev.git ."
    exit 1
fi

# Pull latest changes
echo "📥 Pulling latest changes..."
git pull

# Build and deploy
echo "🏗️ Building and deploying containers..."
docker-compose --env-file .env.production down
docker-compose --env-file .env.production build --no-cache
docker-compose --env-file .env.production up -d

echo "✅ Deployment completed!"
EOF

chmod +x /usr/local/bin/deploy-roomixos.sh

# Set up SSL certificate (skip for default domain)
echo "🔒 Setting up SSL certificate..."
if [[ "$DOMAIN_NAME" == "ec2-instance" ]]; then
    echo "⏭️ Skipping SSL setup - using default domain"
    echo "Your application will be available at: http://\$(curl -s http://checkip.amazonaws.com/)"
else
cat > /usr/local/bin/setup-ssl.sh << EOF
#!/bin/bash
set -e

echo "🔒 Setting up SSL certificate for $DOMAIN_NAME..."

# Wait for domain to point to this server
echo "⏳ Waiting for DNS propagation..."
while ! nslookup $DOMAIN_NAME | grep -q "\$(curl -s http://checkip.amazonaws.com/)"; do
    echo "Waiting for domain $DOMAIN_NAME to point to this server..."
    sleep 30
done

echo "✅ Domain is pointing to this server, requesting SSL certificate..."

# Request SSL certificate
certbot --nginx -d $DOMAIN_NAME --non-interactive --agree-tos --email $SSL_EMAIL

# Set up auto-renewal
(crontab -l 2>/dev/null; echo "0 2 * * * /usr/bin/certbot renew --quiet && systemctl reload nginx") | crontab -

echo "✅ SSL certificate installed and auto-renewal configured"
EOF

chmod +x /usr/local/bin/setup-ssl.sh

# Run SSL setup in background
nohup /usr/local/bin/setup-ssl.sh > /var/log/ssl-setup.log 2>&1 &
fi

# Set up log rotation
echo "📝 Setting up log rotation..."
cat > /etc/logrotate.d/roomixos << 'EOF'
/opt/roomixos/logs/*.log {
    daily
    rotate 30
    compress
    delaycompress
    missingok
    notifempty
    copytruncate
}
EOF

# Change ownership
chown -R ubuntu:ubuntu /opt/roomixos

echo "✅ Bootstrap completed at $(date)"
echo "🌐 Your server is ready! Next steps:"
echo "1. Point your domain $DOMAIN_NAME to this server's IP"
echo "2. Clone your RoomixOS repository to /opt/roomixos"
echo "3. Run: sudo /usr/local/bin/deploy-roomixos.sh"
echo "4. Check status: sudo /usr/local/bin/roomixos-status.sh"
echo ""
echo "📋 Logs:"
echo "- Bootstrap: /var/log/roomixos-bootstrap.log"
echo "- SSL setup: /var/log/ssl-setup.log"
echo "- Application: /opt/roomixos/logs/"