using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademiaCodeSV.Api.Migrations
{
    /// <inheritdoc />
    public partial class RelacionInstructorCursos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Cursos_InstructorId",
                table: "Cursos",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cursos_Instructores_InstructorId",
                table: "Cursos",
                column: "InstructorId",
                principalTable: "Instructores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cursos_Instructores_InstructorId",
                table: "Cursos");

            migrationBuilder.DropIndex(
                name: "IX_Cursos_InstructorId",
                table: "Cursos");
        }
    }
}
