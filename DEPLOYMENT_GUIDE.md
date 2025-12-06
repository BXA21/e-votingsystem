# 🚀 E-Voting System Deployment Guide

Your application is ready for deployment! Follow one of these options:

---

## Option 1: 🌐 Deploy to Azure (RECOMMENDED - Free Tier Available)

### Step 1: Create Azure Account
1. Go to https://azure.microsoft.com/free/
2. Click "Start free" and create an account
3. You get **$200 free credits** + **12 months of free services**

### Step 2: Create Azure SQL Database (via Azure Portal)

1. Go to https://portal.azure.com
2. Click **"Create a resource"** → Search for **"SQL Database"**
3. Fill in the details:
   - **Subscription:** Free Trial
   - **Resource Group:** Create new → `EVotingRG`
   - **Database name:** `EVotingSystem`
   - **Server:** Create new:
     - **Server name:** `evoting-sql-server` (must be unique)
     - **Location:** Choose closest to you (e.g., UAE North)
     - **Authentication:** SQL authentication
     - **Admin login:** `sqladmin`
     - **Password:** `YourSecurePassword123!` (save this!)
   - **Compute + Storage:** Click "Configure" → Select **Basic** ($5/month) or **Serverless** (pay per use)
4. Click **Review + Create** → **Create**
5. Wait for deployment to complete (~5 minutes)

### Step 3: Configure Database Firewall

1. Go to your **SQL Server** (not database) in Azure Portal
2. Click **"Networking"** in the left menu
3. Under "Firewall rules", click **"Add your client IP"**
4. Enable **"Allow Azure services..."** toggle
5. Click **Save**

### Step 4: Get Connection String

1. Go to your **SQL Database** in Azure Portal
2. Click **"Connection strings"** in the left menu
3. Copy the **ADO.NET** connection string
4. Replace `{your_password}` with your actual password

**Example:**
```
Server=tcp:evoting-sql-server.database.windows.net,1433;Database=EVotingSystem;User ID=sqladmin;Password=YourSecurePassword123!;Encrypt=True;TrustServerCertificate=False;
```

### Step 5: Create Azure Web App

1. In Azure Portal, click **"Create a resource"**
2. Search for **"Web App"**
3. Fill in:
   - **Name:** `evoting-marwa` (your unique URL will be evoting-marwa.azurewebsites.net)
   - **Publish:** Code
   - **Runtime stack:** .NET 8 (LTS)
   - **Operating System:** Windows
   - **Region:** Same as your database
   - **Pricing plan:** Click "Create new" → Select **Free F1**
4. Click **Review + Create** → **Create**

### Step 6: Configure Connection String in Web App

1. Go to your **Web App** in Azure Portal
2. Click **"Configuration"** in the left menu
3. Under **"Connection strings"**, click **"+ New connection string"**
4. Fill in:
   - **Name:** `DefaultConnection`
   - **Value:** Your connection string from Step 4
   - **Type:** SQLAzure
5. Click **OK** → **Save**

### Step 7: Deploy Your Application

**Method A: Using Publish Profile (Easiest)**

1. In your **Web App**, click **"Download publish profile"** (top menu)
2. Save the file
3. In Visual Studio or VS Code:
   - Right-click your project → **Publish**
   - Select **"Import Profile"** → Choose the downloaded file
   - Click **Publish**

**Method B: Using GitHub Actions (Automatic)**

1. Push your code to GitHub:
   ```powershell
   git init
   git add .
   git commit -m "Initial commit"
   git branch -M main
   git remote add origin https://github.com/YOUR_USERNAME/evoting-system.git
   git push -u origin main
   ```

2. In your **Web App** → **Deployment Center**:
   - Select **GitHub** as source
   - Connect your GitHub account
   - Select your repository and branch
   - Azure will automatically deploy on every push!

**Method C: ZIP Deploy (Manual)**

1. Your ZIP file is ready: `EVotingSystem-Deploy.zip`
2. In Azure Portal → Your Web App → **Advanced Tools** → **Go**
3. Click **Debug console** → **CMD**
4. Navigate to `site/wwwroot`
5. Drag and drop your ZIP file or use the upload feature

### Step 8: Visit Your Live Site! 🎉

Your site is now live at:
```
https://evoting-marwa.azurewebsites.net
```

**Admin Login:**
- URL: `https://evoting-marwa.azurewebsites.net/Admin/Login`
- Username: `marwaadmin`
- Password: `MarwaAdmin@2025!`

---

## Option 2: 🆓 SmarterASP.NET (Free Hosting with SQL Server)

### Step 1: Create Account
1. Go to https://www.smarterasp.net/
2. Click **"Free Trial"**
3. Create an account (60-day free trial, renewable)

### Step 2: Create Website
1. In your control panel, click **"Add Website"**
2. Choose:
   - **Plan:** Free Trial
   - **Framework:** ASP.NET Core 8.0
   - **Domain:** Choose a subdomain like `evoting-marwa.smarterasp.net`

### Step 3: Create SQL Server Database
1. Click **"Databases"** → **"Add Database"**
2. Choose SQL Server
3. Note down the connection string provided

### Step 4: Update Connection String
1. Edit `appsettings.Production.json` in your publish folder
2. Replace the connection string with the one from SmarterASP

### Step 5: Upload Files via FTP
1. Download FileZilla: https://filezilla-project.org/
2. Connect using FTP credentials from SmarterASP
3. Upload contents of `./publish` folder to `wwwroot`

### Step 6: Done!
Your site is live at: `https://evoting-marwa.smarterasp.net`

---

## 📁 Files Ready for Deployment

| File/Folder | Description |
|-------------|-------------|
| `./publish/` | Production-ready application files |
| `./EVotingSystem-Deploy.zip` | Compressed deployment package |
| `appsettings.Production.json` | Production configuration (update connection string) |

---

## 🔐 Security Notes

**Before deploying to production, ensure:**

1. ✅ Change default admin password (already updated to `MarwaAdmin@2025!`)
2. ✅ Use strong SQL Server password
3. ✅ Enable HTTPS (Azure provides free SSL)
4. ✅ Keep connection strings in Azure Configuration (not in code)
5. ✅ Enable Azure SQL firewall rules

---

## 🆘 Troubleshooting

### "Cannot connect to database"
- Check connection string is correct
- Ensure Azure SQL firewall allows your IP
- Enable "Allow Azure services" in firewall

### "Application error on startup"
- Check Azure Web App → "Log stream" for errors
- Verify .NET 8 runtime is selected
- Check connection string is configured

### "404 Not Found"
- Ensure files are in `wwwroot` folder
- Check web.config exists
- Verify startup route is correct

---

## 📞 Support

If you encounter any issues, check:
1. Azure Portal → Your Web App → **Diagnose and solve problems**
2. **Log stream** for real-time logs
3. **Application Insights** for detailed monitoring

---

**Your E-Voting System is ready for deployment!** 🗳️✨

