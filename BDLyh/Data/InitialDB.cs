using Microsoft.EntityFrameworkCore.Migrations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Data
{
    public class InitialDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DBLyhow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                      .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)",
                       nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)",
                       nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)",
                       nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable:
                       false) 
                 },
                 constraints: table =>
                 {
                    table.PrimaryKey("PK_Students", x => x.Id);
                  });
        }
      
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
            name: "Students");
        }
    }
}
