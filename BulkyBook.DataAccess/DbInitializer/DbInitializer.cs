using BulkyBook.Models;
using BulkyBook.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BulkyBook.DataAccess.DbInitializer
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _db;

        public DbInitializer(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext db)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _db = db;
        }


        public void Initialize()
        {
            //migrations if they are not applied
            try
            {
                if (_db.Database.GetPendingMigrations().Count() > 0)
                {
                    _db.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                // Handle logging if necessary
            }

            //create roles if they are not created
            if (!_roleManager.RoleExistsAsync(SD.Role_Admin).GetAwaiter().GetResult())
            {
                // 1. إنشاء الأدوار (Roles)
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Admin)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_Employee)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_User_Indi)).GetAwaiter().GetResult();
                _roleManager.CreateAsync(new IdentityRole(SD.Role_User_Comp)).GetAwaiter().GetResult();

                // 2. إنشاء المستخدمين الإداريين الثلاثة الجدد وتعيين الدور لهم

                // تعريف قائمة المستخدمين الجديدة
                var newAdmins = new List<(string Name, string Email, string Username)>
                {
                    ("Mohamed Admin", "mohamed@gamil.com", "mohamed@gamil.com"),
                    ("Emad Admin", "emad@gmail.com", "emad@gmail.com"),
                    ("Heba Admin", "heba@gmail.com", "heba@gmail.com")
                };

                string defaultPassword = "Admin123*"; 

                foreach (var admin in newAdmins)
                {
                    var user = new ApplicationUser
                    {
                        UserName = admin.Username,
                        Email = admin.Email,
                        Name = admin.Name,
                        PhoneNumber = "1234567890",
                        StreetAddress = "123 Admin St",
                        State = "EG",
                        PostalCode = "77777",
                        City = "Assuit"
                    };

                    // إنشاء المستخدم وكلمة المرور
                    _userManager.CreateAsync(user, defaultPassword).GetAwaiter().GetResult();

                    // البحث عن المستخدم (للتأكد من أننا نستخدم النسخة المضافة)
                    ApplicationUser createdUser = _db.ApplicationUsers.FirstOrDefault(u => u.Email == user.Email);

                    // إضافة المستخدم إلى دور المسؤول (Admin)
                    _userManager.AddToRoleAsync(createdUser, SD.Role_Admin).GetAwaiter().GetResult();
                }


            }
            return;
        }
    }
}