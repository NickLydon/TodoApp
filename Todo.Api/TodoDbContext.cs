using MassTransit;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoEntities;

namespace TodoApi;

public class TodoDbContext(DbContextOptions<TodoDbContext> options)
    : IdentityDbContext<TodoUser>(options)
{
    public DbSet<Todo> Todos => Set<Todo>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Todo>().Property(t => t.SyntheticId).ValueGeneratedNever();
        builder.Entity<Todo>().HasIndex(t => t.SyntheticId).IsUnique();

        builder
            .Entity<Todo>()
            .HasOne<TodoUser>()
            .WithMany()
            .HasForeignKey(t => t.OwnerId)
            .HasPrincipalKey(u => u.Id);

        builder.AddTransactionalOutboxEntities();

        base.OnModelCreating(builder);
    }
}
