using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Models.Data;
using TaskManager.Models.Models;

namespace TaskManager.WPF.Services;

/// <summary>
/// Service for handling authentication and user management
/// </summary>
public class AuthService : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly PasswordHasher<ApplicationUser> _passwordHasher;

    public AuthService()
    {
        _context = new ApplicationDbContext();
        var userStore = new UserStore<ApplicationUser>(_context);
        
        _userManager = new UserManager<ApplicationUser>(
            userStore,
            null,
            new PasswordHasher<ApplicationUser>(),
            new[] { new UserValidator<ApplicationUser>() },
            new[] { new PasswordValidator<ApplicationUser>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null,
            null);

        var roleStore = new RoleStore<IdentityRole>(_context);
        _roleManager = new RoleManager<IdentityRole>(
            roleStore,
            new[] { new RoleValidator<IdentityRole>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null);

        _passwordHasher = new PasswordHasher<ApplicationUser>();
    }

    public async Task<ApplicationUser?> LoginAsync(string email, string password)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || user.IsDeleted)
                return null;

            var result = await _userManager.CheckPasswordAsync(user, password);
            return result ? user : null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<List<string>> GetUserRolesAsync(ApplicationUser user)
    {
        try
        {
            return (await _userManager.GetRolesAsync(user)).ToList();
        }
        catch
        {
            return new List<string>();
        }
    }

    public async Task<IdentityResult> RegisterAsync(ApplicationUser user, string password)
    {
        try
        {
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                // Assign default Employee role
                await _userManager.AddToRoleAsync(user, "Employee");
                await _context.SaveChangesAsync();
            }
            return result;
        }
        catch (Exception ex)
        {
            return IdentityResult.Failed(new IdentityError { Description = ex.Message });
        }
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        _context?.Dispose();
        _userManager?.Dispose();
        _roleManager?.Dispose();
    }
}

