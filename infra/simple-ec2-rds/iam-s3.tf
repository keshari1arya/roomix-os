# S3 IAM Policy for EC2 Instance
# This allows the EC2 instance to access S3 bucket for asset storage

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

