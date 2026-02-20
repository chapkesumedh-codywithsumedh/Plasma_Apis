//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using Plasma_Apis.Data;
//using Plasma_Apis.Models;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//[ApiController]
//[Route("Sso")]
//public class SsoController : Controller
//{
//    private readonly ApplicationDbContext _db;


//    public SsoController(ApplicationDbContext db)
//    {
//        _db = db;
//    }

//    [HttpGet("ExternalLogin")]
//    public async Task<IActionResult> ExternalLogin(string token)
//    {
//        if (string.IsNullOrWhiteSpace(token))
//        {
//            return BadRequest("Missing token");
//        }

//        // 1) Clean token – remove Bearer + spaces
//        token = token.Trim();
//        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
//        {
//            token = token.Substring("Bearer ".Length).Trim();
//        }

//        Console.WriteLine($"[SsoController] Incoming token (first 30): {token[..Math.Min(30, token.Length)]}...");

//        var handler = new JwtSecurityTokenHandler();

//        // 2) Decode without validation (just to see claims)
//        try
//        {
//            var readable = handler.ReadJwtToken(token);
//            var rawIssuer = readable.Issuer;
//            var rawAudiences = string.Join(",", readable.Audiences);
//            var rawSub = readable.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
//            var rawEmail = readable.Claims.FirstOrDefault(c => c.Type == "email")?.Value;

//            Console.WriteLine($"[SsoController] Token payload: iss={rawIssuer}, aud={rawAudiences}, sub={rawSub}, email={rawEmail}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"[SsoController] ReadJwtToken failed: {ex.Message}");
//            return Unauthorized("Invalid token format");
//        }

//        // 3) Validate JWT from CentralAuth
//        var validationParams = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = "https://auth.mycompany.com",
//            ValidAudience = "my-apps",
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes("THIS_SHOULD_BE_A_LONG_RANDOM_SECRET_KEY"))
//        };

//        ClaimsPrincipal principal;
//        try
//        {
//            principal = handler.ValidateToken(token, validationParams, out _);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"[SsoController] Token validation failed: {ex.Message}");
//            return Unauthorized("Invalid token");
//        }

//        // 2) Read user info from token
//        var centralUserId = principal.FindFirst("sub")?.Value
//                            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//        var email = principal.FindFirst("email")?.Value
//                    ?? principal.FindFirst(ClaimTypes.Email)?.Value;

//        var role = principal.FindFirst("role")?.Value
//                   ?? principal.FindFirst(ClaimTypes.Role)?.Value
//                   ?? "Employee";

//        if (centralUserId == null || email == null)
//        {
//            Console.WriteLine("[SsoController] Missing sub/email in token claims");
//            return Unauthorized("Invalid token claims");
//        }

//        var centralIdInt = int.Parse(centralUserId);

//        var appUser = _db.Users.FirstOrDefault(u => u.CentralUserId == centralIdInt);
//        if (appUser == null)
//        {
//            appUser = new AppUser
//            {
//                CentralUserId = centralIdInt,
//                Email = email,
//                Username = email,
//                Role = role,
//            };

//            _db.Users.Add(appUser);
//            _db.SaveChanges();
//        }

//        var claims = new List<Claim>
//    {
//        new Claim(ClaimTypes.NameIdentifier, appUser.Id.ToString()),
//        new Claim(ClaimTypes.Name, appUser.Username ?? email),
//        new Claim(ClaimTypes.Email, appUser.Email ?? ""),
//        new Claim(ClaimTypes.Role, appUser.Role ?? "Employee"),
//        new Claim("CentralUserId", centralUserId)
//    };

//        var identity = new ClaimsIdentity(
//            claims,
//            CookieAuthenticationDefaults.AuthenticationScheme);

//        await HttpContext.SignInAsync(
//            CookieAuthenticationDefaults.AuthenticationScheme,
//            new ClaimsPrincipal(identity));

//        var frontendUrl = "http://localhost:50464/";
//        var redirectUrl = $"{frontendUrl}?token={Uri.EscapeDataString(token)}";
//        return Redirect(redirectUrl);

//    }
//}