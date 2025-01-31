using BCrypt.Net;
using Microsoft.AspNetCore.Identity;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Helpers
{
    public static class PasswordHelper
    {
        // Hash the password using BCrypt for Ojt users
        public static string HashPasswordForOjt(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verify the entered password for Ojt users against the stored hashed password
        public static bool VerifyPasswordForOjt(string enteredPassword, string storedHashedPassword)
        {
            // Verify the entered password using BCrypt.Net for Ojt
            return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHashedPassword);
        }

        // Hash the password using PasswordHasher for Admin users
        public static string HashPasswordForAdmin(string password)
        {
            var passwordHasher = new PasswordHasher<Admin>();
            return passwordHasher.HashPassword(null, password);  // Use 'null' as we don't have an actual Admin instance here
        }

        // Verify the entered password for Admin users against the stored hashed password
        public static bool VerifyPasswordForAdmin(string enteredPassword, string storedHashedPassword)
        {
            var passwordHasher = new PasswordHasher<Admin>();
            var result = passwordHasher.VerifyHashedPassword(null, storedHashedPassword, enteredPassword);

            return result == PasswordVerificationResult.Success;
        }
    }
}
