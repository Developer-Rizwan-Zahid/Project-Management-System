using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace LinearPMBackend.Migrations
{
    /// <inheritdoc />
    public partial class NotificationModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use SQL to create Notifications table only if it doesn't exist
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""Notifications"" (
                    ""Id"" SERIAL PRIMARY KEY,
                    ""UserId"" INTEGER NOT NULL,
                    ""Message"" VARCHAR(280) NOT NULL,
                    ""IsRead"" BOOLEAN NOT NULL DEFAULT FALSE,
                    ""CreatedAt"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
                    CONSTRAINT ""FK_Notifications_Users_UserId"" 
                        FOREIGN KEY (""UserId"") 
                        REFERENCES ""Users""(""Id"") 
                        ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS ""IX_Notifications_UserId"" ON ""Notifications""(""UserId"");
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");
        }
    }
}
