using HMS.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HMS.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            // Applies pending EF Core migrations automatically without wiping saved user data
            await context.Database.MigrateAsync();

            // 1. Seed Identity Roles
            string[] roles = new[] { "Admin", "Doctor", "Nurse", "Receptionist", "Billing" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Default Admin User
            var adminEmail = "admin@hospital.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    Department = "IT / Administration",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // 3. Seed Doctors Directory
            if (!context.Doctors.Any())
            {
                context.Doctors.AddRange(
                    new Doctor { Name = "Dr. Sarah Connor", Specialization = "Cardiology", ExperienceYears = 12, ContactNumber = "+91-98765-01920" },
                    new Doctor { Name = "Dr. Gregory House", Specialization = "Diagnostics", ExperienceYears = 20, ContactNumber = "+91-98765-01430" },
                    new Doctor { Name = "Dr. Meredith Grey", Specialization = "General Surgery", ExperienceYears = 8, ContactNumber = "+91-98765-01880" },
                    new Doctor { Name = "Dr. Stephen Strange", Specialization = "Neurosurgery", ExperienceYears = 15, ContactNumber = "+91-98765-01990" },
                    new Doctor { Name = "Dr. John Watson", Specialization = "Orthopedics", ExperienceYears = 10, ContactNumber = "+91-98765-02000" },
                    new Doctor { Name = "Dr. Shaun Murphy", Specialization = "Pediatric Surgery", ExperienceYears = 6, ContactNumber = "+91-98765-02110" },
                    new Doctor { Name = "Dr. Miranda Bailey", Specialization = "General Surgery", ExperienceYears = 18, ContactNumber = "+91-98765-02220" },
                    new Doctor { Name = "Dr. Leonard McCoy", Specialization = "Emergency Medicine", ExperienceYears = 14, ContactNumber = "+91-98765-02330" },
                    new Doctor { Name = "Dr. Michaela Stone", Specialization = "Neurology", ExperienceYears = 9, ContactNumber = "+91-98765-02440" },
                    new Doctor { Name = "Dr. Robert Chase", Specialization = "Intensive Care", ExperienceYears = 11, ContactNumber = "+91-98765-02550" }
                );
                await context.SaveChangesAsync();
            }

            // 4. Seed Patients Registry
            if (!context.Patients.Any())
            {
                context.Patients.AddRange(
                    new Patient { Name = "John Doe", Age = 34, Gender = "Male", ContactNumber = "+91-91234-56789", Country = "India", State = "Madhya Pradesh", City = "Bhopal" },
                    new Patient { Name = "Jane Smith", Age = 28, Gender = "Female", ContactNumber = "+91-91234-56790", Country = "India", State = "Maharashtra", City = "Mumbai" },
                    new Patient { Name = "Alice Johnson", Age = 45, Gender = "Female", ContactNumber = "+91-91234-56791", Country = "India", State = "Delhi", City = "New Delhi" },
                    new Patient { Name = "Robert Bruce", Age = 52, Gender = "Male", ContactNumber = "+91-91234-56792", Country = "India", State = "Karnataka", City = "Bengaluru" },
                    new Patient { Name = "Emily Davis", Age = 23, Gender = "Female", ContactNumber = "+91-91234-56793", Country = "India", State = "Gujarat", City = "Ahmedabad" }
                );
                await context.SaveChangesAsync();
            }

            // 5. Seed Appointments
            if (!context.Appointments.Any())
            {
                context.Appointments.AddRange(
                    new Appointment { PatientName = "John Doe", PatientContact = "+91-91234-56789", PatientAge = 34, Country = "India", State = "Madhya Pradesh", City = "Bhopal", DoctorId = 1, Reason = "Chest Pain Consultation", PreferredDate = DateTime.Now.AddDays(1), ConfirmedDateTime = DateTime.Now.AddDays(1).AddHours(10), Status = "Approved" },
                    new Appointment { PatientName = "Jane Smith", PatientContact = "+91-91234-56790", PatientAge = 28, Country = "India", State = "Maharashtra", City = "Mumbai", DoctorId = 2, Reason = "Unexplained Fatigue", PreferredDate = DateTime.Now.AddDays(2), Status = "Pending" }
                );
                await context.SaveChangesAsync();
            }

            // 6. Seed Billing Invoices (In Rupees ₹)
            if (!context.Billings.Any())
            {
                context.Billings.AddRange(
                    new Billing { PatientId = 1, Amount = 2500.00m, PaymentStatus = "Paid", DateIssued = DateTime.Now.AddDays(-2) },
                    new Billing { PatientId = 2, Amount = 4500.50m, PaymentStatus = "Pending", DateIssued = DateTime.Now }
                );
                await context.SaveChangesAsync();
            }

            // 7. Seed Electronic Health Records (EHR)
            if (!context.MedicalRecords.Any())
            {
                context.MedicalRecords.AddRange(
                    new MedicalRecord { PatientId = 1, DoctorId = 1, Diagnosis = "Hypertension Stage 1", Prescription = "Amlodipine 5mg daily", Notes = "Monitor BP weekly.", DateCreated = DateTime.Now.AddDays(-10) },
                    new MedicalRecord { PatientId = 2, DoctorId = 2, Diagnosis = "Chronic Fatigue Syndrome", Prescription = "Vitamin D3 60k IU, Rest", Notes = "Bloodwork requested.", DateCreated = DateTime.Now.AddDays(-3) }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}