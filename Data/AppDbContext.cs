using FirstApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Auth> Auths { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Email unique pour User
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            //Filtre global pour ne r�cup�rer que les utilisateurs actifs
            modelBuilder.Entity<User>().HasQueryFilter(u => u.IsActive);

            // Email unique pour Auth
            modelBuilder.Entity<Auth>().HasIndex(u => u.Email).IsUnique();

            // username unique pour Auth
            modelBuilder.Entity<Auth>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Auth>().HasQueryFilter(u => u.IsActive);

            // Role unique pour Role
            modelBuilder.Entity<Role>().HasIndex(u => u.RoleName).IsUnique();
            modelBuilder.Entity<Role>().HasQueryFilter(u => u.IsActive);

            // Appliquer IsActive par d�faut � toutes les entit�s h�ritant de BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseEntity.IsActive))
                    .HasDefaultValue(true);
            }
        }

        //public override int SaveChanges()
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<IBaseEntity>();
            foreach(var entry in entries)
            {
                string action = string.Empty;
                string value = string.Empty;

                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.IsActive = true;
                    action = "Created";
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    action = "Updated";
                }
                else if (entry.State == EntityState.Deleted)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    action = "Deleted";
                }

                /* Enregistrer les changements dans l'AuditLog
                if (!string.IsNullOrEmpty(action))
                {
                    //Recuperation de l'objet
                    value = System.Text.Json.JsonSerializer.Serialize(entry.CurrentValues.ToObject());

                    AuditLogs.Add(new AuditLog
                    {
                        TableName = entry.Entity.GetType().Name,
                        Responsable = "System",
                        Action = action,
                        Values = value
                    });
                }*/
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}