using MangoFusion_API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MangoFusion_API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<MenuItem>().HasData(new MenuItem
            {
                Id = 1,
                Name = "Samosa",
                Description = "Crispy and savory Indian pastry filled with spiced potatoes and peas.",
                Category = "Appetizer",
                Price = 15.0,
                Image = "images/Samosachutney.jpg",
                SpecialTag = "Top Rated"
            },
            new MenuItem
            {
                Id = 2,
                Name = "Paneer Tikka",
                Description = "Marinated cubes of paneer cheese grilled to perfection, served with mint chutney.",
                Category = "Appetizer",
                Price = 13.99,
                Image = "images/Paneer.png",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 3,
                Name = "Chicken Tikka Masala",
                Description = "Tender pieces of chicken cooked in a creamy tomato-based sauce, served with basmati rice.",
                Category = "Entree",
                Price = 20.99,
                Image = "images/chicken-tikka-masala.jpg",
                SpecialTag = "Best Seller"
            },
            new MenuItem
            {
                Id = 4,
                Name = "Garlic Naan",
                Description = "Soft and fluffy Indian bread topped with garlic and butter, perfect for scooping up curries.",
                Category = "Bread",
                Price = 5.99,
                Image = "images/garlic-butter-naan-4.jpg",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 5,
                Name = "Gulab Jamun",
                Description = "Deep-fried dumplings made from milk solids, soaked in a sweet syrup flavored with cardamom and rose water.",
                Category = "Dessert",
                Price = 7.99,
                Image = "images/gulab jamun.webp",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 6,
                Name = "Mango Lassi",
                Description = "A refreshing yogurt-based drink blended with ripe mangoes and a hint of cardamom.",
                Category = "Beverage",
                Price = 4.99,
                Image = "images/Mango Lassi.jpg",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 7,
                Name = "Butter Chicken",
                Description = "Succulent chicken pieces cooked in a rich and creamy tomato sauce, served with naan bread.",
                Category = "Entree",
                Price = 19.99,
                Image = "images/butterchicken-1024x682.jpg",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 8,
                Name = "Chole Bhature",
                Description = "Spicy chickpea curry served with deep-fried bread, a popular North Indian dish.",
                Category = "Entree",
                Price = 18.99,
                Image = "images/Chole_Bhature_from_Nagpur.jpg",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 9,
                Name = "Masala Dosa",
                Description = "Crispy rice and lentil crepe filled with a spiced potato mixture, served with coconut chutney and sambar.",
                Category = "Entree",
                Price = 14.99,
                Image = "images/masala dosa.webp",
                SpecialTag = ""
            },
            new MenuItem
            {
                Id = 10,
                Name = "Rogan Josh",
                Description = "Aromatic lamb curry cooked with a blend of spices, yogurt, and tomatoes, served with basmati rice.",
                Category = "Entree",
                Price = 21.99,
                Image = "images/rogan josh.webp",
                SpecialTag = ""
            }
            );
        }
    }
}
