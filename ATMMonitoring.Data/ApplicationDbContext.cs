using ATMMonitoring.Models.Entities.UserManager;
using Microsoft.EntityFrameworkCore;
using ATMMonitoring.Models.Entities.Menu;
using ATMMonitoring.Utility;
using System.Text;

namespace ATMMonitoring.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        #region UserManager

        public DbSet<Users> TblUsers { get; set; }
        public DbSet<Bank> TblBank { get; set; }
        public DbSet<Department> TblDepartment { get; set; }
        public DbSet<Role> TblRoles { get; set; }

        public DbSet<UserStatus> tblUserStatus { get; set; }
        public DbSet<UserTypes> tblUserTypes { get; set; }
        public DbSet<Menu> TblMenu { get; set; }
        public DbSet<UserProfiling> TblUserProfiling { get; set; }


        #endregion UserManager




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            #region TBLMsg
            //modelBuilder.Entity<TBLMessage>(entity =>
            //{
            //    entity.Property(e => e.ATMCode).
            //    UseCollation("Latin1_General_BIN");
            //});

            //modelBuilder.Entity<TBLMessage>(entity =>
            //{
            //    entity.Property(e => e.MsgCode).
            //    UseCollation("Latin1_General_BIN");
            //});

            //modelBuilder.Entity<TBLMessage>(entity =>
            //{
            //    entity.Property(e => e.MsgDesc).
            //    UseCollation("Latin1_General_BIN");
            //});

            #endregion

            #region ATMSeverity
            //modelBuilder.Entity<ATMSeverity>(entity =>
            //{
            //    entity.Property(e => e.SeverityDesc).
            //    UseCollation("Latin1_General_BIN");
            //});

            //modelBuilder.Entity<ATMCategory>(entity =>
            //{
            //    entity.Property(e => e.CategoryCode).
            //    UseCollation("Latin1_General_BIN");

            //    entity.Property(e => e.CategoryDesc).
            //    UseCollation("Latin1_General_BIN");
            //});

            #endregion


            //modelBuilder.Entity<ATMTicketEngine>()
            //         .HasOne(te => te.DeviceType)
            //        .WithMany()
            //     .HasForeignKey(te => te.iDeviceType)
            //     .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<Menu>().HasKey(x => x.iMenu);
            modelBuilder.Entity<UserProfiling>().HasKey(x => x.iUserProfile);

            modelBuilder.Entity<UserProfiling>().
                HasOne(x => x.Menu)
                .WithMany()
                .HasForeignKey(x => x.iMenu)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Users>()
                        .HasOne(u => u.Manager)
                        .WithMany()
                        .HasForeignKey(u => u.ManagerId)
                        .OnDelete(DeleteBehavior.Restrict);


            #region USER

            //Role
            modelBuilder.Entity<Role>().HasData(
                new Role { iRole = 1, RoleName = "Admin", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                 new Role { iRole = 2, RoleName = "Manager", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                  new Role { iRole = 3, RoleName = "Support", UpdatedDate = DateTime.Now, UpdatedBy = 1 }
            );

            //Department

            modelBuilder.Entity<Department>().HasData(
                 new Department { iDept = 1, DepartmentName = "HelpDesk", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                 new Department { iDept = 2, DepartmentName = "Business Finance", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                 new Department { iDept = 3, DepartmentName = "Technology", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                 new Department { iDept = 4, DepartmentName = "Operations", UpdatedDate = DateTime.Now, UpdatedBy = 1 }
                );

            //Bank
            modelBuilder.Entity<Bank>().HasData(
                new Bank { iBank = 1, BankName = "Indus", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                new Bank { iBank = 2, BankName = "ICICI", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
                new Bank { iBank = 3, BankName = "WLA", UpdatedDate = DateTime.Now, UpdatedBy = 1 }

                );

            //UserType
            modelBuilder.Entity<UserTypes>().HasData(
             new UserTypes { iType = 1, UserType = "HPY", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
             new UserTypes { iType = 2, UserType = "Bank", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
             new UserTypes { iType = 3, UserType = "Vendors", UpdatedDate = DateTime.Now, UpdatedBy = 1 }

             );

            //UserStatus
            modelBuilder.Entity<UserStatus>().HasData(
           new UserStatus { UserStatusId = 1, Status = "Active", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
           new UserStatus { UserStatusId = 2, Status = "InActive", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
           new UserStatus { UserStatusId = 3, Status = "Locked", UpdatedDate = DateTime.Now, UpdatedBy = 1 },
           new UserStatus { UserStatusId = 4, Status = "Blocked", UpdatedDate = DateTime.Now, UpdatedBy = 1 }

           );

            //Users
            modelBuilder.Entity<Users>().HasData(
                new Users
                {
                    iUserID = 1,
                    UserID = "Admin",
                    BankId = 1,
                    UserTypeId = 1,
                    RoleId = 1,
                    Password = CommanUtility.PasswordHash_Md5("Admin123"),
                    UserStatusId = 1,
                    CreatedBy = 1,
                    CreatedDate = DateTime.Now,
                    DepartmentId = 3,
                    EmailID = "admin@gmail.com",
                    isAD = false,
                    ManagerId = 1,
                    MobileNo = "9876543210",
                    UpdatedBy = 1,
                    FailureTries = 0,
                    LastLoggedIn = DateTime.Now,
                    UpdatedDate = DateTime.Now,
                },

                       new Users
                       {
                           iUserID = 2,
                           UserID = "Manager",
                           BankId = 1,
                           UserTypeId = 1,
                           RoleId = 2,
                           Password = CommanUtility.PasswordHash_Md5("Manager123"),
                           UserStatusId = 2,
                           CreatedBy = 1,
                           CreatedDate = DateTime.Now,
                           DepartmentId = 3,
                           EmailID = "manager@gmail.com",
                           isAD = false,
                           ManagerId = 1,
                           MobileNo = "9876543210",
                           UpdatedBy = 1,
                           FailureTries = 0,
                           LastLoggedIn = DateTime.Now,
                           UpdatedDate = DateTime.Now,
                       },

                         new Users
                         {
                             iUserID = 3,
                             UserID = "User",
                             BankId = 1,
                             UserTypeId = 3,
                             RoleId = 3,
                             Password = CommanUtility.PasswordHash_Md5("User123"),
                             UserStatusId = 1,
                             CreatedBy = 1,
                             CreatedDate = DateTime.Now,
                             DepartmentId = 3,
                             EmailID = "user@gmail.com",
                             isAD = false,
                             ManagerId = 1,
                             MobileNo = "9876543210",
                             UpdatedBy = 1,
                             FailureTries = 0,
                             LastLoggedIn = DateTime.Now,
                             UpdatedDate = DateTime.Now,
                         }
                         ,
                          new Users
                          {
                              iUserID = 4,
                              UserID = "User1",
                              BankId = 1,
                              UserTypeId = 3,
                              RoleId = 3,
                              Password = CommanUtility.PasswordHash_Md5("User123"),
                              UserStatusId = 1,
                              CreatedBy = 1,
                              CreatedDate = DateTime.Now,
                              DepartmentId = 3,
                              EmailID = "user1@gmail.com",
                              isAD = false,
                              ManagerId = 1,
                              MobileNo = "9876543210",
                              UpdatedBy = 1,
                              FailureTries = 0,
                              LastLoggedIn = DateTime.Now,
                              UpdatedDate = DateTime.Now,
                          }
                );


            #endregion User


        }

    }
}
