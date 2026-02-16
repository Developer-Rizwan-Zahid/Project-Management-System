using Microsoft.EntityFrameworkCore.Migrations;

namespace LinearPMBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityLogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create ActivityLogs table if it does not exist (idempotent)
            migrationBuilder.Sql(@"
                CREATE TABLE IF NOT EXISTS ""ActivityLogs"" (
                    ""Id"" SERIAL PRIMARY KEY,
                    ""ProjectId"" INTEGER NULL,
                    ""TaskId"" INTEGER NULL,
                    ""ActorId"" INTEGER NULL,
                    ""Action"" VARCHAR(80) NOT NULL,
                    ""Details"" VARCHAR(512),
                    ""ActorName"" VARCHAR(120) NOT NULL,
                    ""CreatedAt"" TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
                    CONSTRAINT ""FK_ActivityLogs_Projects_ProjectId"" FOREIGN KEY (""ProjectId"") REFERENCES ""Projects""(""Id"") ON DELETE SET NULL,
                    CONSTRAINT ""FK_ActivityLogs_Tasks_TaskId"" FOREIGN KEY (""TaskId"") REFERENCES ""Tasks""(""Id"") ON DELETE SET NULL,
                    CONSTRAINT ""FK_ActivityLogs_Users_ActorId"" FOREIGN KEY (""ActorId"") REFERENCES ""Users""(""Id"") ON DELETE SET NULL
                );

                CREATE INDEX IF NOT EXISTS ""IX_ActivityLogs_ProjectId"" ON ""ActivityLogs""(""ProjectId"");
                CREATE INDEX IF NOT EXISTS ""IX_ActivityLogs_TaskId"" ON ""ActivityLogs""(""TaskId"");
                CREATE INDEX IF NOT EXISTS ""IX_ActivityLogs_ActorId"" ON ""ActivityLogs""(""ActorId"");
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop table only if it exists (idempotent)
            migrationBuilder.Sql(@"DROP TABLE IF EXISTS ""ActivityLogs"";");
        }
    }
}



