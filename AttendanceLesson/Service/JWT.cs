using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using AttendanceLesson.DataBase.Models;

namespace AttendanceLesson.Service;

public class JWT
{
    public static string GenToken(User us, IConfiguration cfg)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, us.Id.ToString()),
            new Claim(ClaimTypes.Name, us.Name),
            new Claim(ClaimTypes.Role, us.Role!.Name),
            new Claim("archive", us.IsArchive.ToString(), ClaimValueTypes.Boolean)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["JWT:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: cfg["JWT:Issuer"],
            audience: cfg["JWT:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
