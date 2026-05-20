using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace CarShowroomApp
{
    public partial class CarShowroomEntities : DbContext
    {
        public CarShowroomEntities()
            : base("name=CarShowroomEntities")
        {
        }
        public virtual DbSet<Client> Clients { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<Request> Requests { get; set; }
        public virtual DbSet<Contract> Contracts { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        // Добавьте этот метод:
        private static CarShowroomEntities _context;
        public static CarShowroomEntities GetContext()
        {
            if (_context == null)
                _context = new CarShowroomEntities();
            return _context;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }
    }
}