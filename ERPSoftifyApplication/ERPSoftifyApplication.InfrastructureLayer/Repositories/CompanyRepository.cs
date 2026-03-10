using ERPSoftifyApplication.DomainLayer.Entities;
using ERPSoftifyApplication.DomainLayer.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPSoftifyApplication.InfrastructureLayer.Repositories
{
    public class CompanyRepository:ICompanySettingInterface
    {
        private readonly DataContext _context;

        public CompanyRepository(DataContext context)
        {
            _context = context;
        }

        // ----- USER PROFILE -----
        public async Task<User?> GetUserProfileAsync(int userId, CancellationToken cancellationToken)
        {
            return await _context.Users
                .Where(u => u.ID == userId) // make sure this is the correct PK property
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<User> SaveOrUpdateUserProfileAsync(
    User user,
    byte[]? profileImageBytes,
    string? profileImageFileName,
    CancellationToken cancellationToken)
        {
            var existing = await _context.Users
                .FirstOrDefaultAsync(u => u.ID == user.ID, cancellationToken);

            // Ensure upload folder exists
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profile");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string? imageUrl = null;

            // Save image if provided
            if (profileImageBytes != null && profileImageFileName != null)
            {
                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(profileImageFileName);

                var filePath = Path.Combine(folderPath, uniqueFileName);

                await File.WriteAllBytesAsync(filePath, profileImageBytes, cancellationToken);

                imageUrl = $"/uploads/profile/{uniqueFileName}";
            }

            if (existing == null)
            {
                // Create new user
                if (imageUrl != null)
                {
                    user.ProfilePictureUrl = imageUrl;
                }

               // user.CreatedAt = DateTime.UtcNow;

                _context.Users.Add(user);

                await _context.SaveChangesAsync(cancellationToken);

                return user;
            }
            else
            {
                // Update existing user
                existing.Name = user.Name;
                existing.Email = user.Email;
                existing.PhoneNumber = user.PhoneNumber;
                existing.Department = user.Department;
                existing.EmployeeId = user.EmployeeId;
                existing.CompanyId = user.CompanyId;
                existing.UpdatedAt = DateTime.UtcNow;

                if (imageUrl != null)
                {
                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(existing.ProfilePictureUrl))
                    {
                        var oldImagePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            existing.ProfilePictureUrl.TrimStart('/'));

                        if (File.Exists(oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }

                    existing.ProfilePictureUrl = imageUrl;
                }

                await _context.SaveChangesAsync(cancellationToken);

                return existing;
            }
        }
        // ----- COMPANY SETTING -----
        public async Task<CompanySetting> GetCompanySettingAsync(int companyId, CancellationToken cancellationToken)
        {
            return await _context.CompanySettings
                                 .FirstOrDefaultAsync(c => c.Id == companyId, cancellationToken)
                                 ?? throw new Exception("Company not found");
        }

        public async Task<CompanySetting> SaveOrUpdateCompanySettingAsync(CompanySetting company, CancellationToken cancellationToken)
        {
            var existing = await _context.CompanySettings.FirstOrDefaultAsync(c => c.Id == company.Id, cancellationToken);
            if (existing == null)
            {
                _context.CompanySettings.Add(company);
            }
            else
            {
                existing.CompanyName = company.CompanyName;
                existing.Address = company.Address;
                existing.Phone = company.Phone;
                existing.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return company;
        }
    }
}
