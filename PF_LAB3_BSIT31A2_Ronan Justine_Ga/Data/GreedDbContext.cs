using Microsoft.EntityFrameworkCore;
using PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Models;

namespace PF_LAB3_BSIT31A2_Ronan_Justine_Ga.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Card entity
            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Rarity).IsRequired();
                entity.Property(e => e.Character).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Effect).HasMaxLength(200);
                entity.HasIndex(e => e.CardNumber).IsUnique();
            });

            // Seed initial data
            modelBuilder.Entity<Card>().HasData(
                new Card
                {
                    Id = 1,
                    Name = "Angel's Breath",
                    Rarity = "SS",
                    Character = "Gon Freecss",
                    CardNumber = 1,
                    Type = "Spell",
                    Description = "A healing spell that can cure any injury or illness.",
                    Effect = "Completely restores HP and removes all status ailments",
                    ImageUrl = "/images/cards/angels-breath.jpg",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 2,
                    Name = "Sword of Truth",
                    Rarity = "S",
                    Character = "Killua Zoldyck",
                    CardNumber = 2,
                    Type = "Item",
                    Description = "A legendary sword that can cut through any material.",
                    Effect = "Ignores defense and deals true damage",
                    ImageUrl = "/images/cards/sword-of-truth.jpg",
                    DateCreated = DateTime.Now
                },
                new Card
                {
                    Id = 3,
                    Name = "Magnetic Force",
                    Rarity = "A",
                    Character = "Kurapika",
                    CardNumber = 3,
                    Type = "Spell",
                    Description = "Manipulates magnetic fields to attract or repel objects.",
                    Effect = "Can move metal objects within a 10-meter radius",
                    ImageUrl = "/images/cards/magnetic-force.jpg",
                    DateCreated = DateTime.Now
                }
            );
        }
    }
}