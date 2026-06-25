# Quick GitHub Setup Commands
# Copy and paste these commands one at a time into PowerShell

# ============================================================
# STEP 1: Verify you're in the correct directory
# ============================================================
cd C:\Projects\SFTP-Management
Get-Location  # Should show C:\Projects\SFTP-Management


# ============================================================
# STEP 2: Check if Git is installed
# ============================================================
git --version
# If you see an error, install Git from: https://git-scm.com/download/win


# ============================================================
# STEP 3: Configure Git (replace with your details)
# ============================================================
git config --global user.name "Marcelo TN"
git config --global user.email "your-email@example.com"

# Verify configuration
git config --list


# ============================================================
# STEP 4: Create GitHub Repository (DO THIS FIRST!)
# ============================================================
# 1. Open browser and go to: https://github.com/new
# 2. Repository name: azure-storage-sftp-management
# 3. Description: Educational console application for managing SFTP access to Azure Blob Storage
# 4. Select: Public
# 5. DO NOT check any initialization options
# 6. Click "Create repository"
# 7. Keep the page open


# ============================================================
# STEP 5: Initialize Git repository
# ============================================================
git init


# ============================================================
# STEP 6: Stage all files
# ============================================================
# First add .gitignore
git add .gitignore

# Then add all other files
git add .

# Check what will be committed
git status


# ============================================================
# STEP 7: Create initial commit
# ============================================================
git commit -m "Initial commit: Azure Storage SFTP Management Tool

Features:
- Enable SFTP on storage accounts
- Create containers and local users
- List all containers and users with permissions
- Regenerate user passwords securely
- Delete local users with confirmation
- Delete containers with safety checks
- Comprehensive documentation and learning materials
- Multi-tenant authentication support
- Educational console application for learning Azure Storage SFTP"


# ============================================================
# STEP 8: Add remote repository
# ============================================================
# IMPORTANT: Replace 'marcelotn' with your actual GitHub username if different
git remote add origin https://github.com/marcelotn/azure-storage-sftp-management.git

# Verify remote was added
git remote -v


# ============================================================
# STEP 9: Push to GitHub
# ============================================================
git branch -M main
git push -u origin main

# If prompted for credentials:
# - Username: marcelotn
# - Password: Use a Personal Access Token (NOT your GitHub password)
#   Create token at: https://github.com/settings/tokens


# ============================================================
# STEP 10: Verify Success
# ============================================================
# Open browser and go to:
# https://github.com/marcelotn/azure-storage-sftp-management
# 
# You should see all your files uploaded!


# ============================================================
# OPTIONAL: Add topics and description
# ============================================================
# On GitHub repository page:
# 1. Click the gear icon (⚙️) next to "About"
# 2. Add description: "Educational console application for managing SFTP access to Azure Blob Storage with comprehensive documentation"
# 3. Add topics: azure, sftp, storage, dotnet, csharp, educational, azure-storage, blob-storage, learning, sftp-server
# 4. Click "Save changes"


# ============================================================
# OPTIONAL: Create first release
# ============================================================
git tag -a v1.0.0 -m "Initial release: Complete SFTP management tool with CRUD operations"
git push origin v1.0.0

# Then create a release on GitHub:
# Go to: https://github.com/marcelotn/azure-storage-sftp-management/releases/new
# Select the v1.0.0 tag
# Title: v1.0.0 - Initial Release
# Add release notes and click "Publish release"


# ============================================================
# SUCCESS! Your code is now on GitHub!
# ============================================================
# Repository URL: https://github.com/marcelotn/azure-storage-sftp-management
