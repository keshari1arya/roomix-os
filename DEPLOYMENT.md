# RoomixOS Deployment Guide

Complete guide for deploying RoomixOS to AWS infrastructure with automated CI/CD pipeline.

## Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Infrastructure Setup](#infrastructure-setup)
- [CI/CD Pipeline](#cicd-pipeline)
- [Local Development](#local-development)
- [Deployment Process](#deployment-process)
- [Troubleshooting](#troubleshooting)

## Overview

RoomixOS deployment uses:
- **AWS EC2**: Single instance running both frontend and backend
- **AWS RDS**: PostgreSQL database
- **AWS S3**: Asset storage for uploaded files
- **Nginx**: Reverse proxy serving frontend and proxying API requests
- **Docker**: Containerized application
- **GitHub Actions**: Automated CI/CD pipeline

## Architecture

```
┌─────────────────────────────────────────┐
│         AWS EC2 Instance                │
│  ┌───────────────────────────────────┐  │
│  │     Nginx (Port 80/443)           │  │
│  │  ┌──────────┐    ┌─────────────┐ │  │
│  │  │ Angular  │    │  API Proxy  │ │  │
│  │  │  (FE)    │    │  /api/*     │ │  │
│  │  └──────────┘    └─────────────┘ │  │
│  └───────────────────────────────────┘  │
│  ┌───────────────────────────────────┐  │
│  │  Docker Containers                │  │
│  │  • roomixos-ui:80                 │  │
│  │  • roomixos-api:8080              │  │
│  └───────────────────────────────────┘  │
└─────────────────────────────────────────┘
           │                    │
           │ IAM Role           │ PostgreSQL
           ▼                    ▼
┌──────────────────┐   ┌──────────────────┐
│   AWS S3 Bucket  │   │  AWS RDS (PG)    │
│ (Asset Storage)  │   │  (Private)       │
└──────────────────┘   └──────────────────┘
```

## Prerequisites

### Required Tools

- **Terraform** >= 1.0
- **AWS CLI** configured with appropriate credentials
- **Docker** and **Docker Compose**
- **.NET SDK** 9.0
- **Node.js** 20 and **Yarn**
- **Git** for version control

### AWS Account Setup

1. Create AWS account
2. Configure AWS CLI: `aws configure`
3. Create IAM user with appropriate permissions for Terraform
4. Set up SSH key pair for EC2 access

### GitHub Repository Setup

1. Push code to GitHub repository
2. Set up GitHub Secrets (see [GitHub Secrets](#github-secrets))
3. Configure GitHub Environments (optional for approval gates)

## Infrastructure Setup

### Step 1: Configure Terraform Variables

```bash
cd infra/simple-ec2-rds
cp terraform.tfvars.example terraform.tfvars
```

Edit `terraform.tfvars`:

```hcl
aws_region = "ap-south-1"
environment = "production"
domain_name = "your-domain.com"  # or "ec2-instance" for default
ssl_email = "your-email@example.com"
instance_type = "t3.medium"
db_instance_class = "db.t3.micro"
db_name = "roomixos_prod"
db_username = "roomixos_user"
s3_bucket_name = "roomixos-assets-prod-$(date +%s)"
create_s3_bucket = true
allowed_ssh_cidr = ["YOUR_IP_ADDRESS/32"]  # Restrict SSH access
```

### Step 2: Add S3 IAM Permissions

The EC2 instance needs S3 access for asset storage. Create `infra/simple-ec2-rds/iam-s3.tf`:

```hcl
# S3 IAM Policy for EC2
resource "aws_iam_role_policy" "ec2_s3_policy" {
  name = "${var.project_name}-ec2-s3-policy"
  role = aws_iam_role.ec2_ecr_role.id

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Effect = "Allow"
        Action = [
          "s3:GetObject",
          "s3:PutObject",
          "s3:DeleteObject",
          "s3:ListBucket"
        ]
        Resource = concat(
          var.create_s3_bucket ? [
            "${aws_s3_bucket.assets[0].arn}",
            "${aws_s3_bucket.assets[0].arn}/*"
          ] : [],
          var.s3_bucket_name != "" && !var.create_s3_bucket ? [
            "arn:aws:s3:::${var.s3_bucket_name}",
            "arn:aws:s3:::${var.s3_bucket_name}/*"
          ] : []
        )
      }
    ]
  })
}
```

### Step 3: Deploy Infrastructure

```bash
terraform init
terraform plan
terraform apply
```

Save the output values:
- `ecr_api_repository_url`
- `ecr_ui_repository_url`
- `web_server_public_ip`
- `database_endpoint`
- `s3_bucket_name`

## CI/CD Pipeline

### API Client Generation

The API client is automatically generated from the OpenAPI specification during the CI/CD pipeline:

1. **Build Time**: OpenAPI spec is generated from the API project
2. **Artifact**: Spec is saved as an artifact
3. **Frontend Build**: Frontend Docker image uses the spec to generate TypeScript client

### Workflows

#### PR Check Workflow (`.github/workflows/pr-check.yml`)

- Triggers on pull requests
- Validates API spec generation
- Builds and tests API project
- Builds frontend with generated API client

#### Deploy Workflow (`.github/workflows/deploy.yml`)

- Triggers on push to main/master
- Generates OpenAPI spec
- Builds and pushes Docker images to ECR
- Deploys to EC2 instance
- Verifies deployment health

### GitHub Secrets

Configure these in **Settings → Secrets and variables → Actions**:

| Secret Name | Description | Example |
|------------|-------------|---------|
| `AWS_ACCESS_KEY_ID` | AWS access key for ECR | `AKIA...` |
| `AWS_SECRET_ACCESS_KEY` | AWS secret key | `wJalr...` |
| `ECR_API_REPO_URL` | ECR repository URL for API | `123456789.dkr.ecr.ap-south-1.amazonaws.com/roomixos-api` |
| `ECR_UI_REPO_URL` | ECR repository URL for UI | `123456789.dkr.ecr.ap-south-1.amazonaws.com/roomixos-ui` |
| `ECR_REGISTRY` | ECR registry base URL | `123456789.dkr.ecr.ap-south-1.amazonaws.com` |
| `EC2_SERVER_IP` | EC2 instance public IP | `1.2.3.4` |
| `SSH_PRIVATE_KEY` | SSH private key for EC2 access | Full key file content |

## Local Development

### Generate API Specification

To generate the OpenAPI spec locally:

```bash
# From solution root
./scripts/generate-api-spec.sh
```

This will:
1. Build the API project
2. Generate OpenAPI spec without starting the server
3. Save to `src/RoomixOS.Web/src/assets/api-specs/openapi.json`

### Generate Frontend API Client

```bash
cd src/RoomixOS.Web
yarn generate:api:file
```

### Build Docker Images Locally

```bash
# Build API image
docker build -f src/RoomixOS.Api/Dockerfile -t roomixos-api:latest .

# Build Frontend image (after generating spec)
./scripts/generate-api-spec.sh
docker build -f src/RoomixOS.Web/Dockerfile -t roomixos-ui:latest src/RoomixOS.Web/
```

## Deployment Process

### Automated Deployment (Recommended)

The GitHub Actions workflow handles everything automatically:

1. **Push to main branch** triggers workflow
2. **Generate API spec** from latest code
3. **Build Docker images** with latest code
4. **Push to ECR** automatically
5. **Deploy to EC2** and restart services

### Manual Deployment

If you need to deploy manually:

#### 1. Build and Push Images

```bash
# Login to ECR
aws ecr get-login-password --region ap-south-1 | \
  docker login --username AWS --password-stdin YOUR_ECR_REGISTRY

# Generate API spec
./scripts/generate-api-spec.sh

# Build API
docker build -f src/RoomixOS.Api/Dockerfile -t roomixos-api:latest .
docker tag roomixos-api:latest YOUR_ECR_API_REPO:latest
docker push YOUR_ECR_API_REPO:latest

# Build Frontend
docker build -f src/RoomixOS.Web/Dockerfile -t roomixos-ui:latest src/RoomixOS.Web/
docker tag roomixos-ui:latest YOUR_ECR_UI_REPO:latest
docker push YOUR_ECR_UI_REPO:latest
```

#### 2. Deploy to EC2

SSH into your EC2 instance:

```bash
ssh -i your-key.pem ubuntu@YOUR_SERVER_IP
```

On the server:

```bash
cd /opt/roomixos

# Login to ECR
aws ecr get-login-password --region ap-south-1 | \
  docker login --username AWS --password-stdin YOUR_ECR_REGISTRY

# Pull latest images
docker pull YOUR_ECR_API_REPO:latest
docker pull YOUR_ECR_UI_REPO:latest

# Restart services
docker-compose down
docker-compose up -d

# Check status
docker-compose ps
/usr/local/bin/roomixos-status.sh
```

## Configuration

### Environment Variables

The EC2 instance is configured via `user-data.sh` which creates:
- Database connection strings
- JWT secrets
- S3 bucket configuration
- CORS origins

### Application Configuration

Frontend runtime configuration is in `src/RoomixOS.Web/src/assets/config/app-config.json`:
- API base URL
- Swagger URL
- Guest app URL

This file is loaded at runtime and can be updated without rebuilding.

## Monitoring

### Health Checks

- **API**: `http://YOUR_SERVER_IP:8080/health`
- **Frontend**: `http://YOUR_SERVER_IP/health`

### Logs

```bash
# On EC2 instance
# API logs
docker logs roomixos-api
tail -f /opt/roomixos/logs/api/roomixos-*.log

# Frontend logs
docker logs roomixos-ui

# System status
/usr/local/bin/roomixos-status.sh
```

### CloudWatch

Monitor:
- EC2 instance metrics (CPU, memory, disk)
- RDS database metrics
- S3 bucket metrics

## Troubleshooting

### API Client Generation Fails

**Error**: "OpenAPI spec file not found"

**Solution**:
1. Ensure `scripts/generate-api-spec.sh` is executable
2. Run from solution root directory
3. Verify API project builds successfully
4. Check output directory exists: `src/RoomixOS.Web/src/assets/api-specs/`

### Docker Build Fails

**Error**: "OpenAPI specification file not found"

**Solution**:
1. Run `./scripts/generate-api-spec.sh` before building
2. Verify `src/RoomixOS.Web/src/assets/api-specs/openapi.json` exists
3. In CI/CD, ensure spec artifact is downloaded before frontend build

### Deployment Fails

**Error**: "Cannot connect to EC2"

**Solution**:
1. Verify SSH key is correct in GitHub secrets
2. Check EC2 security group allows SSH from GitHub Actions IPs
3. Verify `EC2_SERVER_IP` secret is correct

**Error**: "Cannot pull from ECR"

**Solution**:
1. Verify AWS credentials are correct
2. Check EC2 IAM role has ECR permissions
3. Verify ECR repository URLs are correct

### Application Not Accessible

**Check**:
1. EC2 security group allows HTTP (80) and HTTPS (443)
2. Nginx is running: `docker ps`
3. Containers are healthy: `docker-compose ps`
4. Check Nginx logs: `docker logs roomixos-nginx`

## Security Considerations

1. **SSH Access**: Restrict `allowed_ssh_cidr` to your IP
2. **Database**: RDS is in private subnet, not publicly accessible
3. **S3 Bucket**: Configure bucket policy for least privilege
4. **Secrets**: Use AWS Secrets Manager for sensitive values
5. **HTTPS**: Set up SSL certificate with Let's Encrypt

## Cost Optimization

Estimated monthly costs (ap-south-1):
- **EC2 t3.medium**: ~$30-35
- **RDS db.t3.micro**: ~$15-20
- **S3 (10GB)**: ~$0.25
- **Data Transfer**: ~$5-10
- **Total**: ~$50-65/month

## Next Steps

1. Set up SSL certificate with Let's Encrypt
2. Configure domain name and DNS
3. Set up monitoring and alerts
4. Configure automated backups
5. Set up staging environment

## Support

For issues or questions:
- Check workflow logs in GitHub Actions
- Review application logs on EC2
- Verify infrastructure with Terraform
- Check AWS CloudWatch metrics


