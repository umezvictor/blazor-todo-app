using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace MainWebApp;

public sealed class ApplicationDbContext(
      DbContextOptions<ApplicationDbContext> options
  ) : IdentityDbContext<User>(options)
{
    public DbSet<TodoItem> TodoItems { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {

        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

}
