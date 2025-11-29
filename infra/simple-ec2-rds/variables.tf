variable "project_name" {
  description = "Project name used for resource naming"
  type        = string
  default     = "roomixos"
}

variable "aws_region" {
  description = "AWS region to deploy resources"
  type        = string
  default     = "us-east-1"
}

variable "environment" {
  description = "Environment name (e.g., production, staging, dev)"
  type        = string
  default     = "production"
}

variable "domain_name" {
  description = "Domain name for the application (use 'ec2-instance' for AWS default)"
  type        = string
  default     = "ec2-instance"
}

variable "ssl_email" {
  description = "Email address for SSL certificate registration"
  type        = string
}

variable "allowed_ssh_cidr" {
  description = "CIDR blocks allowed for SSH access"
  type        = list(string)
  default     = ["0.0.0.0/0"] # Restrict this to your IP for better security
}

# EC2 Configuration
variable "instance_type" {
  description = "EC2 instance type"
  type        = string
  default     = "t3.medium"
}

variable "ami_id" {
  description = "AMI ID for EC2 instance (Ubuntu 22.04 LTS)"
  type        = string
  default     = "ami-0088a4dc01f0b276f" # Ubuntu 22.04 LTS in ap-south-1
}

variable "key_pair_name" {
  description = "Name of existing key pair (leave empty to create new one)"
  type        = string
  default     = ""
}

variable "public_key" {
  description = "Public key content (required if key_pair_name is empty)"
  type        = string
  default     = ""
}

# Database Configuration
variable "db_instance_class" {
  description = "RDS instance class"
  type        = string
  default     = "db.t3.micro"
}

variable "db_name" {
  description = "Database name"
  type        = string
  default     = "roomixos_prod"
}

variable "db_username" {
  description = "Database username"
  type        = string
  default     = "roomixos_user"
}

# S3 Configuration
variable "s3_bucket_name" {
  description = "S3 bucket name for assets"
  type        = string
  default     = ""
}

variable "create_s3_bucket" {
  description = "Whether to create S3 bucket for assets"
  type        = bool
  default     = true
}