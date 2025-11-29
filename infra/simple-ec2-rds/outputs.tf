output "web_server_public_ip" {
  description = "Public IP address of the web server"
  value       = aws_eip.web.public_ip
}

output "web_server_public_dns" {
  description = "Public DNS name of the web server"
  value       = aws_instance.web.public_dns
}

output "database_endpoint" {
  description = "RDS instance endpoint"
  value       = aws_db_instance.main.endpoint
  sensitive   = true
}

output "database_port" {
  description = "RDS instance port"
  value       = aws_db_instance.main.port
}

output "database_name" {
  description = "Database name"
  value       = aws_db_instance.main.db_name
}

output "database_username" {
  description = "Database username"
  value       = aws_db_instance.main.username
  sensitive   = true
}

output "database_password" {
  description = "Database password"
  value       = random_password.db_password.result
  sensitive   = true
}

output "jwt_secret" {
  description = "Generated JWT secret key"
  value       = random_password.jwt_secret.result
  sensitive   = true
}

output "s3_bucket_name" {
  description = "S3 bucket name for assets"
  value       = var.create_s3_bucket ? aws_s3_bucket.assets[0].id : var.s3_bucket_name
}

output "ssh_command" {
  description = "SSH command to connect to the web server"
  value       = "ssh -i ${var.key_pair_name != "" ? var.key_pair_name : aws_key_pair.main[0].key_name}.pem ubuntu@${aws_eip.web.public_ip}"
}

output "application_url" {
  description = "URL where the application will be available"
  value       = "https://${var.domain_name}"
}

# ECR Repository URLs
output "ecr_api_repository_url" {
  description = "ECR repository URL for API images"
  value       = aws_ecr_repository.roomixos_api.repository_url
}

output "ecr_ui_repository_url" {
  description = "ECR repository URL for UI images"
  value       = aws_ecr_repository.roomixos_ui.repository_url
}

output "docker_build_commands" {
  description = "Commands to build and push Docker images to ECR"
  value = <<EOT
# Get ECR login token
aws ecr get-login-password --region ${var.aws_region} | docker login --username AWS --password-stdin ${aws_ecr_repository.roomixos_api.repository_url}

# Build and push API image
cd /path/to/your/RoomixOS-dev
docker build -t roomixos-api:latest -f src/RoomixOS.Api/Dockerfile .
docker tag roomixos-api:latest ${aws_ecr_repository.roomixos_api.repository_url}:latest
docker push ${aws_ecr_repository.roomixos_api.repository_url}:latest

# Build and push UI image
cd src/RoomixOS.Web
docker build -t roomixos-ui:latest .
docker tag roomixos-ui:latest ${aws_ecr_repository.roomixos_ui.repository_url}:latest
docker push ${aws_ecr_repository.roomixos_ui.repository_url}:latest

EOT
}

# ECS Fargate Outputs
output "load_balancer_dns" {
  description = "DNS name of the Application Load Balancer"
  value       = aws_lb.roomixos.dns_name
}

output "load_balancer_zone_id" {
  description = "Zone ID of the Application Load Balancer"
  value       = aws_lb.roomixos.zone_id
}

output "ecs_cluster_name" {
  description = "Name of the ECS cluster"
  value       = aws_ecs_cluster.roomixos.name
}

output "ecs_cluster_arn" {
  description = "ARN of the ECS cluster"
  value       = aws_ecs_cluster.roomixos.arn
}

output "api_service_name" {
  description = "Name of the API ECS service"
  value       = aws_ecs_service.api.name
}

output "ui_service_name" {
  description = "Name of the UI ECS service"
  value       = aws_ecs_service.ui.name
}

output "application_url_fargate" {
  description = "URL where the Fargate application is available"
  value       = "http://${aws_lb.roomixos.dns_name}"
}

output "next_steps" {
  description = "Next steps to complete the deployment"
  value = <<-EOT
  🎉 RoomixOS Fargate Infrastructure Deployed!
  
  🌍 Application URL: http://${aws_lb.roomixos.dns_name}
  🚀 ECS Cluster: ${aws_ecs_cluster.roomixos.name}
  📆 Services: ${aws_ecs_service.api.name}, ${aws_ecs_service.ui.name}
  
  🛠️ Next Steps:
  1. 📦 Push Docker images to ECR repositories
  2. 🚀 Deploy using GitHub Actions pipeline
  3. 🔍 Monitor services in AWS ECS Console
  4. 🌐 Point domain to ALB: ${aws_lb.roomixos.dns_name}
  
  📊 Management Commands:
  - View services: aws ecs list-services --cluster ${aws_ecs_cluster.roomixos.name}
  - Scale service: aws ecs update-service --cluster ${aws_ecs_cluster.roomixos.name} --service [service-name] --desired-count [count]
  - View logs: aws logs tail /ecs/roomixos-api --follow
  EOT
}
