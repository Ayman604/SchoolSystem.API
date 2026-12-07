using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.Persistence.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemovePostsAndMedia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql("DROP TABLE IF EXISTS [Student];");
            migrationBuilder.Sql("DROP TABLE IF EXISTS [Course];");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
