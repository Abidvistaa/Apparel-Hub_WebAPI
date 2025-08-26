using Microsoft.EntityFrameworkCore;
using Application.Model.Models;

namespace Application.Model
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mark UserRole as keyless
            modelBuilder.Entity<UserRole>()
            .HasKey(x => new { x.UserId, x.RoleId });

        }
        public DbSet<TabUser> TabUsers { get; set; }
        public DbSet<WhiteBlackIP> WhiteBlackIP { get; set; }
        public DbSet<ProductCode> ProductCodes { get; set; }
        public DbSet<AcLogProductCode> AcLogProductCodes { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<AcLogVendor> AcLogVendor { get; set; }
        public DbSet<Incoming> Incomings { get; set; }
        public DbSet<AcLogIncoming> AcLogIncoming { get; set; }
        public DbSet<IncomingProduct> IncomingProducts { get; set; }
        public DbSet<AcLogIncomingProduct> AcLogIncomingProduct { get; set; }
        public DbSet<SorterTable> SorterTable { get; set; }
        public DbSet<AcLogSorterTable> AcLogSorterTable { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<AcLogEmployee> AcLogEmployees { get; set; }
        public DbSet<DropCode> DropCodes { get; set; }
        public DbSet<AcLogDropCode> AcLogDropCodes { get; set; }
        public DbSet<Processing> Processings { get; set; }
        public DbSet<AcLogProcessing> AcLogProcessings { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<AcLogCustomer> AcLogCustomer { get; set; }
        public DbSet<ExportingAgent> ExportingAgents { get; set; }
        public DbSet<AcLogExportingAgent> AcLogExportingAgent { get; set; }
        public DbSet<ForwardingAgent> ForwardingAgents { get; set; }
        public DbSet<AcLogForwardingAgent> AcLogForwardingAgent { get; set; }
        public DbSet<ReceiverMail> receiverMail { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<AcLogContainer> AcLogContainer { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductHistory> ProductHistory { get; set; }
        public DbSet<DeletedProduct> DeletedProduct { get; set; }
        public DbSet<ProductOut> ProductOuts { get; set; }
        public DbSet<ProductOutHistory> ProductOutHistory { get; set; }
        public DbSet<ReserveQty> ReserveQty { get; set; }
        public DbSet<HeadingWeight> HeadingWeight { get; set; }
        public DbSet<DeletedHeadingWeight> DeletedHeadingWeight { get; set; }
        public DbSet<WoodenBoxHeadingWeight> WoodenBoxHeadingWeight { get; set; }
        public DbSet<DeletedWoodenBoxHeadingWeight> DeletedWoodenBoxHeadingWeight { get; set; }
    }
}

