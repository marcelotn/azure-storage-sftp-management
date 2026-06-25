# GitHub Repository Setup Script
# Azure Storage SFTP Management Tool
# Run this script to initialize Git and push to GitHub

param(
	[string]$RepositoryName = "azure-storage-sftp-management",
	[string]$GitHubUsername = "marcelotn",
	[switch]$UseSSH = $false
)

Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "   Azure Storage SFTP Management - GitHub Setup" -ForegroundColor Cyan
Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check if Git is installed
Write-Host "📋 Step 1: Checking Git installation..." -ForegroundColor Yellow
try {
	$gitVersion = git --version
	Write-Host "✅ Git is installed: $gitVersion" -ForegroundColor Green
} catch {
	Write-Host "❌ Git is not installed!" -ForegroundColor Red
	Write-Host "   Please download and install from: https://git-scm.com/download/win" -ForegroundColor Yellow
	exit 1
}
Write-Host ""

# Step 2: Check Git configuration
Write-Host "📋 Step 2: Checking Git configuration..." -ForegroundColor Yellow
$gitName = git config --global user.name
$gitEmail = git config --global user.email

if ([string]::IsNullOrWhiteSpace($gitName) -or [string]::IsNullOrWhiteSpace($gitEmail)) {
	Write-Host "⚠️  Git user not configured!" -ForegroundColor Yellow
	Write-Host ""

	$name = Read-Host "   Enter your name"
	$email = Read-Host "   Enter your email"

	git config --global user.name $name
	git config --global user.email $email

	Write-Host "✅ Git configured successfully!" -ForegroundColor Green
} else {
	Write-Host "✅ Git user: $gitName <$gitEmail>" -ForegroundColor Green
}
Write-Host ""

# Step 3: Check if already in Git repository
Write-Host "📋 Step 3: Checking repository status..." -ForegroundColor Yellow
if (Test-Path ".git") {
	Write-Host "⚠️  Git repository already exists!" -ForegroundColor Yellow
	$reinit = Read-Host "   Do you want to reinitialize? This will keep your commits (y/N)"
	if ($reinit -ne "y" -and $reinit -ne "Y") {
		Write-Host "❌ Aborted by user" -ForegroundColor Red
		exit 0
	}
} else {
	Write-Host "✅ No existing Git repository" -ForegroundColor Green
}
Write-Host ""

# Step 4: Initialize Git repository
Write-Host "📋 Step 4: Initializing Git repository..." -ForegroundColor Yellow
if (-not (Test-Path ".git")) {
	git init
	Write-Host "✅ Git repository initialized" -ForegroundColor Green
} else {
	Write-Host "✅ Git repository already initialized" -ForegroundColor Green
}
Write-Host ""

# Step 5: Check .gitignore
Write-Host "📋 Step 5: Checking .gitignore..." -ForegroundColor Yellow
if (Test-Path ".gitignore") {
	Write-Host "✅ .gitignore exists" -ForegroundColor Green
} else {
	Write-Host "❌ .gitignore not found!" -ForegroundColor Red
	Write-Host "   Please create .gitignore file first (see GITHUB_SETUP_GUIDE.md)" -ForegroundColor Yellow
	exit 1
}
Write-Host ""

# Step 6: Stage files
Write-Host "📋 Step 6: Staging files..." -ForegroundColor Yellow
Write-Host "   Adding .gitignore..." -ForegroundColor Gray
git add .gitignore

Write-Host "   Adding all project files..." -ForegroundColor Gray
git add .

$filesCount = (git status --short).Count
Write-Host "✅ Staged $filesCount files" -ForegroundColor Green
Write-Host ""

# Show what will be committed
Write-Host "📋 Files to be committed:" -ForegroundColor Yellow
git status --short | ForEach-Object { Write-Host "   $_" -ForegroundColor Gray }
Write-Host ""

# Step 7: Confirm commit
$confirm = Read-Host "Do you want to commit these files? (Y/n)"
if ($confirm -eq "n" -or $confirm -eq "N") {
	Write-Host "❌ Aborted by user" -ForegroundColor Red
	exit 0
}

# Step 8: Create commit
Write-Host ""
Write-Host "📋 Step 7: Creating initial commit..." -ForegroundColor Yellow

$commitMessage = @"
Initial commit: Azure Storage SFTP Management Tool

Features:
- Enable SFTP on storage accounts
- Create containers and local users
- List all containers and users with permissions
- Regenerate user passwords securely
- Delete local users with confirmation
- Delete containers with safety checks
- Comprehensive documentation and learning materials
- Multi-tenant authentication support
- Educational console application for learning Azure Storage SFTP

Complete CRUD operations with safety features and extensive documentation.
"@

git commit -m $commitMessage
Write-Host "✅ Initial commit created" -ForegroundColor Green
Write-Host ""

# Step 9: Set up remote
Write-Host "📋 Step 8: Setting up GitHub remote..." -ForegroundColor Yellow

if ($UseSSH) {
	$remoteUrl = "git@github.com:$GitHubUsername/$RepositoryName.git"
} else {
	$remoteUrl = "https://github.com/$GitHubUsername/$RepositoryName.git"
}

Write-Host "   Repository URL: $remoteUrl" -ForegroundColor Gray

# Check if remote already exists
$existingRemote = git remote get-url origin 2>$null
if ($existingRemote) {
	Write-Host "⚠️  Remote 'origin' already exists: $existingRemote" -ForegroundColor Yellow
	$updateRemote = Read-Host "   Do you want to update it? (y/N)"
	if ($updateRemote -eq "y" -or $updateRemote -eq "Y") {
		git remote set-url origin $remoteUrl
		Write-Host "✅ Remote updated" -ForegroundColor Green
	} else {
		Write-Host "⚠️  Keeping existing remote" -ForegroundColor Yellow
	}
} else {
	git remote add origin $remoteUrl
	Write-Host "✅ Remote 'origin' added" -ForegroundColor Green
}
Write-Host ""

# Step 10: Push to GitHub
Write-Host "📋 Step 9: Pushing to GitHub..." -ForegroundColor Yellow
Write-Host ""
Write-Host "⚠️  IMPORTANT: You need to create the repository on GitHub first!" -ForegroundColor Yellow
Write-Host "   1. Go to: https://github.com/new" -ForegroundColor Cyan
Write-Host "   2. Repository name: $RepositoryName" -ForegroundColor Cyan
Write-Host "   3. Description: Educational console application for managing SFTP access to Azure Blob Storage" -ForegroundColor Cyan
Write-Host "   4. Visibility: Public" -ForegroundColor Cyan
Write-Host "   5. DO NOT initialize with README, .gitignore, or license" -ForegroundColor Cyan
Write-Host "   6. Click 'Create repository'" -ForegroundColor Cyan
Write-Host ""

$ready = Read-Host "Have you created the repository on GitHub? (Y/n)"
if ($ready -eq "n" -or $ready -eq "N") {
	Write-Host "❌ Please create the repository first, then run this script again" -ForegroundColor Yellow
	exit 0
}

Write-Host ""
Write-Host "Pushing to GitHub..." -ForegroundColor Gray

try {
	git branch -M main
	git push -u origin main

	Write-Host ""
	Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Green
	Write-Host "   ✅ SUCCESS! Repository pushed to GitHub!" -ForegroundColor Green
	Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Green
	Write-Host ""
	Write-Host "🌐 Repository URL:" -ForegroundColor Cyan
	Write-Host "   https://github.com/$GitHubUsername/$RepositoryName" -ForegroundColor White
	Write-Host ""
	Write-Host "📋 Next steps:" -ForegroundColor Yellow
	Write-Host "   1. Add repository description and topics on GitHub" -ForegroundColor Gray
	Write-Host "   2. Add a LICENSE file (MIT recommended)" -ForegroundColor Gray
	Write-Host "   3. Create a release (v1.0.0)" -ForegroundColor Gray
	Write-Host "   4. Share with others!" -ForegroundColor Gray
	Write-Host ""

} catch {
	Write-Host ""
	Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Red
	Write-Host "   ❌ Push failed!" -ForegroundColor Red
	Write-Host "════════════════════════════════════════════════════════════" -ForegroundColor Red
	Write-Host ""
	Write-Host "⚠️  Common issues:" -ForegroundColor Yellow
	Write-Host "   • Repository doesn't exist on GitHub" -ForegroundColor Gray
	Write-Host "   • Authentication failed (need Personal Access Token or SSH)" -ForegroundColor Gray
	Write-Host "   • Remote URL is incorrect" -ForegroundColor Gray
	Write-Host ""
	Write-Host "Error details:" -ForegroundColor Yellow
	Write-Host $_.Exception.Message -ForegroundColor Red
	Write-Host ""
	Write-Host "📖 For help, see GITHUB_SETUP_GUIDE.md" -ForegroundColor Cyan
	exit 1
}
