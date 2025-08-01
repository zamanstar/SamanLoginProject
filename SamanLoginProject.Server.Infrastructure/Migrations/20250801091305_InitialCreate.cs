using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SamanLoginProject.Server.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Username);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Username", "Address", "Email", "FirstName", "LastName", "PasswordHash", "PasswordSalt" },
                values: new object[,]
                {
                    { "admin", "vanak", "ahmadi@gmail.com", "ali", "ahmadi", "814F9A6C8F725680E1870FE8C9D695757CA8DAAE418A967BFA766020A4AAC5CB88F8E5D7A72AF0D5479936FED983BDBF8FCD725DC84B2B418C2335D5D8EE494C", new byte[] { 69, 122, 145, 131, 125, 66, 46, 30, 215, 101, 66, 14, 50, 154, 186, 0, 57, 155, 1, 148, 108, 25, 211, 70, 86, 207, 39, 174, 14, 126, 47, 173, 200, 245, 250, 78, 20, 38, 168, 175, 133, 17, 0, 167, 231, 216, 184, 155, 191, 210, 144, 167, 214, 220, 189, 124, 40, 254, 152, 6, 2, 31, 253, 82 } },
                    { "user1", "enghelab", "zamani@gmail.com", "amin", "zamani", "BF0DA80004927483CF42D18FB05AEDA295FB7DF979530FD80B63FA38723B8CC87C8087BBC3AD104C03B6A071B1D84F9DAC8BD51125985772E6D7E91D4404D8EC", new byte[] { 159, 153, 144, 92, 166, 87, 95, 69, 173, 112, 1, 29, 240, 42, 120, 227, 77, 198, 55, 149, 229, 206, 241, 9, 231, 231, 46, 185, 203, 230, 35, 56, 222, 47, 253, 210, 64, 4, 177, 19, 193, 176, 181, 21, 84, 168, 14, 244, 30, 20, 182, 131, 240, 89, 52, 185, 37, 120, 192, 213, 219, 230, 229, 235 } },
                    { "user2", "ferdos", "zandi@gmail.com", "sara", "zandi", "622915916D073413A6F9AE30B213F5B9D3CAFC586F38F0F743AE3E930AF35BAFD9D9BFF15F33D080E1B471D7AC2DCB5662B1D9C86350B3198B2B85882A119D60", new byte[] { 175, 140, 8, 180, 106, 38, 80, 28, 99, 185, 215, 139, 119, 31, 174, 69, 107, 40, 208, 186, 113, 206, 170, 155, 191, 63, 205, 154, 157, 89, 240, 98, 23, 118, 135, 227, 217, 144, 52, 93, 168, 171, 184, 182, 143, 205, 149, 108, 126, 71, 244, 50, 43, 133, 188, 253, 199, 183, 231, 169, 207, 233, 62, 126 } }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
