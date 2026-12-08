using Application.Options;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Identity;

public class IdentitySeeder
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole<Guid>> _roles;
    private readonly AppDbContext _db;
    private readonly SeedAdminOptions _admin;
    private readonly DevSeedOptions _dev;
    private readonly TimeProvider _time;

    public IdentitySeeder(
        UserManager<ApplicationUser> users,
        RoleManager<IdentityRole<Guid>> roles,
        AppDbContext db,
        IOptions<SeedAdminOptions> admin,
        IOptions<DevSeedOptions> dev,
        TimeProvider time)
    {
        _users = users;
        _roles = roles;
        _db = db;
        _admin = admin.Value;
        _dev = dev.Value;
        _time = time;
    }

    public async Task SeedAsync(bool isDevelopment)
    {
        await SeedRolesAsync();

        await EnsureUserAsync(_admin.Email, _admin.FullName, _admin.Password, Roles.Admin);

        if (!isDevelopment) return;

        if (!string.IsNullOrWhiteSpace(_dev.ManagerEmail))
            await EnsureUserAsync(_dev.ManagerEmail, "Test Manager", _dev.ManagerPassword, Roles.CampaignManager);

        if (!string.IsNullOrWhiteSpace(_dev.DonorEmail))
            await EnsureUserAsync(_dev.DonorEmail, "Test Donor", _dev.DonorPassword, Roles.Donor);

        await SeedCategoriesAsync();
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in new[] { Roles.Admin, Roles.CampaignManager, Roles.Donor })
        {
            if (!await _roles.RoleExistsAsync(role))
                await _roles.CreateAsync(new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = role });
        }
    }

    private async Task EnsureUserAsync(string email, string fullName, string password, string role)
    {
        if (await _users.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            PreferredLanguage = "en",
            IsActive = true,
            CreatedAt = _time.GetUtcNow().UtcDateTime
        };

        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Seeding user '{email}' failed: {string.Join(", ", result.Errors.Select(e => e.Code))}");

        await _users.AddToRoleAsync(user, role);
    }

    private async Task SeedCategoriesAsync()
    {
        if (await _db.Categories.AnyAsync()) return;

        var now = _time.GetUtcNow().UtcDateTime;
        _db.Categories.AddRange(
            Category.Create("الصحة", "Health", now, "حملات الرعاية الصحية", "Healthcare campaigns"),
            Category.Create("التعليم", "Education", now, "حملات التعليم", "Education campaigns"),
            Category.Create("الإغاثة", "Relief", now, "حملات الإغاثة", "Relief campaigns"),
            Category.Create("الأيتام", "Orphans", now, "رعاية الأيتام", "Orphan care"),
            Category.Create("البيئة", "Environment", now, "حملات البيئة", "Environment campaigns"));

        await _db.SaveChangesAsync();
    }
}