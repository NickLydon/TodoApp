using MassTransit;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TodoEntities;

namespace TodoApi;

public class TodoDbContext(DbContextOptions<TodoDbContext> options)
    : IdentityDbContext<TodoUser>(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<TodoList> TodoLists => Set<TodoList>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<TodoList>().Property(tl => tl.Version).IsConcurrencyToken();
        builder.Entity<TodoList>().Property(tl => tl.Title).HasMaxLength(100);
        builder.Entity<TodoList>().Property(tl => tl.OwnerId).HasMaxLength(100);
        builder.Entity<TodoList>().HasIndex(tl => new { tl.OwnerId, tl.Title }).IsUnique();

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
