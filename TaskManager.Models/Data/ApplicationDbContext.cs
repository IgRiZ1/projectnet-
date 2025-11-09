using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManager.Models.Models;

namespace TaskManager.Models.Data;

/// <summary>
/// Application database context with Identity support
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<Task> Tasks { get; set; }
    public DbSet<Client> Clients { get; set; }

    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Use User Secrets for connection string
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<ApplicationDbContext>()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Server=(localdb)\\mssqllocaldb;Database=TaskManagerDb;Trusted_Connection=True;MultipleActiveResultSets=true";

            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure relationships
        builder.Entity<Project>()
            .HasOne(p => p.Client)
            .WithMany(c => c.Projects)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Task>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Task>()
            .HasOne(t => t.AssignedToUser)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure soft delete global query filters
        builder.Entity<Task>().HasQueryFilter(t => !t.IsDeleted);
        builder.Entity<Project>().HasQueryFilter(p => !p.IsDeleted);
        builder.Entity<Client>().HasQueryFilter(c => !c.IsDeleted);
        builder.Entity<ApplicationUser>().HasQueryFilter(u => !u.IsDeleted);

        // Seed data
        SeedData(builder);
    }

    private void SeedData(ModelBuilder builder)
    {
        // Seed Roles
        var adminRoleId = Guid.NewGuid().ToString();
        var managerRoleId = Guid.NewGuid().ToString();
        var employeeRoleId = Guid.NewGuid().ToString();

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = adminRoleId, Name = "Admin", NormalizedName = "ADMIN" },
            new IdentityRole { Id = managerRoleId, Name = "Manager", NormalizedName = "MANAGER" },
            new IdentityRole { Id = employeeRoleId, Name = "Employee", NormalizedName = "EMPLOYEE" }
        );

        // Seed Users
        var adminUserId = Guid.NewGuid().ToString();
        var employeeUserId = Guid.NewGuid().ToString();

        var passwordHasher = new PasswordHasher<ApplicationUser>();

        var adminUser = new ApplicationUser
        {
            Id = adminUserId,
            UserName = "admin@taskmanager.com",
            NormalizedUserName = "ADMIN@TASKMANAGER.COM",
            Email = "admin@taskmanager.com",
            NormalizedEmail = "ADMIN@TASKMANAGER.COM",
            EmailConfirmed = true,
            FirstName = "John",
            LastName = "Administrator",
            Department = "IT",
            IsDeleted = false,
            CreatedDate = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Admin123!");

        var employeeUser = new ApplicationUser
        {
            Id = employeeUserId,
            UserName = "employee@taskmanager.com",
            NormalizedUserName = "EMPLOYEE@TASKMANAGER.COM",
            Email = "employee@taskmanager.com",
            NormalizedEmail = "EMPLOYEE@TASKMANAGER.COM",
            EmailConfirmed = true,
            FirstName = "Jane",
            LastName = "Employee",
            Department = "Development",
            IsDeleted = false,
            CreatedDate = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        employeeUser.PasswordHash = passwordHasher.HashPassword(employeeUser, "Employee123!");

        builder.Entity<ApplicationUser>().HasData(adminUser, employeeUser);

        // Seed User Roles
        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string> { UserId = adminUserId, RoleId = adminRoleId },
            new IdentityUserRole<string> { UserId = employeeUserId, RoleId = employeeRoleId }
        );

        // Seed Clients (5 dummy objects)
        var clients = new List<Client>
        {
            new Client { Id = 1, Name = "Acme Corporation", Email = "contact@acme.com", Phone = "+31 20 123 4567", Address = "Damrak 1, 1012 LG Amsterdam", IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Client { Id = 2, Name = "Tech Solutions BV", Email = "info@techsolutions.nl", Phone = "+31 10 234 5678", Address = "Coolsingel 42, 3011 AD Rotterdam", IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Client { Id = 3, Name = "Global Industries", Email = "hello@globalind.com", Phone = "+31 30 345 6789", Address = "Domplein 10, 3512 JC Utrecht", IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Client { Id = 4, Name = "Digital Ventures", Email = "contact@digitalventures.nl", Phone = "+31 50 456 7890", Address = "Grote Markt 15, 9712 JH Groningen", IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Client { Id = 5, Name = "Innovation Labs", Email = "info@innovationlabs.com", Phone = "+31 40 567 8901", Address = "Stationsplein 20, 5611 AB Eindhoven", IsDeleted = false, CreatedDate = DateTime.UtcNow }
        };
        builder.Entity<Client>().HasData(clients);

        // Seed Projects (5 dummy objects)
        var projects = new List<Project>
        {
            new Project { Id = 1, Name = "Website Redesign", Description = "Complete redesign of corporate website", ClientId = 1, StartDate = DateTime.UtcNow.AddMonths(-2), EndDate = DateTime.UtcNow.AddMonths(2), IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Project { Id = 2, Name = "Mobile App Development", Description = "iOS and Android mobile application", ClientId = 2, StartDate = DateTime.UtcNow.AddMonths(-1), EndDate = DateTime.UtcNow.AddMonths(5), IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Project { Id = 3, Name = "Cloud Migration", Description = "Migrate infrastructure to Azure cloud", ClientId = 3, StartDate = DateTime.UtcNow.AddMonths(-3), EndDate = DateTime.UtcNow.AddMonths(3), IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Project { Id = 4, Name = "E-commerce Platform", Description = "Build new online shopping platform", ClientId = 4, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow.AddMonths(6), IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Project { Id = 5, Name = "Data Analytics Dashboard", Description = "Real-time business intelligence dashboard", ClientId = 5, StartDate = DateTime.UtcNow.AddMonths(-1), EndDate = DateTime.UtcNow.AddMonths(4), IsDeleted = false, CreatedDate = DateTime.UtcNow }
        };
        builder.Entity<Project>().HasData(projects);

        // Seed Tasks (5 dummy objects)
        var tasks = new List<Task>
        {
            new Task { Id = 1, Title = "Design Homepage Layout", Description = "Create wireframes and mockups for homepage", ProjectId = 1, AssignedToUserId = employeeUserId, Priority = "High", DueDate = DateTime.UtcNow.AddDays(7), Status = "InProgress", IsCompleted = false, IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Task { Id = 2, Title = "Implement User Authentication", Description = "Set up login and registration system", ProjectId = 2, AssignedToUserId = employeeUserId, Priority = "Critical", DueDate = DateTime.UtcNow.AddDays(14), Status = "Pending", IsCompleted = false, IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Task { Id = 3, Title = "Database Backup Strategy", Description = "Implement automated backup solution", ProjectId = 3, AssignedToUserId = null, Priority = "High", DueDate = DateTime.UtcNow.AddDays(10), Status = "Pending", IsCompleted = false, IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Task { Id = 4, Title = "Payment Gateway Integration", Description = "Integrate Stripe payment processing", ProjectId = 4, AssignedToUserId = employeeUserId, Priority = "Critical", DueDate = DateTime.UtcNow.AddDays(21), Status = "Pending", IsCompleted = false, IsDeleted = false, CreatedDate = DateTime.UtcNow },
            new Task { Id = 5, Title = "Create Data Visualization Charts", Description = "Build interactive charts for dashboard", ProjectId = 5, AssignedToUserId = employeeUserId, Priority = "Medium", DueDate = DateTime.UtcNow.AddDays(30), Status = "InProgress", IsCompleted = false, IsDeleted = false, CreatedDate = DateTime.UtcNow }
        };
        builder.Entity<Task>().HasData(tasks);
    }
}

