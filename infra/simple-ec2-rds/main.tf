terraform {
  required_version = ">= 1.0"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "~> 5.0"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.1"
    }
  }
}

provider "aws" {
  region = var.aws_region
  
  default_tags {
    tags = {
      Project     = "RoomixOS"
      Environment = var.environment
      ManagedBy   = "Terraform"
    }
  }
}

# Generate random password for database
resource "random_password" "db_password" {
  length  = 16
  special = true
}

# Generate random JWT secret
resource "random_password" "jwt_secret" {
  length  = 32
  special = true
}

# Data sources
data "aws_availability_zones" "available" {
  state = "available"
}

data "aws_vpc" "default" {
  default = true
}

data "aws_subnets" "default" {
  filter {
    name   = "vpc-id"
    values = [data.aws_vpc.default.id]
  }
}

# Security Groups
resource "aws_security_group" "web" {
  name_prefix = "roomixos-web-"
  description = "Security group for RoomixOS web server"
  vpc_id      = data.aws_vpc.default.id

  # SSH access
  ingress {
    from_port   = 22
    to_port     = 22
    protocol    = "tcp"
    cidr_blocks = var.allowed_ssh_cidr
    description = "SSH access"
  }

  # HTTP access (for SSL certificate verification)
  ingress {
    from_port   = 80
    to_port     = 80
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "HTTP access"
  }

  # HTTPS access
  ingress {
    from_port   = 443
    to_port     = 443
    protocol    = "tcp"
    cidr_blocks = ["0.0.0.0/0"]
    description = "HTTPS access"
  }

  # All outbound traffic
  egress {
    from_port   = 0
    to_port     = 0
    protocol    = "-1"
    cidr_blocks = ["0.0.0.0/0"]
    description = "All outbound traffic"
  }

  tags = {
    Name = "roomixos-web-sg"
  }
}

resource "aws_security_group" "database" {
  name_prefix = "roomixos-db-"
  description = "Security group for RoomixOS database"
  vpc_id      = data.aws_vpc.default.id

  # PostgreSQL access from web servers only
  ingress {
    from_port       = 5432
    to_port         = 5432
    protocol        = "tcp"
    security_groups = [aws_security_group.web.id]
    description     = "PostgreSQL access from web servers"
  }

  # No outbound rules needed for RDS

  tags = {
    Name = "roomixos-database-sg"
  }
}

# RDS Subnet Group
resource "aws_db_subnet_group" "main" {
  name       = "roomixos-db-subnet-group"
  subnet_ids = data.aws_subnets.default.ids

  tags = {
    Name = "RoomixOS DB subnet group"
  }
}

# RDS Instance
resource "aws_db_instance" "main" {
  identifier = "roomixos-${var.environment}-db"

  # Engine configuration
  engine         = "postgres"
  engine_version = "15.12"  # Match existing database version
  instance_class = var.db_instance_class

  # Database configuration
  db_name  = var.db_name
  username = var.db_username
  password = random_password.db_password.result

  # Storage configuration
  allocated_storage     = 20
  max_allocated_storage = 100
  storage_type         = "gp2"
  storage_encrypted    = true

  # Network configuration
  db_subnet_group_name   = aws_db_subnet_group.main.name
  vpc_security_group_ids = [aws_security_group.database.id]
  publicly_accessible    = false

  # Backup configuration
  backup_retention_period = 7
  backup_window          = "03:00-04:00"
  maintenance_window     = "Sun:04:00-Sun:05:00"

  # Performance and monitoring
  performance_insights_enabled = false
  monitoring_interval         = 0

  # Deletion protection
  deletion_protection = false
  skip_final_snapshot = true

  tags = {
    Name = "roomixos-${var.environment}-database"
  }
}

# Key Pair for EC2 (if not provided)
resource "aws_key_pair" "main" {
  count = var.key_pair_name == "" ? 1 : 0
  
  key_name   = "roomixos-${var.environment}-key"
  public_key = var.public_key
}

# EC2 Instance
resource "aws_instance" "web" {
  ami           = var.ami_id
  instance_type = var.instance_type
  
  key_name               = var.key_pair_name != "" ? var.key_pair_name : aws_key_pair.main[0].key_name
  vpc_security_group_ids = [aws_security_group.web.id]
  iam_instance_profile   = aws_iam_instance_profile.ec2_profile.name
  
  # Use the first available subnet
  subnet_id = data.aws_subnets.default.ids[0]
  
  # Enable detailed monitoring
  monitoring = true
  
  # Root volume
  root_block_device {
    volume_size = 20
    volume_type = "gp2"
    encrypted   = true
    
    tags = {
      Name = "roomixos-${var.environment}-root-volume"
    }
  }

  user_data = base64encode(templatefile("${path.module}/user-data.sh", {
    domain_name        = var.domain_name
    db_endpoint        = aws_db_instance.main.endpoint
    db_name           = var.db_name
    db_username       = var.db_username
    db_password       = random_password.db_password.result
    jwt_secret        = random_password.jwt_secret.result
    ssl_email         = var.ssl_email
    aws_region        = var.aws_region
    s3_bucket_name    = var.s3_bucket_name
    environment       = var.environment
  }))

  tags = {
    Name = "roomixos-${var.environment}-server"
  }
}

# Elastic IP for the web server
resource "aws_eip" "web" {
  instance = aws_instance.web.id
  domain   = "vpc"

  tags = {
    Name = "roomixos-${var.environment}-eip"
  }
}

# S3 Bucket for assets (optional)
resource "aws_s3_bucket" "assets" {
  count = var.create_s3_bucket ? 1 : 0
  
  bucket        = var.s3_bucket_name
  force_destroy = true

  tags = {
    Name = "roomixos-${var.environment}-assets"
  }
}

resource "aws_s3_bucket_versioning" "assets" {
  count = var.create_s3_bucket ? 1 : 0
  
  bucket = aws_s3_bucket.assets[0].id
  versioning_configuration {
    status = "Enabled"
  }
}

resource "aws_s3_bucket_server_side_encryption_configuration" "assets" {
  count = var.create_s3_bucket ? 1 : 0
  
  bucket = aws_s3_bucket.assets[0].id

  rule {
    apply_server_side_encryption_by_default {
      sse_algorithm = "AES256"
    }
  }
}