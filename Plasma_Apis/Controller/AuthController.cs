//using DocumentFormat.OpenXml.InkML;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using Plasma_Apis.Data;
//using Plasma_Apis.DTO_Models;
//using Plasma_Apis.Models;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//[ApiController]
//[Route("api/[controller]")]
//public class AuthController : ControllerBase
//{
//    private readonly ApplicationDbContext _db;
//    private readonly IConfiguration _config;

//    public AuthController(ApplicationDbContext db, IConfiguration config)
//    {
//        _db = db;
//        _config = config;
//    }

//    [HttpPost("register")]
//    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
//    {
//        if (!ModelState.IsValid)
//            return BadRequest(ModelState);

//        var username = dto.Username.Trim().ToLowerInvariant();
//        var email = dto.Email.Trim().ToLowerInvariant();

//        if (await _db.Users.AnyAsync(u => u.Username == username))
//            return Conflict(new { message = "Username already taken." });

//        if (await _db.Users.AnyAsync(u => u.Email == email))
//            return Conflict(new { message = "Email already registered." });

//        var department = await _db.Departments.FindAsync(dto.DepartmentId);
//        if (department == null)
//            return BadRequest(new { message = "Department not found." });

//        // 🔐 Role validation
//        var allowedRoles = new[] { "Admin", "Manager", "Employee", "Senior Manager", "MarketingPerson", "TechnicalPerson", "CommercialPerson" };

//        var role = "Employee";

//        if (!string.IsNullOrWhiteSpace(dto.Role) &&
//            allowedRoles.Any(r => r.Equals(dto.Role.Trim(), StringComparison.OrdinalIgnoreCase)))
//        {
//            role = dto.Role.Trim();
//        }

//        using var transaction = await _db.Database.BeginTransactionAsync();

//        try
//        {
//            // Normalize name once
//            var normalizedName = dto.Name.Trim().ToLower();

//            // 🔎 Check if employee already exists
//            var employee = await _db.Employees
//                .FirstOrDefaultAsync(e => e.Name.ToLower() == normalizedName);

//            if (employee == null)
//            {
//                // ✅ Create only if not exists
//                employee = new Employee
//                {
//                    Name = dto.Name.Trim(),
//                    DepartmentId = dto.DepartmentId
//                };

//                _db.Employees.Add(employee);
//                await _db.SaveChangesAsync();
//            }

//            var user = new AppUser
//            {
//                Username = username,
//                Email = email,
//                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
//                Role = role,
//                EmployeeId = employee.Id,
//                DepartmentId = dto.DepartmentId
//            };

//            _db.Users.Add(user);
//            await _db.SaveChangesAsync();

//            await transaction.CommitAsync();

//            // ✅ Load employee before generating token
//            user.Employee = employee;

//            var tokenResp = GenerateToken(user);
//            return Ok(tokenResp);
//        }
//        catch (Exception ex)
//        {
//            await transaction.RollbackAsync();
//            return StatusCode(500, new
//            {
//                message = "Registration failed.",
//                error = ex.Message
//            });
//        }
//    }

//    [HttpPost("login")]
//    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
//    {
//        var query = dto.UsernameOrEmail.Trim().ToLowerInvariant();

//        // ✅ CRITICAL: Include Employee in the query
//        var user = await _db.Users
//            .Include(u => u.Employee)  // ✅ Load employee data
//            .FirstOrDefaultAsync(u => u.Username == query || u.Email == query);

//        if (user == null)
//            return Unauthorized(new ProblemDetails { Title = "Invalid credentials." });

//        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
//            return Unauthorized(new ProblemDetails { Title = "Invalid credentials." });

//        var tokenResp = GenerateToken(user);
//        return Ok(tokenResp);
//    }

//    private AuthResponseDto GenerateToken(AppUser user)
//    {
//        var jwt = _config.GetSection("Jwt");

//        // 🔐 Validate config (prevents silent 500 in prod)
//        var jwtKey = jwt["Key"];
//        if (string.IsNullOrWhiteSpace(jwtKey))
//            throw new Exception("JWT Key is missing in configuration");

//        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
//        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//        var expiresMinutes = int.TryParse(jwt["ExpiresMinutes"], out var m) ? m : 60;
//        var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

//        // ✅ Build claims safely
//        var claims = new List<Claim>
//        {
//            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
//            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
//            new Claim(ClaimTypes.Role, user.Role ?? "Employee"),
//            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
//        };

//        // ✅ Add employeeId ONLY if present
//        if (user.EmployeeId.HasValue)
//        {
//            claims.Add(new Claim("employeeId", user.EmployeeId.Value.ToString()));
//        }

//        // ✅ NEW: Add employee name to JWT token for MarketingPerson filtering
//        if (user.Employee != null && !string.IsNullOrWhiteSpace(user.Employee.Name))
//        {
//            claims.Add(new Claim("employeeName", user.Employee.Name));
//        }

//        var token = new JwtSecurityToken(
//            issuer: jwt["Issuer"],
//            audience: jwt["Audience"],
//            claims: claims,
//            expires: expires,
//            signingCredentials: creds
//        );

//        return new AuthResponseDto
//        {
//            Token = new JwtSecurityTokenHandler().WriteToken(token),
//            Username = user.Username,
//            Role = user.Role,
//            ExpiresAtUtc = DateTime.SpecifyKind(expires, DateTimeKind.Utc)
//        };
//    }


//    [HttpGet("search")]
//    public async Task<IActionResult> SearchEmployees([FromQuery] string? term)
//    {
//        // ✅ Return all employees if term is empty or null
//        var query = _db.Employees.AsQueryable();

//        if (!string.IsNullOrWhiteSpace(term))
//        {
//            query = query.Where(e => e.Name.ToLower().Contains(term.ToLower()));
//        }

//        var employees = await query
//            .Select(e => new
//            {
//                e.Id,
//                e.Name,
//                e.DepartmentId
//            })
//            .OrderBy(e => e.Name)
//            .Take(100)
//            .ToListAsync();

//        return Ok(employees);
//    }

//    [HttpGet("users-by-role")]
//    public async Task<IActionResult> GetUsersByRole([FromQuery] string role)
//    {
//        if (string.IsNullOrWhiteSpace(role))
//            return BadRequest(new { message = "Role is required." });

//        var users = await _db.Users
//            .Where(u => u.Role.ToLower() == role.ToLower())
//            .Select(u => new
//            {
//                u.Id,
//                u.Username,
//                u.Email,
//                u.Role,
//                u.DepartmentId,
//                u.EmployeeId
//            })
//            .OrderBy(u => u.Username)
//            .ToListAsync();

//        return Ok(users);
//    }
//}