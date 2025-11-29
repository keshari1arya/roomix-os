# 🔧 GitHub Repository Setup for CI/CD

This guide helps you configure GitHub repository secrets and environments for automated deployment.

## 🔒 Required GitHub Secrets

### Step 1: Navigate to Repository Settings

1. Go to your GitHub repository
2. Click **Settings** → **Secrets and variables** → **Actions**
3. Click **New repository secret** for each secret below

### Step 2: Add Required Secrets

#### **AWS_ACCESS_KEY_ID**
```
Description: AWS Access Key for ECR and deployment
Value: Your AWS Access Key ID (e.g., AKIA...)
```

#### **AWS_SECRET_ACCESS_KEY**
```
Description: AWS Secret Key for ECR and deployment  
Value: Your AWS Secret Access Key
```

#### **SSH_PRIVATE_KEY**
```
Description: Private SSH key for server access
Value: Contents of your private key file (entire file content)
```

### Step 3: Get Your SSH Private Key

**If you have the key file:**
```bash
# Display your private key (copy the entire output)
cat ~/.ssh/roomixos-key.pem
```

**If you need to extract from AWS EC2:**
```bash
# Download key from AWS Console:
# EC2 → Key Pairs → Select roomixos-key → Actions → Export private key
```

## 🏭 GitHub Environments Setup

### Step 1: Create Production Environment

1. Go to **Settings** → **Environments**
2. Click **New environment**
3. Name: `production`
4. Add protection rules (optional):
   - ✅ Required reviewers (recommended for production)
   - ✅ Wait timer (5 minutes recommended)
   - ✅ Restrict to main branch

## 🧪 Test Your Setup

### Manual Workflow Trigger

1. Go to **Actions** tab in your repository
2. Click **🚀 RoomixOS CI/CD Pipeline**
3. Click **Run workflow** → **Run workflow**
4. Watch the deployment process

### Automatic Trigger (Recommended)

1. Make a small change to your code
2. Commit and push to main branch:
   ```bash
   git add .
   git commit -m "test: trigger CI/CD pipeline"
   git push origin main
   ```
3. Check **Actions** tab for automatic deployment

## 📊 Workflow Overview

### **🔍 PR Validation (`pr-check.yml`)**
- **Triggers**: Pull requests to main
- **Purpose**: Validate code quality, run tests, security scans
- **Duration**: ~5-10 minutes

### **🚀 Main Deployment (`deploy.yml`)**  
- **Triggers**: Push to main branch, manual dispatch
- **Purpose**: Full CI/CD pipeline with deployment
- **Duration**: ~10-15 minutes

**Pipeline Flow:**
```
Code Push → Build & Test → Docker Build → Push to ECR → Deploy to Server → Verify → Notify
```

## 🔧 Configuration Customization

### Change Server IP or Region

Edit `.github/workflows/deploy.yml`:
```yaml
env:
  AWS_REGION: ap-south-1                    # Your AWS region
  ECR_REGISTRY: YOUR_ECR_REGISTRY           # Your ECR registry
  SERVER_IP: YOUR_SERVER_IP                 # Your server IP
```

### Add Slack/Discord Notifications

Add to the `notify` job in `deploy.yml`:
```yaml
- name: 📢 Slack Notification
  uses: 8398a7/action-slack@v3
  with:
    status: ${{ job.status }}
    webhook_url: ${{ secrets.SLACK_WEBHOOK }}
```

## ⚡ Advanced Features

### Rollback on Failure

Add this step to `deploy.yml`:
```yaml
- name: 🔄 Rollback on failure
  if: failure()
  run: |
    ssh ubuntu@${{ env.SERVER_IP }} \
      "cd /opt/roomixos && docker-compose down && docker-compose up -d"
```

### Multi-Environment Support

Create additional workflow files:
- `.github/workflows/deploy-staging.yml`
- `.github/workflows/deploy-dev.yml`

## 🐛 Troubleshooting

### Common Issues

**❌ SSH Connection Failed**
- Check `SSH_PRIVATE_KEY` secret contains the full key file
- Ensure server security group allows GitHub Actions IPs

**❌ AWS Access Denied**
- Verify `AWS_ACCESS_KEY_ID` and `AWS_SECRET_ACCESS_KEY`
- Check IAM permissions for ECR access

**❌ Docker Push Failed**
- Confirm ECR repository exists
- Check AWS credentials have ECR push permissions

### Debug Steps

1. **Check workflow logs**: Actions tab → Click failed workflow
2. **SSH to server manually**: Verify server is accessible
3. **Test AWS credentials locally**: `aws sts get-caller-identity`

## 🎯 Success Criteria

After setup, you should see:
- ✅ Green checkmarks on all workflow runs
- ✅ Automatic deployment after code push
- ✅ Application accessible at your server IP
- ✅ Container health checks passing

## 📚 Next Steps

1. **Enable branch protection**: Require PR reviews before merge
2. **Add staging environment**: Deploy feature branches to staging
3. **Monitoring**: Set up application monitoring and alerts
4. **Backup**: Automate database backups
5. **SSL**: Add HTTPS with Let's Encrypt automation