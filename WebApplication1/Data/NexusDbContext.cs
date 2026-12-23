using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Models.Identity;

namespace WebApplication1.Data
{
    public class NexusDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public NexusDbContext(DbContextOptions<NexusDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<City> Cities { get; set; }
        public virtual DbSet<ServiceArea> ServiceAreas { get; set; }
        public virtual DbSet<RetailShop> RetailShops { get; set; }
        public virtual DbSet<ConnectionType> ConnectionTypes { get; set; }
        public virtual DbSet<ServicePlan> ServicePlans { get; set; }
        public virtual DbSet<PlanRate> PlanRates { get; set; }
        public virtual DbSet<ConnectionOrder> ConnectionOrders { get; set; }
        public virtual DbSet<FeasibilityAssessment> FeasibilityAssessments { get; set; }
        public virtual DbSet<CustomerConnection> CustomerConnections { get; set; }
        public virtual DbSet<ConnectionHistory> ConnectionHistories { get; set; }
        public virtual DbSet<TechnicalWorkOrder> TechnicalWorkOrders { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<EquipmentAssignment> EquipmentAssignments { get; set; }
        public virtual DbSet<Vendor> Vendors { get; set; }
        public virtual DbSet<Purchase> Purchases { get; set; }
        public virtual DbSet<PurchaseItem> PurchaseItems { get; set; }
        public virtual DbSet<Discount> Discounts { get; set; }
        public virtual DbSet<Bill> Bills { get; set; }
        public virtual DbSet<BillItem> BillItems { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<CustomerDocument> CustomerDocuments { get; set; }
        public virtual DbSet<CustomerFeedback> CustomerFeedback { get; set; }
        public virtual DbSet<CustomerQuery> CustomerQueries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Decimal precision
            modelBuilder.Entity<Employee>(e => e.Property(x => x.Salary).HasColumnType("decimal(18,2)"));
            modelBuilder.Entity<PlanRate>(e => e.Property(x => x.RateAmount).HasColumnType("decimal(18,2)"));
            modelBuilder.Entity<Purchase>(e => e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)"));
            modelBuilder.Entity<PurchaseItem>(e =>
            {
                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
                e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            });
            modelBuilder.Entity<Bill>(e =>
            {
                e.Property(x => x.SubTotal).HasColumnType("decimal(18,2)");
                e.Property(x => x.TaxAmount).HasColumnType("decimal(18,2)");
                e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            });
            modelBuilder.Entity<BillItem>(e =>
            {
                e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
                e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
            });
            modelBuilder.Entity<Payment>(e => e.Property(x => x.Amount).HasColumnType("decimal(18,2)"));
            modelBuilder.Entity<Discount>(e => e.Property(x => x.Amount).HasColumnType("decimal(18,2)"));

            // Unique indexes
            modelBuilder.Entity<Employee>(e => e.HasIndex(x => x.EmployeeCode).IsUnique());
            modelBuilder.Entity<Customer>(e => e.HasIndex(x => x.Email).IsUnique());
            modelBuilder.Entity<Customer>(e => e.HasIndex(x => x.Phone).IsUnique());
            modelBuilder.Entity<City>(e => e.HasIndex(x => x.Name).IsUnique());
            modelBuilder.Entity<ConnectionType>(e => e.HasIndex(x => x.Name).IsUnique());
            modelBuilder.Entity<ServicePlan>(e => e.HasIndex(x => new { x.Name, x.ConnectionTypeId }).IsUnique());
            modelBuilder.Entity<ConnectionOrder>(e => e.HasIndex(x => x.Id));
            modelBuilder.Entity<CustomerConnection>(e => e.HasIndex(x => x.ConnectionNumber).IsUnique());
            modelBuilder.Entity<TechnicalWorkOrder>(e => e.HasIndex(x => x.Id));
            modelBuilder.Entity<Product>(e => e.HasIndex(x => x.Id));
            modelBuilder.Entity<Vendor>(e => e.HasIndex(x => x.Name).IsUnique());
            modelBuilder.Entity<Purchase>(e => e.HasIndex(x => x.Id));
            modelBuilder.Entity<Discount>(e => e.HasIndex(x => x.Name).IsUnique());
            modelBuilder.Entity<Bill>(e => e.HasIndex(x => x.BillNumber).IsUnique());
            modelBuilder.Entity<Payment>(e => e.HasIndex(x => x.Id));

            // Foreign key relationships
            modelBuilder.Entity<Customer>()
                .HasOne(x => x.City)
                .WithMany(x => x.Customers)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Customer>()
                .HasOne(x => x.ApplicationUser)
                .WithMany(x => x.Customers)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ConnectionOrder>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.ConnectionOrders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ConnectionOrder>()
                .HasOne(x => x.ServicePlan)
                .WithMany(x => x.ConnectionOrders)
                .HasForeignKey(x => x.ServicePlanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServicePlan>()
                .HasOne(x => x.ConnectionType)
                .WithMany(x => x.ServicePlans)
                .HasForeignKey(x => x.ConnectionTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PlanRate>()
                .HasOne(x => x.ServicePlan)
                .WithMany(x => x.PlanRates)
                .HasForeignKey(x => x.ServicePlanId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FeasibilityAssessment>()
                .HasOne(x => x.ConnectionOrder)
                .WithOne(x => x.FeasibilityAssessment)
                .HasForeignKey<FeasibilityAssessment>(x => x.ConnectionOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerConnection>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.CustomerConnections)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerConnection>()
                .HasOne(x => x.ServicePlan)
                .WithMany(x => x.CustomerConnections)
                .HasForeignKey(x => x.ServicePlanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ConnectionHistory>()
                .HasOne(x => x.CustomerConnection)
                .WithMany(x => x.ConnectionHistories)
                .HasForeignKey(x => x.CustomerConnectionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ConnectionHistory>()
                .HasOne(x => x.ChangedByEmployee)
                .WithMany(x => x.ConnectionHistories)
                .HasForeignKey(x => x.ChangedByEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<TechnicalWorkOrder>()
                .HasOne(x => x.ConnectionOrder)
                .WithOne(x => x.TechnicalWorkOrder)
                .HasForeignKey<TechnicalWorkOrder>(x => x.ConnectionOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TechnicalWorkOrder>()
                .HasOne(x => x.AssignedEmployee)
                .WithMany(x => x.AssignedWorkOrders)
                .HasForeignKey(x => x.AssignedEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<RetailShop>()
                .HasOne(x => x.ServiceArea)
                .WithMany(x => x.RetailShops)
                .HasForeignKey(x => x.ServiceAreaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServiceArea>()
                .HasOne(x => x.City)
                .WithMany(x => x.ServiceAreas)
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EquipmentAssignment>()
                .HasOne(x => x.Product)
                .WithMany(x => x.EquipmentAssignments)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EquipmentAssignment>()
                .HasOne(x => x.CustomerConnection)
                .WithMany(x => x.EquipmentAssignments)
                .HasForeignKey(x => x.CustomerConnectionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Purchase>()
                .HasOne(x => x.Vendor)
                .WithMany(x => x.Purchases)
                .HasForeignKey(x => x.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(x => x.Purchase)
                .WithMany(x => x.PurchaseItems)
                .HasForeignKey(x => x.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PurchaseItem>()
                .HasOne(x => x.Product)
                .WithMany(x => x.PurchaseItems)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bill>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Bills)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BillItem>()
                .HasOne(x => x.Bill)
                .WithMany(x => x.BillItems)
                .HasForeignKey(x => x.BillId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Payment>()
                .HasOne(x => x.Bill)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.BillId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerDocument>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerFeedback>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Feedback)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CustomerQuery>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.Queries)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerQuery>()
                .HasOne(x => x.AssignedEmployee)
                .WithMany(x => x.AssignedQueries)
                .HasForeignKey(x => x.AssignedEmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            // Identity table names
            modelBuilder.Entity<ApplicationUser>(entity => entity.ToTable("AspNetUsers"));
            modelBuilder.Entity<ApplicationRole>(entity => entity.ToTable("AspNetRoles"));
        }
    }
}
