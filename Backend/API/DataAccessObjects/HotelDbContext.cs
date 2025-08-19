using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using BusinessObjects;
using BusinessObjects.Entities;
using BusinessObjects.Enums;
using BusinessObjects.Helpers;

namespace DataAccessObjects {
    public class HotelDbContext : DbContext {
        // Constructor
        public HotelDbContext() { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Using IConfiguration to get information from json file.
            optionsBuilder.UseSqlServer(GetConnectionString());
            // optionsBuilder.UseSqlServer("Server=LAPTOP-55F91ADR;Database=HotelManagement;Uid=sa;Pwd=phanvinhtien;TrustServerCertificate=true");
        }

        private string GetConnectionString()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", true, true).Build();
            return configuration.GetConnectionString("DefaultConnectionString");
        }

        // DbSet definitions for all entities
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Authentication> Authentications { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<PaymentCard> PaymentCards { get; set; }
        public virtual DbSet<Manager> Managers { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Shift> Shifts { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<PriceHistory> PriceHistories { get; set; }
        public virtual DbSet<BusinessObjects.Entities.RoomType> RoomTypes { get; set; }
        public virtual DbSet<Services> Services { get; set; }
        public virtual DbSet<Amenities> Amenities { get; set; }
        public virtual DbSet<Figures> Figures { get; set; }
        public virtual DbSet<BookingDetail> BookingDetails { get; set; }
        public virtual DbSet<Guest> Guests { get; set; }
        public virtual DbSet<Guest_BDetail> Guest_BDetails { get; set; }
        public virtual DbSet<ExtraService> ExtraServices { get; set; }
        public virtual DbSet<EService_BDetail> EService_BDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            // Configure composite keys
            modelBuilder.Entity<Shift>()
                .HasKey(s => new { s.ShiftDate, s.ShiftOrder, s.EmployeeID });

            // modelBuilder.Entity<Guest>()
            //     .HasKey(g => new { g.GuestID, g.GName });

            modelBuilder.Entity<Guest_BDetail>()
                .HasKey(gbd => new { gbd.DetailID, gbd.GuestID });

            modelBuilder.Entity<EService_BDetail>()
                .HasKey(esbd => new { esbd.DetailID, esbd.EServiceID });

            modelBuilder.Entity<Amenities>()
                .HasKey(a => new { a.RTypeID, a.AmenityName });

            modelBuilder.Entity<Services>()
                .HasKey(sv => new { sv.RTypeID, sv.ServiceName });

            modelBuilder.Entity<Figures>()
                .HasKey(f => new { f.RTypeID, f.FigureURL });

            // Seed data for Role
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "admin", Note = "Quản trị hệ thống" },
                new Role { Id = 2, Name = "employee", Note = "Nhân viên" },
                new Role { Id = 3, Name = "manager", Note = "Quản lý" },
                new Role { Id = 4, Name = "customer", Note = "Khách hàng" }
            );

            // Seed data for Authentication
            modelBuilder.Entity<Authentication>().HasData(
                new Authentication {
                    Username = "admin",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z", // Static hash for "1234"
                    RoleName = "admin",
                    Status = true
                },
                new Authentication {
                    Username = "emp000001",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "employee",
                    Status = true
                },
                new Authentication {
                    Username = "emp000002",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "employee",
                    Status = true
                },
                new Authentication {
                    Username = "emp000003",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "employee",
                    Status = true
                },
                new Authentication {
                    Username = "emp000004",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "employee",
                    Status = true
                },
                new Authentication {
                    Username = "emp000005",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "employee",
                    Status = true
                },
                new Authentication {
                    Username = "man000001",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "manager",
                    Status = true
                },
                new Authentication {
                    Username = "man000002",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "manager",
                    Status = true
                },
                new Authentication {
                    Username = "man000003",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "manager",
                    Status = true
                },
                new Authentication {
                    Username = "cus000001",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "customer",
                    Status = true
                },
                new Authentication {
                    Username = "cus000002",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "customer",
                    Status = true
                },
                new Authentication {
                    Username = "cus000003",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "customer",
                    Status = true
                },
                new Authentication {
                    Username = "cus000004",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "customer",
                    Status = true
                },
                new Authentication {
                    Username = "cus000005",
                    PasswordHash = "$2a$11$7lYfWvM2eXjXz9z5g5z5gO5z5g5z5g5z5g5z5g5z5g5z5g5z5g5z",
                    RoleName = "customer",
                    Status = true
                }
            );

            // Seed data for Customer
            modelBuilder.Entity<Customer>().HasData(
                new Customer {
                    CustomerID = "cus000001",
                    CName = "John Smith",
                    Gender = Gender.Male.ToString(),
                    Email = "john.smith@email.com",
                    DOB = new DateTime(1990, 5, 15),
                    Phone = "123-456-7890",
                    Address = "123 Main St",
                    IDCard = "123456789012",
                    Point = 100,
                    PAN = null
                },
                new Customer {
                    CustomerID = "cus000002",
                    CName = "Jane Doe",
                    Gender = Gender.Female.ToString(),
                    Email = "jane.doe@email.com",
                    DOB = new DateTime(1985, 12, 20),
                    Phone = "987-654-3210",
                    Address = "456 Oak Ave",
                    IDCard = "987654321098",
                    Point = 50,
                    PAN = null
                },
                new Customer {
                    CustomerID = "cus000003",
                    CName = "David Lee",
                    Gender = Gender.Male.ToString(),
                    Email = "david.lee@email.com",
                    DOB = new DateTime(1992, 3, 10),
                    Phone = "555-123-4567",
                    Address = "789 Pine Ln",
                    IDCard = "555123456789",
                    Point = 75,
                    PAN = null
                },
                new Customer {
                    CustomerID = "cus000004",
                    CName = "Sarah Jones",
                    Gender = Gender.Female.ToString(),
                    Email = "sarah.jones@email.com",
                    DOB = new DateTime(1988, 9, 25),
                    Phone = "111-222-3333",
                    Address = "101 Elm St",
                    IDCard = "111222333344",
                    Point = 25,
                    PAN = null
                },
                new Customer {
                    CustomerID = "cus000005",
                    CName = "Michael Brown",
                    Gender = Gender.Male.ToString(),
                    Email = "michael.brown@email.com",
                    DOB = new DateTime(1995, 6, 30),
                    Phone = "444-555-6666",
                    Address = "222 Maple Dr",
                    IDCard = "444555666677",
                    Point = 125,
                    PAN = null
                }
            );

            // Seed data for PaymentCard
            modelBuilder.Entity<PaymentCard>().HasData(
                new PaymentCard {
                    PAN = "CARD111122223333444",
                    CardHolder = "John Smith",
                    Bank = "Bank of America",
                    ExpireDate = new DateTime(2025, 12, 31),
                    CustomerID = "cus000001"
                },
                new PaymentCard {
                    PAN = "CARD555566667777888",
                    CardHolder = "Jane Doe",
                    Bank = "Chase",
                    ExpireDate = new DateTime(2026, 6, 30),
                    CustomerID = "cus000002"
                },
                new PaymentCard {
                    PAN = "CARD999900001111222",
                    CardHolder = "David Lee",
                    Bank = "Wells Fargo",
                    ExpireDate = new DateTime(2027, 3, 31),
                    CustomerID = "cus000003"
                },
                new PaymentCard {
                    PAN = "CARD333344445555666",
                    CardHolder = "Sarah Jones",
                    Bank = "Citibank",
                    ExpireDate = new DateTime(2025, 9, 30),
                    CustomerID = "cus000004"
                },
                new PaymentCard {
                    PAN = "CARD777788889999000",
                    CardHolder = "Michael Brown",
                    Bank = "Capital One",
                    ExpireDate = new DateTime(2026, 12, 31),
                    CustomerID = "cus000005"
                }
            );

            // Seed data for Manager
            modelBuilder.Entity<Manager>().HasData(
                new Manager {
                    ManagerID = "man000001",
                    MName = "Robert Wilson",
                    DOB = new DateTime(1975, 4, 1),
                    HireDate = new DateTime(2010, 7, 15),
                    Salary = 80000,
                    Email = "robert.wilson@email.com",
                    Phone = "333-444-5555"
                },
                new Manager {
                    ManagerID = "man000002",
                    MName = "Linda Garcia",
                    DOB = new DateTime(1980, 11, 10),
                    HireDate = new DateTime(2015, 2, 20),
                    Salary = 75000,
                    Email = "linda.garcia@email.com",
                    Phone = "666-777-8888"
                },
                new Manager {
                    ManagerID = "man000003",
                    MName = "Christopher Rodriguez",
                    DOB = new DateTime(1978, 6, 22),
                    HireDate = new DateTime(2012, 9, 5),
                    Salary = 78000,
                    Email = "christopher.rodriguez@email.com",
                    Phone = "999-000-1111"
                }
            );

            // Seed data for Employee
            modelBuilder.Entity<Employee>().HasData(
                new Employee {
                    EmployeeID = "emp000001",
                    EName = "Emily Thomas",
                    DOB = new DateTime(1995, 8, 5),
                    HireDate = new DateTime(2018, 4, 20),
                    Salary = 50000,
                    Email = "emily.thomas@email.com",
                    Phone = "777-888-9999",
                    ManagerID = "man000001"
                },
                new Employee {
                    EmployeeID = "emp000002",
                    EName = "Kevin Jackson",
                    DOB = new DateTime(1993, 2, 12),
                    HireDate = new DateTime(2019, 11, 15),
                    Salary = 48000,
                    Email = "kevin.jackson@email.com",
                    Phone = "111-222-0000",
                    ManagerID = "man000002"
                },
                new Employee {
                    EmployeeID = "emp000003",
                    EName = "Ashley White",
                    DOB = new DateTime(1997, 10, 28),
                    HireDate = new DateTime(2020, 7, 1),
                    Salary = 52000,
                    Email = "ashley.white@email.com",
                    Phone = "444-555-7777",
                    ManagerID = "man000002"
                },
                new Employee {
                    EmployeeID = "emp000004",
                    EName = "Joshua Harris",
                    DOB = new DateTime(1991, 5, 18),
                    HireDate = new DateTime(2016, 3, 10),
                    Salary = 45000,
                    Email = "joshua.harris@email.com",
                    Phone = "888-999-0000",
                    ManagerID = "man000003"
                },
                new Employee {
                    EmployeeID = "emp000005",
                    EName = "Jessica Martin",
                    DOB = new DateTime(1999, 1, 25),
                    HireDate = new DateTime(2021, 9, 22),
                    Salary = 55000,
                    Email = "jessica.martin@email.com",
                    Phone = "222-333-5555",
                    ManagerID = "man000003"
                }
            );

            // Seed data for Shift
            modelBuilder.Entity<Shift>().HasData(
                new Shift {
                    ShiftDate = new DateTime(2024, 1, 15),
                    ShiftOrder = 1,
                    EmployeeID = "emp000001"
                },
                new Shift {
                    ShiftDate = new DateTime(2024, 1, 15),
                    ShiftOrder = 2,
                    EmployeeID = "emp000002"
                },
                new Shift {
                    ShiftDate = new DateTime(2024, 1, 16),
                    ShiftOrder = 1,
                    EmployeeID = "emp000003"
                },
                new Shift {
                    ShiftDate = new DateTime(2024, 1, 16),
                    ShiftOrder = 2,
                    EmployeeID = "emp000004"
                },
                new Shift {
                    ShiftDate = new DateTime(2024, 1, 17),
                    ShiftOrder = 1,
                    EmployeeID = "emp000005"
                }
            );

            // Seed data for Booking
            modelBuilder.Entity<Booking>().HasData(
                new Booking {
                    BookingID = "BOOK000001",
                    BookingTime = new DateTime(2024, 1, 15, 9, 0, 0),
                    TotalAmount = 250.00,
                    BookingStatus = BookingStatus.Completed.ToString(),
                    PaymentStatus = true,
                    PaymentID = null,
                    CustomerID = "cus000001",
                    EmployeeID = "emp000001"
                },
                new Booking {
                    BookingID = "BOOK000002",
                    BookingTime = new DateTime(2024, 1, 16, 12, 0, 0),
                    TotalAmount = 120.50,
                    BookingStatus = BookingStatus.Completed.ToString(),
                    PaymentStatus = true,
                    PaymentID = null,
                    CustomerID = "cus000002",
                    EmployeeID = "emp000002"
                },
                new Booking {
                    BookingID = "BOOK000003",
                    BookingTime = new DateTime(2024, 1, 17, 8, 30, 0),
                    TotalAmount = 300.75,
                    BookingStatus = BookingStatus.Booked.ToString(),
                    PaymentStatus = true,
                    PaymentID = null,
                    CustomerID = "cus000003",
                    EmployeeID = "emp000003"
                },
                new Booking {
                    BookingID = "BOOK000004",
                    BookingTime = new DateTime(2024, 1, 18, 10, 30, 0),
                    TotalAmount = 180.20,
                    BookingStatus = BookingStatus.Completed.ToString(),
                    PaymentStatus = false,
                    PaymentID = null,
                    CustomerID = "cus000004",
                    EmployeeID = "emp000004"
                },  
                new Booking {
                    BookingID = "BOOK000005",
                    BookingTime = new DateTime(2024, 1, 19, 15, 0, 0),
                    TotalAmount = 95.00,
                    BookingStatus = BookingStatus.Canceled.ToString(),
                    PaymentStatus = false,
                    PaymentID = null,
                    CustomerID = "cus000005",
                    EmployeeID = "emp000005"
                }
            );

            // Seed data for Payment
            modelBuilder.Entity<Payment>().HasData(
                new Payment {
                    PaymentID = "PAY000001",
                    PaymentTime = new DateTime(2024, 1, 16, 10, 0, 0),
                    Method = PaymentMethod.Card.ToString(),
                    Details = "Online payment",
                    TotalAmount = 250.00,
                    PAN = "CARD111122223333444",
                    BookingID = "BOOK000001"
                },
                new Payment {
                    PaymentID = "PAY000002",
                    PaymentTime = new DateTime(2024, 1, 17, 14, 30, 0),
                    Method = PaymentMethod.Cash.ToString(),
                    Details = "Paid at reception",
                    TotalAmount = 120.50,
                    PAN = null,
                    BookingID = "BOOK000002"
                },
                new Payment {
                    PaymentID = "PAY000003",
                    PaymentTime = new DateTime(2024, 1, 18, 9, 15, 0),
                    Method = PaymentMethod.Transfer.ToString(),
                    Details = "Bank transfer",
                    TotalAmount = 300.75,
                    PAN = "CARD999900001111222",
                    BookingID = "BOOK000003"
                }
            );

            // Seed data for RoomType
            modelBuilder.Entity<BusinessObjects.Entities.RoomType>().HasData(
                new BusinessObjects.Entities.RoomType {
                    RTypeID = "SGL",
                    TypeName = BusinessObjects.Enums.RoomType.Single_Room.ToString(),
                    Price = 100.00,
                    MaxGuests = 1,
                    Area = 20.0
                },
                new BusinessObjects.Entities.RoomType {
                    RTypeID = "DBL",
                    TypeName = BusinessObjects.Enums.RoomType.Double_Room.ToString(),
                    Price = 150.00,
                    MaxGuests = 2,
                    Area = 30.0
                },
                new BusinessObjects.Entities.RoomType {
                    RTypeID = "TWN",
                    TypeName = BusinessObjects.Enums.RoomType.Twin_Room.ToString(),
                    Price = 120.00,
                    MaxGuests = 2,
                    Area = 25.0
                },
                new BusinessObjects.Entities.RoomType {
                    RTypeID = "KIN",
                    TypeName = BusinessObjects.Enums.RoomType.King_Room.ToString(),
                    Price = 200.00,
                    MaxGuests = 2,
                    Area = 40.0
                },
                new BusinessObjects.Entities.RoomType {
                    RTypeID = "FAM",
                    TypeName = BusinessObjects.Enums.RoomType.Family_Room.ToString(),
                    Price = 250.00,
                    MaxGuests = 4,
                    Area = 50.0
                }
            );

            // Seed data for Room
            modelBuilder.Entity<Room>().HasData(
                new Room {
                    RoomID = "101A",
                    RoomStatus = BusinessObjects.Enums.RoomStatus.Available.ToString(),
                    RTypeID = "SGL"
                },
                new Room {
                    RoomID = "102B",
                    RoomStatus = BusinessObjects.Enums.RoomStatus.Booked.ToString(),
                    RTypeID = "DBL"
                },
                new Room {
                    RoomID = "201A",
                    RoomStatus = BusinessObjects.Enums.RoomStatus.Maintaining.ToString(),
                    RTypeID = "TWN"
                },
                new Room {
                    RoomID = "202B",
                    RoomStatus = BusinessObjects.Enums.RoomStatus.Available.ToString(),
                    RTypeID = "KIN"
                },
                new Room {
                    RoomID = "301A",
                    RoomStatus = BusinessObjects.Enums.RoomStatus.Booked.ToString(),
                    RTypeID = "FAM"
                }
            );

            // Seed data for PriceHistory
            modelBuilder.Entity<PriceHistory>().HasData(
                new PriceHistory {
                    ID = 1,
                    RoomID = "101A",
                    Date = new DateTime(2024, 1, 15),
                    Price = 100.00
                },
                new PriceHistory {
                    ID = 2,
                    RoomID = "101A",
                    Date = new DateTime(2024, 4, 15),
                    Price = 120.00
                },
                new PriceHistory {
                    ID = 3,
                    RoomID = "101A",
                    Date = new DateTime(2024, 7, 15),
                    Price = 140.00
                },
                new PriceHistory {
                    ID = 4,
                    RoomID = "102B",
                    Date = new DateTime(2024, 1, 15),
                    Price = 150.00
                },
                new PriceHistory {
                    ID = 5,
                    RoomID = "102B",
                    Date = new DateTime(2024, 4, 15),
                    Price = 155.00
                },
                new PriceHistory {
                    ID = 6,
                    RoomID = "102B",
                    Date = new DateTime(2024, 7, 15),
                    Price = 160.00
                },
                new PriceHistory {
                    ID = 7,
                    RoomID = "201A",
                    Date = new DateTime(2024, 1, 15),
                    Price = 120.00
                },
                new PriceHistory {
                    ID = 8,
                    RoomID = "201A",
                    Date = new DateTime(2024, 6, 15),
                    Price = 130.00
                },
                new PriceHistory {
                    ID = 9,
                    RoomID = "202B",
                    Date = new DateTime(2024, 1, 15),
                    Price = 200.00
                },
                new PriceHistory {
                    ID = 10,
                    RoomID = "301A",
                    Date = new DateTime(2024, 1, 15),
                    Price = 250.00
                }
            );

            // Seed data for Services
            modelBuilder.Entity<Services>().HasData(
                new Services {
                    RTypeID = "SGL",
                    ServiceName = "Wi-Fi"
                },
                new Services {
                    RTypeID = "DBL",
                    ServiceName = "Wi-Fi"
                },
                new Services {
                    RTypeID = "DBL",
                    ServiceName = "Breakfast"
                },
                new Services {
                    RTypeID = "TWN",
                    ServiceName = "Wi-Fi"
                },
                new Services {
                    RTypeID = "KIN",
                    ServiceName = "Wi-Fi"
                },
                new Services {
                    RTypeID = "FAM",
                    ServiceName = "Breakfast"
                }
            );

            // Seed data for Amenities
            modelBuilder.Entity<Amenities>().HasData(
                new Amenities {
                    RTypeID = "SGL",
                    AmenityName = "TV"
                },
                new Amenities {
                    RTypeID = "DBL",
                    AmenityName = "TV"
                },
                new Amenities {
                    RTypeID = "DBL",
                    AmenityName = "Mini Fridge"
                },
                new Amenities {
                    RTypeID = "TWN",
                    AmenityName = "TV"
                },
                new Amenities {
                    RTypeID = "KIN",
                    AmenityName = "Jacuzzi"
                },
                new Amenities {
                    RTypeID = "FAM",
                    AmenityName = "Jacuzzi"
                }
            );

            // Seed data for Figures
            modelBuilder.Entity<Figures>().HasData(
                new Figures {
                    RTypeID = "SGL",
                    FigureURL = "single_room_1.jpg"
                },
                new Figures {
                    RTypeID = "SGL",
                    FigureURL = "single_room_2.jpg"
                },
                new Figures {
                    RTypeID = "SGL",
                    FigureURL = "single_room_3.jpg"
                },
                new Figures {
                    RTypeID = "DBL",
                    FigureURL = "double_room_1.jpg"
                },
                new Figures {
                    RTypeID = "DBL",
                    FigureURL = "double_room_2.jpg"
                },
                new Figures {
                    RTypeID = "DBL",
                    FigureURL = "double_room_3.jpg"
                },
                new Figures {
                    RTypeID = "TWN",
                    FigureURL = "twin_room_1.jpg"
                },
                new Figures {
                    RTypeID = "TWN",
                    FigureURL = "twin_room_2.jpg"
                },
                new Figures {
                    RTypeID = "TWN",
                    FigureURL = "twin_room_3.jpg"
                },
                new Figures {
                    RTypeID = "KIN",
                    FigureURL = "king_room_1.jpg"
                },
                new Figures {
                    RTypeID = "KIN",
                    FigureURL = "king_room_2.jpg"
                },
                new Figures {
                    RTypeID = "KIN",
                    FigureURL = "king_room_3.jpg"
                },
                new Figures {
                    RTypeID = "FAM",
                    FigureURL = "family_room_1.jpg"
                },
                new Figures {
                    RTypeID = "FAM",
                    FigureURL = "family_room_2.jpg"
                },
                new Figures {
                    RTypeID = "FAM",
                    FigureURL = "family_room_3.jpg"
                }
            );

            // Seed data for BookingDetail
            modelBuilder.Entity<BookingDetail>().HasData(
                new BookingDetail {
                    DetailID = "BD000001",
                    CheckinDate = new DateTime(2024, 1, 16, 14, 0, 0),
                    CheckoutDate = new DateTime(2024, 1, 18, 12, 0, 0),
                    DetailStatus = DetailStatus.Checked_out.ToString(),
                    PricePerDay = 100.00,
                    TotalPrice = 200.00,
                    BookingID = "BOOK000001",
                    RoomID = "101A"
                },
                new BookingDetail {
                    DetailID = "BD000002",
                    CheckinDate = new DateTime(2024, 1, 17, 15, 0, 0),
                    CheckoutDate = new DateTime(2024, 1, 18, 11, 0, 0),
                    DetailStatus = DetailStatus.Checked_out.ToString(),
                    PricePerDay = 150.00,
                    TotalPrice = 150.00,
                    BookingID = "BOOK000002",
                    RoomID = "102B"
                },
                new BookingDetail {
                    DetailID = "BD000003",
                    CheckinDate = new DateTime(2024, 1, 20, 14, 0, 0),
                    CheckoutDate = new DateTime(2024, 1, 22, 12, 0, 0),
                    DetailStatus = DetailStatus.Waiting_for_Check_in.ToString(),
                    PricePerDay = 120.00,
                    TotalPrice = 240.00,
                    BookingID = "BOOK000003",
                    RoomID = "201A"
                },
                new BookingDetail {
                    DetailID = "BD000004",
                    CheckinDate = new DateTime(2024, 1, 19, 14, 0, 0),
                    CheckoutDate = new DateTime(2024, 1, 20, 12, 0, 0),
                    DetailStatus = DetailStatus.Checked_out.ToString(),
                    PricePerDay = 200.00,
                    TotalPrice = 200.00,
                    BookingID = "BOOK000004",
                    RoomID = "202B"
                },
                new BookingDetail {
                    DetailID = "BD000005",
                    CheckinDate = new DateTime(2024, 1, 21, 14, 0, 0),
                    CheckoutDate = new DateTime(2024, 1, 23, 12, 0, 0),
                    DetailStatus = DetailStatus.Waiting_for_Check_in.ToString(),
                    PricePerDay = 250.00,
                    TotalPrice = 500.00,
                    BookingID = "BOOK000005",
                    RoomID = "301A"
                }
            );

            // Seed data for Guest
            modelBuilder.Entity<Guest>().HasData(
                new Guest {
                    GuestID = "GUEST0001",
                    GName = "Guest One",
                    DOB = new DateTime(1990, 1, 1),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0002",
                    GName = "Guest Two",
                    DOB = new DateTime(1992, 2, 2),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0003",
                    GName = "Guest Three",
                    DOB = new DateTime(1994, 3, 3),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0004",
                    GName = "Guest Four",
                    DOB = new DateTime(1996, 4, 4),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0005",
                    GName = "Guest Five",
                    DOB = new DateTime(1998, 5, 5),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0006",
                    GName = "Guest Six",
                    DOB = new DateTime(1998, 5, 5),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0007",
                    GName = "Guest Seven",
                    DOB = new DateTime(1998, 5, 5),
                    Guardian = null
                },
                new Guest {
                    GuestID = "GUEST0008",
                    GName = "Guest Eight",
                    DOB = new DateTime(1998, 5, 5),
                    Guardian = null
                }
                // new Guest {
                //     GuestID = "GUEST0007", 
                //     GName = "Guest Nine",
                //     DOB = new DateTime(2020, 5, 5),
                //     Guardian = "Guest Seven"
                // },
                // new Guest {
                //     GuestID = "GUEST0007", 
                //     GName = "Guest Ten",
                //     DOB = new DateTime(2019, 5, 5),
                //     Guardian = "Guest Seven"
                // }
            );

            // Seed data for Guest_BDetail
            modelBuilder.Entity<Guest_BDetail>().HasData(
                new Guest_BDetail {
                    DetailID = "BD000001",
                    GuestID = "GUEST0001"
                    // GName = "Guest One"
                },
                new Guest_BDetail {
                    DetailID = "BD000002",
                    GuestID = "GUEST0002"
                    // GName = "Guest Two"
                },
                new Guest_BDetail {
                    DetailID = "BD000003",
                    GuestID = "GUEST0003"
                    // GName = "Guest Three"
                },
                new Guest_BDetail {
                    DetailID = "BD000004",
                    GuestID = "GUEST0004"
                    // GName = "Guest Four"
                },
                new Guest_BDetail {
                    DetailID = "BD000005",
                    GuestID = "GUEST0005"
                    // GName = "Guest Five",
                },
                new Guest_BDetail {
                    DetailID = "BD000004",
                    GuestID = "GUEST0006"
                    // GName = "Guest Six"
                },
                new Guest_BDetail {
                    DetailID = "BD000005",
                    GuestID = "GUEST0007"
                    // GName = "Guest Seven"
                },
                new Guest_BDetail {
                    DetailID = "BD000005",
                    GuestID = "GUEST0008"
                    // GName = "Guest Eight"
                }
                // new Guest_BDetail {
                //     DetailID = "BD000005",
                //     GuestID = "GUEST0009"
                //     // GName = "Guest Nine"
                // },
                // new Guest_BDetail {
                //     DetailID = "BD000005",
                //     GuestID = "GUEST0010"
                //     // GName = "Guest Ten"
                // }
            );

            // Seed data for ExtraService
            modelBuilder.Entity<ExtraService>().HasData(
                new ExtraService {
                    EServiceID = "ES001",
                    ESName = "Extra Bed",
                    ESType = ExtraServiceType.Standard.ToString(),
                    Unit = "per night",
                    PricePerUnit = 50.00,
                    Description = "Rollaway bed"
                },
                new ExtraService {
                    EServiceID = "ES002",
                    ESName = "Breakfast",
                    ESType = ExtraServiceType.Standard.ToString(),
                    Unit = "per person",
                    PricePerUnit = 20.00,
                    Description = "Buffet breakfast"
                },
                new ExtraService {
                    EServiceID = "ES003",
                    ESName = "Airport Transfer",
                    ESType = ExtraServiceType.VIP.ToString(),
                    Unit = "one way",
                    PricePerUnit = 100.00,
                    Description = "Private car transfer"
                },
                new ExtraService {
                    EServiceID = "ES004",
                    ESName = "Spa Treatment",
                    ESType = ExtraServiceType.VIP.ToString(),
                    Unit = "per session",
                    PricePerUnit = 150.00,
                    Description = "Full body massage"
                },
                new ExtraService {
                    EServiceID = "ES005",
                    ESName = "Late Check-out",
                    ESType = ExtraServiceType.Standard.ToString(),
                    Unit = "per hour",
                    PricePerUnit = 30.00,
                    Description = "Extending check-out time"
                }
            );

            // Seed data for EService_BDetail
            modelBuilder.Entity<EService_BDetail>().HasData(
                new EService_BDetail {
                    DetailID = "BD000001",
                    EServiceID = "ES001",
                    Quantity = 1
                },
                new EService_BDetail {
                    DetailID = "BD000002",
                    EServiceID = "ES002",
                    Quantity = 2
                },
                new EService_BDetail {
                    DetailID = "BD000003",
                    EServiceID = "ES003",
                    Quantity = 1
                },
                new EService_BDetail {
                    DetailID = "BD000004",
                    EServiceID = "ES004",
                    Quantity = 1
                },
                new EService_BDetail {
                    DetailID = "BD000005",
                    EServiceID = "ES005",
                    Quantity = 2
                }
            );
        }
    }
}