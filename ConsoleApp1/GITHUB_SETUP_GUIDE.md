# 🚀 GitHub Repository Setup Guide

## Overview

This guide will help you create a public GitHub repository for your Azure Storage SFTP Management Tool and push all your code to it.

---

## Prerequisites

- [ ] GitHub account (marcelotn)
- [ ] Git installed on your machine
- [ ] GitHub authentication configured (Personal Access Token or SSH)

---

## Step-by-Step Instructions

### Step 1: Verify Git Installation

```powershell
# Check if Git is installed
git --version

# If not installed, download from: https://git-scm.com/download/win
```

Expected output: `git version 2.x.x`

---

### Step 2: Configure Git (if not already done)

```powershell
# Set your name and email
git config --global user.name "Marcelo TN"
git config --global user.email "your-email@example.com"

# Verify configuration
git config --list
```

---

### Step 3: Create GitHub Repository

#### Option A: Via GitHub Website (Recommended)

1. Go to [https://github.com/new](https://github.com/new)
2. Fill in the details:
   - **Repository name**: `azure-storage-sftp-management`
   - **Description**: `Educational console application for managing SFTP access to Azure Blob Storage with local users and containers`
   - **Visibility**: ✅ Public
   - **DO NOT** initialize with README (we have our own)
   - **DO NOT** add .gitignore (we'll create one)
   - **DO NOT** add license (optional, can add later)
3. Click **Create repository**
4. Keep the page open to copy the repository URL

#### Option B: Via GitHub CLI

```powershell
# Install GitHub CLI first: https://cli.github.com/
gh auth login

# Create repository
gh repo create azure-storage-sftp-management `
  --public `
  --description "Educational console application for managing SFTP access to Azure Blob Storage" `
  --source=. `
  --remote=origin
```

---

### Step 4: Initialize Git in Your Project

```powershell
# Navigate to project root
cd C:\Projects\SFTP-Management

# Initialize Git repository
git init

# Check status
git status
```

---

### Step 5: Create .gitignore File

Create a `.gitignore` file to exclude unnecessary files:

```powershell
# Create .gitignore (see content below)
```

**Content for `.gitignore`:**

```gitignore
# Build results
bin/
obj/
[Dd]ebug/
[Rr]elease/
x64/
x86/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# Visual Studio cache/options
.vs/
.vscode/
*.suo
*.user
*.userosscache
*.sln.docstates

# User-specific files
*.rsuser

# Build results
[Dd]ebug/
[Dd]ebugPublic/
[Rr]elease/
[Rr]eleases/
x64/
x86/
[Ww][Ii][Nn]32/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/

# .NET
project.lock.json
project.fragment.lock.json
artifacts/

# NuGet Packages
*.nupkg
*.snupkg
**/packages/*
!**/packages/build/

# Visual Studio profiler
*.psess
*.vsp
*.vspx
*.sap

# ReSharper
_ReSharper*/
*.[Rr]e[Ss]harper
*.DotSettings.user

# Rider
.idea/
*.sln.iml

# Azure credentials (IMPORTANT!)
*.publishsettings
**/secrets.json
**/appsettings.Development.json

# OS files
.DS_Store
Thumbs.db
Desktop.ini

# Logs
*.log
npm-debug.log*
yarn-debug.log*
yarn-error.log*
```

---

### Step 6: Add All Files to Git

```powershell
# Add .gitignore first
git add .gitignore

# Add all project files
git add .

# Check what will be committed
git status
```

---

### Step 7: Create Initial Commit

```powershell
# Create initial commit
git commit -m "Initial commit: Azure Storage SFTP Management Tool

Features:
- Enable SFTP on storage accounts
- Create containers and local users
- List all containers and users
- Regenerate user passwords
- Delete local users
- Delete containers
- Comprehensive documentation and learning materials
- Multi-tenant authentication support
- Educational console application for learning Azure Storage SFTP"
```

---

### Step 8: Add Remote Repository

```powershell
# Add remote (replace with YOUR repository URL from GitHub)
git remote add origin https://github.com/marcelotn/azure-storage-sftp-management.git

# Verify remote
git remote -v
```

---

### Step 9: Push to GitHub

```powershell
# Push to main branch
git branch -M main
git push -u origin main
```

**If prompted for authentication:**
- Use Personal Access Token (not password)
- Or configure SSH keys

---

### Step 10: Verify Upload

1. Go to: `https://github.com/marcelotn/azure-storage-sftp-management`
2. Verify all files are present
3. Check that README.md displays correctly

---

## Alternative: Complete Script

Save this as `setup-github.ps1` and run it:

```powershell
# Navigate to project
cd C:\Projects\SFTP-Management

# Initialize Git
git init

# Create .gitignore (you need to create the file first)
# See .gitignore content above

# Add all files
git add .

# Initial commit
git commit -m "Initial commit: Azure Storage SFTP Management Tool

Features:
- Enable SFTP on storage accounts
- Create containers and local users
- List all containers and users
- Regenerate user passwords
- Delete local users
- Delete containers
- Comprehensive documentation and learning materials"

# Add remote (UPDATE URL WITH YOUR REPOSITORY)
git remote add origin https://github.com/marcelotn/azure-storage-sftp-management.git

# Push to GitHub
git branch -M main
git push -u origin main

Write-Host "✅ Repository created and pushed to GitHub!" -ForegroundColor Green
Write-Host "🌐 Visit: https://github.com/marcelotn/azure-storage-sftp-management" -ForegroundColor Cyan
```

---

## Recommended Repository Structure

After pushing, your repository should look like this:

```
azure-storage-sftp-management/
├── .gitignore
├── README.md                              # Main documentation
├── ConsoleApp1.sln                        # Solution file
└── ConsoleApp1/
	├── ConsoleApp1.csproj                 # Project file
	├── Program.cs                         # Main application
	├── AzureStorageSftpManager.cs         # Core logic
	├── README.md                          # Detailed guide
	├── QUICKSTART.md                      # Quick start
	├── ARCHITECTURE.md                    # Technical architecture
	├── TROUBLESHOOTING.md                 # Troubleshooting guide
	├── CHEATSHEET.md                      # Quick reference
	├── PROJECT_SUMMARY.md                 # Project overview
	├── DELETE_OPERATIONS_GUIDE.md         # Delete features guide
	├── DELETE_FEATURE_SUMMARY.md          # Delete summary
	├── FEATURE_UPDATE_DELETE_OPERATIONS.md
	├── CONTAINER_CREATION_FIX.md          # Bug fix documentation
	├── AUTHENTICATION_FIX_SUMMARY.md      # Auth fix
	├── TENANT_FIX_GUIDE.md                # Tenant issues
	├── PASSWORD_REGENERATION_GUIDE.md     # Password regen
	├── FEATURE_UPDATE_PASSWORD_REGENERATION.md
	└── QUICK_FIX_AUTH_ERROR.md            # Auth error fix
```

---

## Creating a Great README for GitHub

Your main README.md is excellent, but consider adding these badges at the top:

```markdown
# Azure Storage SFTP Management Tool

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Azure](https://img.shields.io/badge/Azure-Storage-0078D4?logo=microsoft-azure)](https://azure.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

> 📚 Educational console application for managing SFTP access to Azure Blob Storage

[Features](#features) • [Quick Start](#quick-start) • [Documentation](#documentation) • [License](#license)
```

---

## Adding a License

Consider adding a license file. For educational projects, MIT is popular:

```powershell
# Create LICENSE file
New-Item -Path "LICENSE" -ItemType File
```

**MIT License Content:**

```
MIT License

Copyright (c) 2026 Marcelo TN

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

---

## Troubleshooting

### Issue: "remote: Repository not found"

**Solution:**
- Verify repository name is correct
- Ensure repository exists on GitHub
- Check you're logged in as `marcelotn`

---

### Issue: Authentication Failed

**Solutions:**

#### Option 1: Personal Access Token (Recommended)

1. Go to GitHub → Settings → Developer settings → Personal access tokens → Tokens (classic)
2. Click "Generate new token (classic)"
3. Set expiration and select scopes:
   - ✅ `repo` (Full control of private repositories)
4. Copy the token
5. Use token as password when pushing

#### Option 2: GitHub CLI

```powershell
# Install GitHub CLI
winget install --id GitHub.cli

# Login
gh auth login
```

#### Option 3: SSH Keys

```powershell
# Generate SSH key
ssh-keygen -t ed25519 -C "your-email@example.com"

# Add to ssh-agent
ssh-add ~/.ssh/id_ed25519

# Copy public key
Get-Content ~/.ssh/id_ed25519.pub | clip

# Add to GitHub: Settings → SSH and GPG keys → New SSH key
# Paste the copied key

# Update remote to use SSH
git remote set-url origin git@github.com:marcelotn/azure-storage-sftp-management.git
```

---

### Issue: Large Files or Many Files

```powershell
# Check repository size
git count-objects -vH

# If too large, review .gitignore
git status --ignored
```

---

## After Pushing to GitHub

### 1. Add Repository Description

On GitHub repository page:
- Click ⚙️ (Settings icon) at top right
- Add description: "Educational console application for managing SFTP access to Azure Blob Storage with comprehensive documentation"
- Add topics: `azure`, `sftp`, `storage`, `dotnet`, `csharp`, `educational`, `azure-storage`, `blob-storage`, `learning`

### 2. Enable GitHub Pages (Optional)

To host documentation:
1. Go to Settings → Pages
2. Source: Deploy from a branch
3. Branch: main, folder: /docs (or /ConsoleApp1)
4. Save

### 3. Create Release (Optional)

```powershell
# Tag current version
git tag -a v1.0.0 -m "Version 1.0.0: Initial release with full CRUD operations"
git push origin v1.0.0
```

Then create a release on GitHub with release notes.

---

## Repository URL

After creation, your repository will be available at:

**🌐 https://github.com/marcelotn/azure-storage-sftp-management**

---

## Next Steps

1. ✅ Create repository on GitHub
2. ✅ Initialize Git locally
3. ✅ Create .gitignore
4. ✅ Commit all files
5. ✅ Push to GitHub
6. ✅ Verify files are uploaded
7. ✅ Add repository description and topics
8. ✅ Add LICENSE file (optional)
9. ✅ Create first release (optional)
10. ✅ Share with others!

---

## Summary Commands

```powershell
# Quick setup (run these in order)
cd C:\Projects\SFTP-Management
git init
# Create .gitignore file (see content above)
git add .
git commit -m "Initial commit: Azure Storage SFTP Management Tool"
git remote add origin https://github.com/marcelotn/azure-storage-sftp-management.git
git branch -M main
git push -u origin main
```

---

**Need help?** Check the [GitHub Docs](https://docs.github.com/en/get-started) or [Git Documentation](https://git-scm.com/doc)

**Ready to share your educational project with the world! 🚀**
