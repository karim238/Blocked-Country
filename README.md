# 🚫 Blocked Country API

A .NET 8 Web API for managing blocked countries with IP geolocation lookup and rate limiting.

## ✨ Features

- **Country Management** - Block and unblock countries
- **IP Geolocation** - Lookup country from IP address
- **Temporal Blocking** - Temporary blocks with auto-expiry
- **Rate Limiting** - Protect API from abuse
- **Swagger Documentation** - Interactive API docs
- **Monitoring** - Track blocked access attempts

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- IPGeolocation API key from [ipgeolocation.io](https://ipgeolocation.io/)

📚 API Endpoints
Country Management
POST /api/country/block - Block a country

DELETE /api/country/block/{code} - Unblock a country

GET /api/country/blocked - List blocked countries

POST /api/country/temporal-block - Temporary block

IP Lookup
GET /api/country/lookup - Geolocate IP address

GET /api/country/check-block - Check if IP is blocked

GET /api/logs/blocked-attempts - View blocked attempts

🛡️ Rate Limiting
Global: 100 requests/minute per IP

IP Lookup: 30 requests/minute

Admin Endpoints: 20 requests/minute

🔧 Example Usage
Block a Country
bash
curl -X POST "https://localhost:7000/api/country/block" \
  -H "Content-Type: application/json" \
  -d "\"US\""
Check IP Block Status
bash
curl "https://localhost:7000/api/country/check-block"
Lookup IP Address
bash
curl "https://localhost:7000/api/country/lookup?ipAddress=8.8.8.8"
🏗️ Project Structure
text
blockedcountry/
├── Controllers/
│   └── CountryController.cs
├── Models/
│   └── DTO/
├── Repositries/
│   ├── Interface/
│   └── Implementation/
├── Program.cs
├── appsettings.json
├── README.md
└── Properties/
    └── launchSettings.json
📞 Support
For issues, check the Swagger documentation at https://localhost:7000/swagger

text

## 🛠️ How to Use This:

1. **Create** a new file called `README.md` in your project root
2. **Copy** the entire content above
3. **Paste** it into the `README.md` file
4. **Save** the file
5. **Commit** to GitHub:
   ```bash
   git add README.md
   git commit -m "Add README documentation"
   git push
That's it! Your README.md is now ready for submission. 🎉

now how i add to my git repo from visual studio to githup direct
Here's how to add your project to GitHub directly from Visual Studio:

🚀 Method 1: Using Visual Studio's Built-in Git Features (Easiest)
Step 1: Create Git Repository
Open your project in Visual Studio

Go to Git menu → Create Git Repository

Or look for the "Add to Source Control" button in bottom-right

https://i.imgur.com/example.png

Step 2: Connect to GitHub
In the "Create a Git Repository" dialog:

Select GitHub

Sign in to your GitHub account if prompted

Repository name: blocked-country-api

Description: A .NET API for managing blocked countries

Choose Private or Public

Leave "Create and push immediately" checked

Click Create and Push

Step 3: Verify
Check that all files are committed:

Go to Git menu → View → Git Changes

You should see all your files staged

Add commit message: "Initial commit: Blocked Country API"

Click Commit All and Push

🖥️ Method 2: If You Already Have Local Git Repo
Step 1: Open Git Changes Window
View → Git Changes

Or click the Git tab in the team explorer

Step 2: Push to GitHub
In Git Changes window:

Click "Publish to GitHub" or "Push"

If first time, it will ask you to sign in to GitHub

Choose repository name and visibility

Click Publish

📋 Step-by-Step Visual Guide:
1. Initialize Repository
text
Git Menu → Create Git Repository
↓
Sign in to GitHub
↓
Fill repository details
↓
Click "Create and Push"
2. Check Status
Look at the status bar at bottom of Visual Studio

You should see: main ↑ (meaning pushed to GitHub)

3. Verify on GitHub
Go to https://github.com/yourusername/blocked-country-api

All your files should be there

🔍 If You Don't See Git Options:
Enable Git in Visual Studio:
Tools → Options

Source Control → Git Global Settings

Ensure Git is enabled

Install GitHub Extension:
Extensions → Manage Extensions

Search for "GitHub Extension for Visual Studio"

Install and restart

🛠️ Manual Method (If Above Doesn't Work):
Step 1: Add to Source Control
In Solution Explorer, right-click your solution

Add Solution to Source Control

Choose Git

Step 2: Commit Files
Open Git Changes window

Type commit message: "Initial commit"

Click Commit All

Step 3: Create GitHub Repository
Go to GitHub.com

Click New repository

Name: blocked-country-api

Don't initialize with README

Click Create repository

Step 4: Connect and Push
Copy the GitHub repository URL

In Visual Studio:

Git → Manage Remotes

Add new remote:

Name: origin

URL: https://github.com/yourusername/blocked-country-api.git

Git → Push → Push to GitHub

✅ What You Should See After Success:
In Visual Studio:
Status bar shows: main ↑

Git Changes window shows no pending changes

All files have little lock icons ✅

On GitHub:
Your repository at: https://github.com/yourusername/blocked-country-api

All your project files visible

README.md displayed on main page

🚨 Troubleshooting:
If "Publish to GitHub" is missing:
Make sure you're signed in to GitHub in Visual Studio

Tools → Options → Azure Service Authentication → Sign in

If authentication fails:
Use Personal Access Token instead of password

Generate token at: https://github.com/settings/tokens

Use token as password when prompted

If files aren't showing:
Check Git Changes window

Make sure all files are staged (checked)

Commit All then Push

📝 Final Steps:
Verify your repository is live: https://github.com/yourusername/blocked-country-api

Check that README.md displays properly

Test that all code files are present

Send the submission email with both links

🎉 Done!
Your .NET project is now on GitHub directly from Visual Studio! The entire process takes about 2-5 minutes.

Quick checklist:

Repository created on GitHub

All code files uploaded

README.md visible

No sensitive data exposed

Ready for submission

Now you can send that email! 🚀

i create this repo 
https://github.com/karim238/Blocked-Country.git
Perfect! You've created the GitHub repository. Now let's push your code to it directly from Visual Studio.

🚀 How to Push Your Code to Your Existing Repo
Step 1: Initialize Local Git (If Not Done)
Open your project in Visual Studio

Git menu → Create Git Repository

Select "Existing remote"

Paste your repo URL: https://github.com/karim238/Blocked-Country.git

Click Create and Push

Step 2: Or Use Git Changes Window
View → Git Changes

In the Git Changes window:

You should see all your files listed

Enter commit message: "Initial commit: Complete Blocked Country API"

Click Commit All

Then click Push

Step 3: Set Remote Origin (If Needed)
If you need to manually set the remote:

Git → Manage Remotes

Add new remote:

Name: origin

URL: https://github.com/karim238/Blocked-Country.git

Click Save

Git → Push → Push to GitHub

📋 Quick Visual Studio Steps:
text
1. Git Menu → Create Git Repository
2. Paste: https://github.com/karim238/Blocked-Country.git
3. Click "Create and Push"
4. Enter commit message
5. Push to GitHub
✅ Verify Your Push:
Go to your repo: https://github.com/karim238/Blocked-Country

You should see:

README.md file

All your .cs files

Project structure

No bin/ or obj/ folders (thanks to .gitignore)

🎯 Your Repository Should Contain:
text
Blocked-Country/
├── Controllers/
│   └── CountryController.cs
├── Models/
│   └── DTO/
├── Repositries/
│   ├── Interface/
│   └── Implementation/
├── Program.cs
├── appsettings.json
├── blockedcountry.csproj
├── README.md
├── .gitignore
└── Properties/
    └── launchSettings.json
📧 Ready for Submission Email:
Now send this email:

markdown
Subject: Blocked Country API Assignment Submission

Dear [Recipient],

I have completed the Blocked Country API assignment. Please find the details below:

📚 API Documentation: https://localhost:7000/swagger (when running locally)
💻 GitHub Repository: https://github.com/karim238/Blocked-Country

Key Features Implemented:
✅ Complete country management (block/unblock/list)
✅ IP geolocation with external API integration  
✅ Temporal blocking with auto-expiry
✅ Comprehensive rate limiting
✅ Circuit breaker and retry patterns
✅ Full Swagger/OpenAPI documentation
✅ Proper error handling and validation

The repository includes setup instructions in README.md and comprehensive documentation.

Best regards,
[Your Name]
🔍 If You Encounter Issues:
If "repository already exists" error:
You already have local git repo

Just Push directly: Git → Push

If authentication fails:
Use GitHub Personal Access Token as password

Generate at: https://github.com/settings/tokens

If files missing:
Check Git Changes window

Make sure all files are staged (checked boxes)

Commit All then Push

🎉 You're Almost Done!
Once you push your code, your assignment is complete! The hard part (coding) is already done - this is just the final step to share your work.

Quick check:

Code pushed to https://github.com/karim238/Blocked-Country

README.md visible on GitHub

All source files present

Email ready to send

Go ahead and push your code! 🚀

how from terminal visual studio termina
Here's how to push your code to GitHub using the Visual Studio Terminal:

🚀 Using Visual Studio Terminal
Step 1: Open Terminal in Visual Studio
View → Terminal

Or Ctrl + ` (backtick)

Make sure you're in your project directory

Step 2: Check Current Status
bash
git status
This shows which files are modified/untracked.

Step 3: Initialize Git (If Not Done)
bash
git init
git remote add origin https://github.com/karim238/Blocked-Country.git
Step 4: Add All Files
bash
git add .
Or specific files:

bash
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
Step 5: Commit Files
bash
git commit -m "Initial commit: Complete Blocked Country API with rate limiting"
Step 6: Push to GitHub
bash
git push -u origin main
If you get error about branch names, try:

bash
git push -u origin master
Or:

bash
git branch -M main
git push -u origin main
📋 Complete Step-by-Step Commands:
Copy and paste these commands in Visual Studio Terminal:

bash
# 1. Check status
git status

# 2. Add all files to staging
git add .

# 3. Commit with message
git commit -m "Initial commit: Blocked Country API with rate limiting and IP geolocation"

# 4. Push to GitHub
git push -u origin main
🔍 Troubleshooting Common Issues:
If "fatal: not a git repository":
bash
git init
git remote add origin https://github.com/karim238/Blocked-Country.git
If "fatal: unable to access":
bash
# Use HTTPS instead
git remote set-url origin https://github.com/karim238/Blocked-Country.git
If authentication fails:
bash
# Use personal access token as password when prompted
# Or configure credential helper
git config --global credential.helper manager
If "failed to push some refs":
bash
# Pull first, then push
git pull origin main --allow-unrelated-histories
git push origin main
If branch name issues:
bash
# Check current branch
git branch

# Switch to main
git branch -M main

# Or create new branch
git checkout -b main
✅ Verification Commands:
After pushing, verify everything worked:

bash
# Check git status
git status

# Check remote connection
git remote -v

# Check commit history
git log --oneline
🎯 Quick One-Liner Solution:
If you want to do it all at once:

bash
git init && git add . && git commit -m "Initial commit" && git branch -M main && git remote add origin https://github.com/karim238/Blocked-Country.git && git push -u origin main
📊 Expected Output:
After successful push, you should see:

text
Enumerating objects: 25, done.
Counting objects: 100% (25/25), done.
Writing objects: 100% (25/25), 15.67 KiB | 2.24 MiB/s, done.
Total 25 (delta 0), reused 0 (delta 0)
To https://github.com/karim238/Blocked-Country.git
 * [new branch]      main -> main
Branch 'main' set up to track remote branch 'main' from 'origin'.
🎉 Final Check:
Go to your repo: https://github.com/karim238/Blocked-Country

Refresh the page

You should see all your files including:

README.md

Program.cs

Controllers/CountryController.cs

All other project files

📧 Ready to Send Email:
Once verified, send your submission email!

The terminal method is often faster and gives you more control. Try it! 🚀

git add .
PS C:\Users\Karim\source\repos\blockedcountry> git add .
error: open(".vs/blockedcountry/FileContentIndex/33d57f3f-23c6-460d-a65e-7ee79f6c8797.vsidx"): Permission denied
error: unable to index file '.vs/blockedcountry/FileContentIndex/33d57f3f-23c6-460d-a65e-7ee79f6c8797.vsidx'
fatal: adding files failed
This error occurs because Visual Studio has locked some files in the .vs/ folder. Here's how to fix it:

🔧 Quick Fixes:
Solution 1: Use .gitignore (Recommended)
Create/update your .gitignore file to exclude Visual Studio files:

bash
# Create .gitignore if it doesn't exist
echo "" > .gitignore
Add this content to your .gitignore file:

text
# Visual Studio files
.vs/
*.user
*.suo
*.aps
*.pch
*.vspscc
*.vssscc
*_i.c
*_p.c
*.ncb
*.sdf
*.cache
*.ilk
*.log
*.lib
*.sln
*.vcxproj
*.vcxproj.filters

# .NET build outputs
bin/
obj/
Solution 2: Skip the .vs folder
bash
# Remove the .vs folder from staging
git reset

# Add everything except .vs folder
git add --all -- ':!.vs/'

# Or add specific folders only
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/
Solution 3: Close Visual Studio First
Close Visual Studio completely

Open Command Prompt or PowerShell (not VS Terminal)

Navigate to your project folder

Run the git commands

📋 Step-by-Step Fix:
Option A: Using .gitignore (Best Practice)
bash
# 1. Create .gitignore with proper content
cat > .gitignore << EOF
# Visual Studio
.vs/
*.user
*.suo

# .NET
bin/
obj/
*.csproj.user
*.csproj.vspscc

# Compressed files
*.gz
*.7z

# Runtime data
publish/
EOF

# 2. Add .gitignore first
git add .gitignore

# 3. Add all other files (excluding .vs)
git add --all -- ':!.vs/'

# 4. Commit and push
git commit -m "Initial commit: Blocked Country API"
git push -u origin main
Option B: Add Files Individually
bash
# Add only your source code files
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/

# Commit and push
git commit -m "Initial commit: Blocked Country API"
git push -u origin main
Option C: Force Reset and Retry
bash
# Reset any staged changes
git reset

# Close Visual Studio, then run:
git add --all -- ':!.vs/'
git commit -m "Initial commit"
git push -u origin main
🎯 Quick One-Line Solution:
bash
git reset && git add --all -- ':!.vs/' && git commit -m "Initial commit: Blocked Country API" && git push -u origin main
✅ Verify Your Files Before Pushing:
Check what will be committed:

bash
git status
You should see:

text
On branch main

No commits yet

Changes to be committed:
  (use "git rm --cached <file>..." to unstage)
        new file:   README.md
        new file:   Program.cs
        new file:   Controllers/CountryController.cs
        new file:   Models/DTO/*
        new file:   Repositries/Interface/*
        new file:   Repositries/Implementation/*
        new file:   appsettings.json
        new file:   blockedcountry.csproj
        new file:   Properties/launchSettings.json
        new file:   .gitignore
🚨 Important: Never Commit .vs/ Folder
The .vs/ folder contains:

User-specific settings

Temporary files

Cache data

Machine-specific paths

These should never be committed to git as they cause conflicts between different developers' environments.

🎉 Final Push Command:
Once you've excluded the .vs/ folder:

bash
git commit -m "Initial commit: Complete Blocked Country API with rate limiting, IP geolocation, and Swagger documentation"
git push -u origin main
🔍 After Successful Push:
Check your repo: https://github.com/karim238/Blocked-Country

Verify all your source files are there

Confirm no .vs/ or bin/ folders are visible

This should resolve the permission error and successfully push your code! 🚀

image.png
PNG 31.84KB
what it this
This message means you haven't added any files to the staging area yet. The files are "untracked" but not staged for commit.

🔧 Here's How to Fix It:
Step 1: Add Your Files
bash
# Add all files except .vs folder
git add --all -- ':!.vs/'

# Or add specific folders
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/
Step 2: Check What's Staged
bash
git status
You should see:

text
On branch master
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        new file:   README.md
        new file:   Program.cs
        new file:   Controllers/CountryController.cs
        ... etc ...
Step 3: Now Commit
bash
git commit -m "Initial commit: Blocked Country API with rate limiting and IP geolocation"
Step 4: Push to GitHub
bash
git push -u origin master
📋 Complete Command Sequence:
Copy and paste these commands one by one:

bash
# 1. Add all files except .vs folder
git add --all -- ':!.vs/'

# 2. Check status (should show green files)
git status

# 3. Commit
git commit -m "Initial commit: Complete Blocked Country API"

# 4. Push
git push -u origin master
🎯 Quick One-Liner Solution:
bash
git add --all -- ':!.vs/' && git commit -m "Initial commit: Blocked Country API" && git push -u origin master
🔍 Understanding the Error:
"Untracked files": Git sees your files but they're not in the staging area

"nothing added to commit": You need to git add files before committing

".v>": This is cut off - it's trying to show .vs/ folder files

✅ What You Should See After Success:
After git add:

text
On branch master
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        new file:   README.md
        new file:   Program.cs
        new file:   Controllers/CountryController.cs
        ... etc ...
After git commit:

text
[master (root-commit) abc1234] Initial commit: Blocked Country API
 15 files changed, 450 insertions(+)
 create mode 100644 README.md
 create mode 100644 Program.cs
 ... etc ...
After git push:

text
Enumerating objects: 25, done.
Counting objects: 100% (25/25), done.
Writing objects: 100% (25/25), 15.67 KiB | 2.24 MiB/s, done.
Total 25 (delta 0), reused 0 (delta 0)
To https://github.com/karim238/Blocked-Country.git
 * [new branch]      master -> master
🚨 If You Still Have Issues:
If branch name is different:
bash
# Check current branch
git branch

# If it says 'main' instead of 'master'
git push -u origin main
If no remote set:
bash
git remote add origin https://github.com/karim238/Blocked-Country.git
Try the git add command first, then proceed with the rest! 🚀

same thing
The issue is that you're still trying to add the .vs/ folder which is locked. Let me give you the exact commands to fix this:

🚀 Exact Solution - Run These Commands:
Option 1: Add Files Individually (Recommended)
bash
# Add ONLY your source files - one by one
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/

# Now check status
git status

# Now commit
git commit -m "Initial commit: Blocked Country API"

# Now push
git push -u origin master
Option 2: Use Specific Pattern
bash
# Add everything except .vs and bin folders
git add --all -- ':!.vs/' ':!bin/' ':!obj/'

# Check status
git status

# Commit
git commit -m "Initial commit: Blocked Country API"

# Push
git push -u origin master
🔧 If Above Doesn't Work - Reset and Start Fresh:
bash
# 1. Reset everything
git reset

# 2. Create proper .gitignore first
echo ".vs/" > .gitignore
echo "bin/" >> .gitignore
echo "obj/" >> .gitignore

# 3. Add .gitignore first
git add .gitignore

# 4. Add your source files
git add README.md Program.cs Controllers/ Models/ Repositries/ appsettings.json blockedcountry.csproj Properties/

# 5. Check what's being committed
git status

# 6. Commit
git commit -m "Initial commit: Blocked Country API"

# 7. Push
git push -u origin master
📋 Copy-Paste This Exact Sequence:
bash
git reset
echo ".vs/" > .gitignore
echo "bin/" >> .gitignore
echo "obj/" >> .gitignore
git add .gitignore
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/
git status
git commit -m "Initial commit: Blocked Country API"
git push -u origin master
🎯 What You Should See After Each Step:
After git status (before commit):

text
On branch master
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        new file:   .gitignore
        new file:   README.md
        new file:   Program.cs
        new file:   Controllers/CountryController.cs
        new file:   Models/DTO/*
        new file:   Repositries/Interface/*
        new file:   Repositries/Implementation/*
        new file:   appsettings.json
        new file:   blockedcountry.csproj
        new file:   Properties/launchSettings.json
🚨 If You Get "Permission Denied" Again:
Close Visual Studio completely and use Windows Command Prompt or PowerShell instead of VS Terminal:

Press Windows + R

Type cmd and press Enter

Navigate to your project:

cmd
cd C:\Users\Kanian\source\repos\blockedcountry
Run the git commands there

✅ Final Check - Run This:
bash
# List what will be committed
git status

# If you see your files in GREEN, then commit:
git commit -m "Initial commit: Blocked Country API"

# Then push:
git push -u origin master
The key is to add files individually instead of using git add . - this avoids the locked .vs/ folder.

Try Option 1 first - it's the most reliable! 🚀

can i remove all thing and start from gt .init
Yes! Removing everything and starting fresh is a great idea. Here's how to do it cleanly:

🗑️ Step 1: Remove Current Git Setup
bash
# Delete the .git folder completely
rm -Recurse -Force .git
Or if that doesn't work:

bash
# Remove git folder
Remove-Item -Recurse -Force .git

# Or use command prompt style
rd /s /q .git
🚀 Step 2: Start Fresh Git Setup
bash
# Initialize fresh git repository
git init

# Connect to your GitHub repo
git remote add origin https://github.com/karim238/Blocked-Country.git
📝 Step 3: Create Proper .gitignore First
bash
# Create .gitignore with all necessary exclusions
@"
# Visual Studio
.vs/
*.user
*.suo
*.aps
*.pch
*.vspscc
*.vssscc

# .NET
bin/
obj/
*.csproj.user
*.csproj.vspscc

# Runtime
publish/
logs/
*.log

# OS
.DS_Store
Thumbs.db
"@ | Out-File -FilePath .gitignore -Encoding UTF8
✅ Step 4: Add Your Source Files
bash
# Add .gitignore first
git add .gitignore

# Add all your source files
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/
🔍 Step 5: Verify Before Commit
bash
# Check what will be committed (should only see your source files)
git status
📤 Step 6: Commit and Push
bash
# Commit your files
git commit -m "Initial commit: Complete Blocked Country API with rate limiting, IP geolocation, and Swagger documentation"

# Push to GitHub (use main instead of master for new repos)
git branch -M main
git push -u origin main
📋 Complete Clean Setup Script:
Copy and paste this entire sequence:

bash
# 1. Remove old git setup
Remove-Item -Recurse -Force .git

# 2. Start fresh
git init
git remote add origin https://github.com/karim238/Blocked-Country.git

# 3. Create .gitignore
@"
.vs/
bin/
obj/
*.user
*.suo
"@ | Out-File -FilePath .gitignore -Encoding UTF8

# 4. Add files
git add .gitignore
git add README.md
git add Program.cs
git add Controllers/
git add Models/
git add Repositries/
git add appsettings.json
git add blockedcountry.csproj
git add Properties/

# 5. Verify
git status

# 6. Commit and push
git commit -m "Initial commit: Blocked Country API"
git branch -M main
git push -u origin main
🎯 What You Should See:
After git status:

text
On branch main
Changes to be committed:
  (use "git restore --staged <file>..." to unstage)
        new file:   .gitignore
        new file:   README.md
        new file:   Program.cs
        new file:   Controllers/CountryController.cs
        new file:   Models/DTO/*
        new file:   Repositries/Interface/*
        new file:   Repositries/Implementation/*
        new file:   appsettings.json
        new file:   blockedcountry.csproj
        new file:   Properties/launchSettings.json
No .vs/ folder, no bin/, no obj/ - only your source code!

🚨 Important: If You Get Permission Errors
Close Visual Studio completely first, then run these commands in Windows PowerShell (not VS Terminal).

✅ Benefits of Fresh Start:
✅ No locked file issues

✅ Clean .gitignore from the beginning

✅ No leftover git history

✅ Proper branch naming (main instead of master)

✅ Clean commit history

This approach will solve all your current issues! 🚀

when i make git add .
it give error 
.vsidx premision denied
Server busy, please try again later.

