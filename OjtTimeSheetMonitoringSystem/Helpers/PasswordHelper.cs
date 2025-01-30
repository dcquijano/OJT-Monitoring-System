using BCrypt.Net;
using Microsoft.AspNetCore.Identity;
using OjtTimeSheetMonitoringSystem.Models;

namespace OjtTimeSheetMonitoringSystem.Helpers
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string enteredPassword, string storedHashedPassword)
        {
            var passwordHasher = new PasswordHasher<Admin>();

            // Verify if the entered password matches the stored hashed password
            var result = passwordHasher.VerifyHashedPassword(null, storedHashedPassword, enteredPassword);

            return result == PasswordVerificationResult.Success;
        }
    }
}
