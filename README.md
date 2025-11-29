# RoomixOS - QR-Code Based Hotel Guest Services Platform

[![🚀 CI/CD Pipeline](https://github.com/YOUR_USERNAME/RoomixOS/actions/workflows/deploy.yml/badge.svg)](https://github.com/YOUR_USERNAME/RoomixOS/actions/workflows/deploy.yml)
[![🔍 PR Validation](https://github.com/YOUR_USERNAME/RoomixOS/actions/workflows/pr-check.yml/badge.svg)](https://github.com/YOUR_USERNAME/RoomixOS/actions/workflows/pr-check.yml)

RoomixOS is a modern hotel management platform that provides QR-code-based guest services with a modular, multi-tenant architecture.

## 🏗️ Architecture

- **Backend**: ASP.NET Core, Entity Framework, PostgreSQL
- **Frontend**: Angular 17, NgRx, TypeScript  
- **Infrastructure**: AWS (EC2, RDS, ECR, S3)
- **Containers**: Docker with multi-stage builds
- **Deployment**: Automated scripts with Terraform

## 🚀 Quick Deployment

> 📖 **For detailed deployment instructions, see [DEPLOYMENT.md](./DEPLOYMENT.md)**

### Option 1: GitHub Actions CI/CD (Recommended)

1. **Setup GitHub repository** (one-time):
   ```bash
   # Follow the setup guide
   cat GITHUB_SETUP.md
   ```

2. **Automatic deployment**:
   ```bash
   # Simply push code to main branch
   git add .
   git commit -m "feat: new feature"
   git push origin main
   
   # GitHub Actions will automatically:
   # ✅ Build and test
   # ✅ Build Docker images
   # ✅ Deploy to production
   # ✅ Verify deployment
   ```

### Option 2: Manual Deployment

**Prerequisites:**
1. **Docker Desktop** - Running and logged in
2. **AWS CLI** - Configured with credentials (`aws configure`)  
3. **SSH Key** - For server access (adjust path in script if needed)

**Commands:**
```bash
# Full deployment (build, push, deploy, verify)
./scripts/deploy.sh

# Or step by step:
./scripts/deploy.sh build    # Build containers only
./scripts/deploy.sh push     # Push to ECR only  
./scripts/deploy.sh verify   # Verify deployment only
```

### What the Script Does

1. ✅ **Builds** Docker containers with correct platform (`linux/amd64`)
2. ✅ **Pushes** to AWS ECR registry
3. ✅ **Deploys** to production server via SSH
4. ✅ **Verifies** deployment health
5. ✅ **Reports** success/failure with troubleshooting info

## 🌐 Access Your Application

- **Application**: http://15.207.187.124
- **Admin Login**: `admin@roomixos.com` / `Admin123!`
- **API Health**: http://15.207.187.124/health

## 🛠️ Development

### Local Development

#### Generate API Client

Before running the frontend, generate the API client from the OpenAPI specification:

```bash
# Generate OpenAPI spec (from solution root)
./scripts/generate-api-spec.sh

# Generate TypeScript client (from frontend directory)
cd src/RoomixOS.Web
yarn generate:api:file
```

#### Run Development Servers

```bash
# Start frontend
cd src/RoomixOS.Web
yarn install
yarn start

# In another terminal - Start API
cd src/RoomixOS.Api  
dotnet run
```

### Project Structure

```
RoomixOS/
├── src/
│   ├── RoomixOS.Api/           # ASP.NET Core API
│   ├── RoomixOS.Application/   # Business Logic
│   ├── RoomixOS.Domain/        # Domain Models
│   ├── RoomixOS.Infrastructure/ # Data Access
│   └── RoomixOS.Web/           # Angular Frontend
├── infra/                      # Terraform Infrastructure
├── scripts/                    # Deployment Scripts
└── tests/                      # Test Suites
```

## 📖 Documentation

- **[DEPLOYMENT.md](./DEPLOYMENT.md)**: Complete deployment guide with AWS infrastructure setup, CI/CD pipeline, and troubleshooting
- **[GITHUB_SETUP.md](./GITHUB_SETUP.md)**: GitHub repository configuration for CI/CD

## 🔧 Infrastructure Management

### Deploy Infrastructure (One-time setup)

```bash
cd infra/simple-ec2-rds
terraform init
terraform plan
terraform apply
```

### Destroy Infrastructure

```bash
cd infra/simple-ec2-rds
terraform destroy
```

**⚠️ Warning**: This will delete all AWS resources and data!

## 🐛 Troubleshooting

### View Container Logs

```bash
# API logs
ssh ubuntu@15.207.187.124 'docker logs roomixos-api'

# UI logs  
ssh ubuntu@15.207.187.124 'docker logs roomixos-ui'

# Container status
ssh ubuntu@15.207.187.124 'docker ps'
```

### Common Issues

**Docker Platform Issues**: Script automatically uses `--platform linux/amd64`

**API Configuration Issues**: Check `/opt/roomixos/docker-compose.yml` on server

**SSH Key Issues**: Update `SSH_KEY_PATH` in `scripts/deploy.sh`

## 📊 Current Deployment

- **Server**: EC2 t3.micro (15.207.187.124)
- **Database**: RDS PostgreSQL db.t3.micro  
- **Registry**: AWS ECR (ap-south-1)
- **Cost**: ~$30/month

## 🔒 Security

- All sensitive files excluded from Git (`.env.production*`, `*.tfvars`, `*.pem`)
- Database uses SSL connections
- JWT authentication with secure secrets
- NGINX reverse proxy with security headers

## 📚 Features

- Multi-tenant architecture
- Role-based access control
- QR code guest services
- Restaurant management
- Staff management  
- Subscription management
- Real-time notifications (planned)

## 📊 Monitoring & Operations

### Deployment Monitoring

```bash
# Full system monitoring dashboard
./scripts/monitor-deployment.sh

# Specific monitoring commands:
./scripts/monitor-deployment.sh github      # GitHub Actions status
./scripts/monitor-deployment.sh health      # System health checks
./scripts/monitor-deployment.sh containers  # Docker container status
./scripts/monitor-deployment.sh logs        # Recent application logs
./scripts/monitor-deployment.sh performance # Performance metrics

# Continuous monitoring
watch -n 30 ./scripts/monitor-deployment.sh health
```

### Deployment Rollback

```bash
# Quick rollback to previous version
./scripts/rollback.sh quick

# Interactive rollback (choose specific version)
./scripts/rollback.sh interactive

# Emergency rollback to last stable version
./scripts/rollback.sh emergency

# Check current deployment status
./scripts/rollback.sh status

# List available versions
./scripts/rollback.sh tags
```

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/RoomixOS.Application.Tests/
```

## 📝 Notes

- Database migrations run automatically on startup
- Admin user created during first deployment
- Professional subscription package pre-configured
- NGINX handles SSL termination and reverse proxy