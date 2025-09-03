using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Exit_Interview_Analytics.Migrations
{
    /// <inheritdoc />
    public partial class AddIsOtherToSurveyQuestionOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOther",
                table: "SurveyQuestionOptions",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOther",
                table: "SurveyQuestionOptions");
        }
    }
}
