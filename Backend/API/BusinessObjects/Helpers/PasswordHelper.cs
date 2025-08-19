using BCrypt.Net;

namespace BusinessObjects.Helpers {
    public static class PasswordHelper {
        // Hash a plain-text password
        public static string HashPassword(string plainTextPassword) {
            return BCrypt.Net.BCrypt.HashPassword(plainTextPassword);
        }

        // Verify a plain-text password against a hashed password
        public static bool VerifyPassword(string plainTextPassword, string hashedPassword) {
            return BCrypt.Net.BCrypt.Verify(plainTextPassword, hashedPassword);
        }
    }
}