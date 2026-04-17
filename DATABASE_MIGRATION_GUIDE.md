// ============================================================================
// ELEGANTO BACKEND - DATABASE MIGRATION GUIDE
// ============================================================================
// This file documents the steps needed to migrate from local SQL Server
// to Azure SQL Database when moving to production.
// ============================================================================

/*
 * CURRENT STATE (LOCAL DEVELOPMENT)
 * ================================
 * 
 * Provider: SQL Server (LocalDB)
 * Connection String: (localdb)\mssqllocaldb
 * Database Creation: Automatic via EnsureCreatedAsync() in Program.cs
 * Connection Management: Trusted_Connection=true (Windows Auth)
 * 
 * Database auto-initializes on first application run.
 * No migrations needed yet - only for local development.
 * 
 */

// ============================================================================
// PHASE 1: PREPARE FOR MIGRATIONS (LOCAL DEVELOPMENT -> MIGRATIONS)
// ============================================================================

/*
 * Step 1: Install EF Core Tools (if not already installed)
 * 
 * Execute in Package Manager Console:
 * 
 *   Install-Package Microsoft.EntityFrameworkCore.Tools
 * 
 * Or via CLI:
 * 
 *   dotnet tool install --global dotnet-ef
 * 
 */

/*
 * Step 2: Create Initial Migration
 * 
 * This captures the current database schema:
 * 
 *   dotnet ef migrations add InitialCreate --project Elganto_BackEnd
 * 
 * This creates:
 *   Migrations/[timestamp]_InitialCreate.cs
 *   Migrations/ApplicationDbContextModelSnapshot.cs
 * 
 * TODO: Do this BEFORE moving to Azure SQL Database
 * 
 */

/*
 * Step 3: Remove EnsureCreatedAsync from Program.cs
 * 
 * CURRENT CODE (Program.cs lines ~90-95):
 * 
 *   using (var scope = app.Services.CreateScope())
 *   {
 *       var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
 *       await dbContext.Database.EnsureCreatedAsync();
 *   }
 * 
 * REPLACE WITH:
 * 
 *   using (var scope = app.Services.CreateScope())
 *   {
 *       var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
 *       await dbContext.Database.MigrateAsync();  // Uses migrations instead
 *   }
 * 
 * TODO: Make this change before production deployment
 * 
 */

// ============================================================================
// PHASE 2: MIGRATE TO AZURE SQL DATABASE
// ============================================================================

/*
 * Step 1: Create Azure SQL Server and Database
 * 
 *   1. Go to Azure Portal (https://portal.azure.com)
 *   2. Create Resource → SQL Database
 *   3. Configure:
 *      - Resource Group: [your-resource-group]
 *      - Database Name: ElegantoDb
 *      - Server: Create new
 *      - Admin Username: sqladmin
 *      - Admin Password: [Generate strong password in Key Vault]
 *      - Compute + Storage: Standard (S0 for dev)
 *   4. Review and Create
 * 
 * TODO: Use this connection string pattern for Azure
 * 
 */

/*
 * Step 2: Update Connection String
 * 
 * CURRENT (appsettings.json):
 * 
 *   "ConnectionStrings": {
 *     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Eleganto_DB;Trusted_Connection=true;"
 *   }
 * 
 * AZURE SQL (appsettings.Production.json):
 * 
 *   "ConnectionStrings": {
 *     "DefaultConnection": "Server=tcp:eleganto-sqlserver.database.windows.net,1433;Initial Catalog=ElegantoDb;Persist Security Info=False;User ID=sqladmin;Password={PASSWORD_FROM_KEY_VAULT};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
 *   }
 * 
 * IMPORTANT:
 * - Remove "Trusted_Connection=true" (not supported in Azure)
 * - Use SQL authentication instead
 * - Store password in Azure Key Vault
 * 
 * TODO: Update connection string before deploying to Azure
 * 
 */

/*
 * Step 3: Secure Credentials with Azure Key Vault
 * 
 * Steps:
 *   1. Create Azure Key Vault
 *   2. Add secrets:
 *      - Db-Connection-String
 *      - Jwt-Secret-Key
 *      - Email-Service-Password
 *   3. Configure your app to read from Key Vault:
 * 
 *   builder.Configuration
 *       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
 *       .AddJsonFile($"appsettings.{environment}.json", optional: true)
 *       .AddAzureKeyVault(
 *           new Uri($"https://{keyVaultName}.vault.azure.net/"),
 *           new DefaultAzureCredential());
 * 
 * TODO: Implement Azure Key Vault integration before production
 * 
 */

/*
 * Step 4: Apply Migrations to Azure
 * 
 *   # Update local appsettings to point to Azure
 *   # Then run:
 *   
 *   dotnet ef database update --project Elganto_BackEnd
 *   
 *   # Or in Package Manager Console:
 *   
 *   Update-Database
 * 
 */

/*
 * Step 5: Enable Azure AD Authentication (Optional, Recommended)
 * 
 *   In Azure Portal:
 *   1. SQL Server → Authentication
 *   2. Enable "Azure AD Authentication"
 *   3. Set Azure AD admin
 *   4. Update connection string to use Azure.Identity
 * 
 *   NuGet Package:
 *   
 *   Install-Package Azure.Identity
 * 
 * TODO: Use Azure.Identity for connection instead of SQL password
 * 
 */

// ============================================================================
// PHASE 3: UPDATE APPLICATION CODE
// ============================================================================

/*
 * Update Program.cs for Azure Environment
 * 
 * CHANGES NEEDED:
 * 
 * 1. Replace hardcoded connection string with Key Vault
 * 2. Replace hardcoded JWT key with Key Vault
 * 3. Replace Gmail credentials with SendGrid or Azure Communication Services
 * 4. Update CORS to allow specific frontend domain
 * 5. Add health checks for Azure monitoring
 * 
 */

/*
 * Email Service Migration
 * 
 * CURRENT (EmailService.cs):
 * 
 *   private const string SmtpHost = "smtp.gmail.com";
 *   var senderEmail = "sending99email@gmail.com";
 *   var senderPassword = "rtrq vhks bplr gpxg";
 * 
 * RECOMMENDED ALTERNATIVES:
 * 
 * 1. Azure Communication Services (Recommended)
 *    - Install: Azure.Communication.Email
 *    - No SMTP needed
 *    - Better reliability and logging
 * 
 * 2. SendGrid
 *    - Install: SendGrid
 *    - Simple SMTP alternative
 *    - Good free tier
 * 
 * 3. Azure Service Bus + Functions
 *    - For async email processing
 *    - Better scalability
 * 
 * TODO: Replace EmailService implementation for production
 * 
 */

// ============================================================================
// PHASE 4: DATABASE MAINTENANCE & MONITORING
// ============================================================================

/*
 * Backup Strategy
 * 
 *   Azure SQL handles automated backups:
 *   - 7-day retention (Basic/Standard)
 *   - 35-day retention with Long-term Retention (LTR)
 *   
 * Configure in Azure Portal:
 *   SQL Database → Backups → Long-term retention policy
 * 
 * TODO: Configure backup retention policy
 * 
 */

/*
 * Monitoring & Alerting
 * 
 *   1. Enable Azure Monitor for SQL Database
 *   2. Create alerts for:
 *      - High CPU usage
 *      - Connection failures
 *      - Storage near limit
 *   3. Setup Application Insights for application metrics
 * 
 * TODO: Configure monitoring before production
 * 
 */

/*
 * Scaling
 * 
 *   As traffic grows, upgrade SQL tier:
 *   - Standard (S0-S12)
 *   - Premium (P1-P15)
 *   - Business Critical
 * 
 *   Configuration in Azure Portal:
 *   SQL Database → Compute + Storage → Select tier
 * 
 * TODO: Plan scaling strategy
 * 
 */

// ============================================================================
// TESTING MIGRATION
// ============================================================================

/*
 * Before going live:
 * 
 * 1. Test in Staging Environment
 *    - Deploy app pointing to Azure SQL
 *    - Run full integration test suite
 *    - Verify migrations applied successfully
 * 
 * 2. Performance Testing
 *    - Load test against Azure SQL
 *    - Monitor connection pool usage
 *    - Check query performance with Azure's Query Performance Insights
 * 
 * 3. Disaster Recovery Testing
 *    - Test backup restoration
 *    - Verify Point-in-Time Restore capability
 * 
 * TODO: Execute full migration testing plan
 * 
 */

// ============================================================================
// MIGRATION CHECKLIST
// ============================================================================

/*
 * 
 * PRE-MIGRATION
 * □ Create EF Core migrations (Phase 1, Step 2)
 * □ Update Program.cs to use MigrateAsync (Phase 1, Step 3)
 * □ Test migrations locally
 * 
 * AZURE SETUP
 * □ Create Azure SQL Server and Database (Phase 2, Step 1)
 * □ Create Azure Key Vault (Phase 2, Step 3)
 * □ Add secrets to Key Vault (Phase 2, Step 3)
 * □ Configure firewall rules (allow app service IP)
 * 
 * APPLICATION UPDATES
 * □ Update appsettings.Production.json (Phase 2, Step 2)
 * □ Implement Azure Key Vault integration (Phase 2, Step 3)
 * □ Update EmailService for production (Phase 3)
 * □ Update CORS settings (Phase 3)
 * □ Add health checks (Phase 3)
 * 
 * DATABASE MIGRATION
 * □ Apply migrations to Azure (Phase 2, Step 4)
 * □ Verify tables and relationships
 * □ Create initial admin user if needed
 * 
 * DEPLOYMENT
 * □ Test in staging environment
 * □ Configure monitoring and alerts (Phase 4)
 * □ Setup backup retention policy (Phase 4)
 * □ Perform disaster recovery test
 * □ Deploy to production
 * 
 * POST-MIGRATION
 * □ Monitor application and database health
 * □ Verify backups are working
 * □ Document any issues and resolutions
 * 
 */

// ============================================================================
// USEFUL REFERENCES
// ============================================================================

/*
 * 
 * Microsoft Documentation:
 * - EF Core Migrations: https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/
 * - Azure SQL Database: https://learn.microsoft.com/en-us/azure/azure-sql/database/sql-database-paas-overview
 * - Azure Key Vault: https://learn.microsoft.com/en-us/azure/key-vault/
 * - Azure Communication Services: https://learn.microsoft.com/en-us/azure/communication-services/
 * 
 * Useful Tools:
 * - SQL Server Management Studio (SSMS)
 * - Azure Data Studio
 * - Entity Framework Core Power Tools
 * 
 */
