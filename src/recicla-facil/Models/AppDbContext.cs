using Microsoft.EntityFrameworkCore;
namespace recicla_facil.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<RecyclingStation> RecyclingStations { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<RecyclingStationMaterial> RecyclingStationMaterials { get; set; }
        public DbSet<GarbageCollection> GarbageCollections { get; set; }
        public DbSet<GarbageCollectionMaterial> GarbageCollectionMaterials { get; set; }
        public DbSet<GarbageCollectionFeedback> GarbageCollectionFeedbacks { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configurar chave composta
            modelBuilder.Entity<RecyclingStationMaterial>()
                .HasKey(rsm => new { rsm.RecyclingStationId, rsm.MaterialId });
            
            // Configurar índices únicos
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Document)
                .IsUnique();
            
            modelBuilder.Entity<Address>()
                .Property(a => a.Latitude)
                .HasPrecision(10, 8);
            
            modelBuilder.Entity<Address>()
                .Property(a => a.Longitude)
                .HasPrecision(11, 8);
            
            modelBuilder.Entity<GarbageCollectionMaterial>()
                .Property(g => g.WeightKg)
                .HasPrecision(8, 2);
            
            modelBuilder.Entity<RecyclingStationMaterial>()
                .Property(r => r.PointsPerKg)
                .HasPrecision(5, 2);
            
            // Seed de materiais
            modelBuilder.Entity<Material>().HasData(
                new Material { Id = 1, Name = "Papel", Description = "Papelão, jornais, revistas" },
                new Material { Id = 2, Name = "Plástico", Description = "Garrafas PET, sacolas, embalagens" },
                new Material { Id = 3, Name = "Metal", Description = "Latas de alumínio, ferro" },
                new Material { Id = 4, Name = "Vidro", Description = "Garrafas, potes, vidros em geral" },
                new Material { Id = 5, Name = "Eletrônicos", Description = "Computadores, celulares, baterias" }
            );
        }
    }
}
