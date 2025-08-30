using Microsoft.EntityFrameworkCore;

namespace ngowebsite.Models
{
    public class myContext : DbContext
    {
        public myContext(DbContextOptions<myContext> options) : base(options)
        {

        }

        public DbSet<tbladmin> tbl_admin { get; set; }

        public DbSet<tbluser> tbl_user { get; set; }

        public DbSet<ngo> tbl_ngo { get; set; }

        public DbSet<faq> tbl_faq { get; set; }

        public DbSet<Contact> tbl_contact { get; set; }

        public DbSet<donate> tbl_donate { get; set; }
        public DbSet<niche> tbl_niche { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<donate>()
                .HasOne(p => p.Niche)
                .WithMany(c => c.Donate)
                .HasForeignKey(p => p.nic_id);

        }

        public DbSet<payment> tbl_payment { get; set; }

        public DbSet<awedo> tbl_wedo { get; set; }

		public DbSet<amission> tbl_mission { get; set; }

		public DbSet<ateam> tbl_team { get; set; }

		public DbSet<acareer> tbl_career { get; set; }

		public DbSet<achieve> tbl_achieve { get; set; }

		public DbSet<asupporter> tbl_supporter { get; set; }

        public DbSet<aread> tbl_read { get; set; }

        public DbSet<gallery> tbl_gallery { get; set; }




    }
}
