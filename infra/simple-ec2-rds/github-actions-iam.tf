# IAM User for GitHub Actions CI/CD Pipeline
resource "aws_iam_user" "github_actions" {
  name = "${var.project_name}-github-actions"
  path = "/"

  tags = {
    Name        = "${var.project_name}-github-actions-user"
    Purpose     = "CI/CD Pipeline"
    Description = "IAM user for GitHub Actions to push to ECR and deploy"
  }
}

# Access Key for GitHub Actions user
resource "aws_iam_access_key" "github_actions" {
  user = aws_iam_user.github_actions.name
}

# IAM Policy for GitHub Actions - ECR Push permissions
resource "aws_iam_policy" "github_actions_ecr_policy" {
  name        = "${var.project_name}-github-actions-ecr-policy"
  description = "Policy for GitHub Actions to push images to ECR"

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [
      {
        Effect = "Allow"
        Action = [
          "ecr:GetAuthorizationToken",
          "ecr:BatchCheckLayerAvailability",
          "ecr:GetDownloadUrlForLayer",
          "ecr:BatchGetImage",
          "ecr:BatchImportLayer",
          "ecr:CompleteLayerUpload",
          "ecr:DescribeRepositories",
          "ecr:DescribeImages",
          "ecr:InitiateLayerUpload",
          "ecr:PutImage",
          "ecr:UploadLayerPart"
        ]
        Resource = [
          aws_ecr_repository.roomixos_api.arn,
          aws_ecr_repository.roomixos_ui.arn
        ]
      },
      {
        Effect = "Allow"
        Action = [
          "ecr:GetAuthorizationToken"
        ]
        Resource = "*"
      }
    ]
  })
}

# Attach ECR policy to GitHub Actions user
resource "aws_iam_user_policy_attachment" "github_actions_ecr_policy" {
  user       = aws_iam_user.github_actions.name
  policy_arn = aws_iam_policy.github_actions_ecr_policy.arn
}

# Output the access credentials (to be added to GitHub secrets)
output "github_actions_access_key_id" {
  description = "Access Key ID for GitHub Actions user"
  value       = aws_iam_access_key.github_actions.id
  sensitive   = false
}

output "github_actions_secret_access_key" {
  description = "Secret Access Key for GitHub Actions user (add to GitHub secrets)"
  value       = aws_iam_access_key.github_actions.secret
  sensitive   = true
}

output "github_secrets_setup" {
  description = "Commands to set up GitHub repository secrets"
  value = <<-EOT
  # Run these commands to set up GitHub repository secrets:
  gh secret set AWS_ACCESS_KEY_ID --body "${aws_iam_access_key.github_actions.id}"
  gh secret set AWS_SECRET_ACCESS_KEY --body "${aws_iam_access_key.github_actions.secret}"
  
  # Or add manually in GitHub repository settings:
  # Settings > Secrets and variables > Actions > New repository secret
  # AWS_ACCESS_KEY_ID: ${aws_iam_access_key.github_actions.id}
  # AWS_SECRET_ACCESS_KEY: [sensitive value - check terraform output]
  EOT
  sensitive = true
}