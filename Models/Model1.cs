using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DoAnLTW_WebQuanLyTourDuLich.Models
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=TourDbContext")
        {
        }

        public virtual DbSet<User_tour> User_tour { get; set; }

        public virtual DbSet<Tours> Tours { get; set; }
        public virtual DbSet<Destinations> Destinations { get; set; }
        public virtual DbSet<Bookings> Bookings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User_tour>()
                .Property(e => e.ID_user)
                .IsUnicode(false);

            modelBuilder.Entity<User_tour>()
                .Property(e => e.Username)
                .IsUnicode(false);

            modelBuilder.Entity<User_tour>()
                .Property(e => e.Pass_word)
                .IsUnicode(false);

            modelBuilder.Entity<User_tour>()
                .Property(e => e.Email)
                .IsUnicode(false);
        }
    }
}
