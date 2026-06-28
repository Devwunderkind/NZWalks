using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext: DbContext 
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions): base(dbContextOptions) 
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }

        public DbSet<Region> Regions { get; set; }

        public DbSet<Walk> Walks { get; set; }

        public DbSet<Image> Images { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, Medium, Hard

            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                    Id = Guid.Parse("346c93b1-cf8f-4ec2-ac2d-c8c8ba48a583") ,
                    Name = "Easy"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("66ce02f5-d20c-4f3d-ad8d-064431146da0"),
                    Name = "Medium"
                },
                new Difficulty()
                {
                    Id = Guid.Parse("940cf117-4ec8-48c7-aada-4c4ac2083df7"),
                    Name = "Hard"
                }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<Difficulty>().HasData(difficulties);


            // Seed data for Regions
            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("2db5d163-5cf7-43df-8f2c-7c01a002f332"),
                    Name = "Auckland",
                    Code = "AKL",
                    RegionImageUrl =" https://upload.wikimedia.org/wikipedia/commons/4/48/Auckland_Skyline_from_Mt_Victoria.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("d74568fd-e5b5-4231-9238-8243b76d8c00"),
                    Name = "Northland",
                    Code = "NTL",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/3/3c/Cape_Reinga_lighthouse_Northland_New_Zealand_06.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("d3ff74ff-9972-416e-8e3c-a1147f4fd7d8"),
                    Name = "Nigeria",
                    Code = "NGN",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/5/5a/Lagos_Nigeria_Skyline.jpg"
                }, 
                new Region
                {
                    Id = Guid.Parse("1d99545a-b34d-40f0-b95e-87d1f63ecef1"),
                    Name = "Southland",
                    Code = "STL",
                    RegionImageUrl = null
                },
                new Region
                {
                    Id = Guid.Parse("42eade73-acdd-4a81-874a-da9d09f950b6"),
                    Name = "Wellington",
                    Code = "WGN",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/4/4a/Wellington_New_Zealand_view_from_Mount_Victoria.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("338415a2-a3ab-437d-959c-f2deb54ccb6d"),
                    Name = "Nelson",
                    Code = "NSN",
                    RegionImageUrl = "https://upload.wikimedia.org/wikipedia/commons/e/e8/Nelson_New_Zealand.jpg"

                },              
                new Region
                {
                    Id = Guid.Parse("  e24249be-56fe-4ccf-898b-e8b3bee3439e"),
                    Name = "Bay Of Plenty",
                    Code = "BOP",
                    RegionImageUrl = null
                }

            };

            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
