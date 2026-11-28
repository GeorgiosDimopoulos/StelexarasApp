using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StelexarasApp.DataAccess.Migrations.AppDb
{
    /// <summary>
    /// The XwrosName -> PlaceName and Paidi -> Child renames were made by editing InitialCreate,
    /// so databases created before that still have the old column names.
    /// Each rename only runs if the old column still exists, so this is a no-op on fresh databases.
    /// </summary>
    public partial class RenameLegacyColumns : Migration
    {
        private static readonly (string Table, string OldName, string NewName)[] Renames =
        [
            ("Tomearxes", "XwrosName", "PlaceName"),
            ("Koinotarxes", "XwrosName", "PlaceName"),
            ("Omadarxes", "XwrosName", "PlaceName"),
            ("Anwtatos", "XwrosName", "PlaceName"),
            ("Ekpaideutes", "XwrosName", "PlaceName"),
            ("EidikoStelexos", "XwrosName", "PlaceName"),
            ("Paidia", "PaidiType", "ChildType"),
            ("Paidia", "SeAdeia", "IsOnLeave"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (table, oldName, newName) in Renames)
                migrationBuilder.Sql(RenameIfExists(table, oldName, newName));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (table, oldName, newName) in Renames)
                migrationBuilder.Sql(RenameIfExists(table, newName, oldName));
        }

        private static string RenameIfExists(string table, string from, string to) => $"""
            IF COL_LENGTH(N'dbo.{table}', N'{from}') IS NOT NULL
               AND COL_LENGTH(N'dbo.{table}', N'{to}') IS NULL
                EXEC sp_rename N'dbo.{table}.{from}', N'{to}', N'COLUMN';
            """;
    }
}
