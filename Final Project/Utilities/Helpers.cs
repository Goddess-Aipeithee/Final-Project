using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Final_Project.Utilities
{
    /// <summary>
    /// ValidationHelper provides common validation methods
    /// </summary>
    public class ValidationHelper
    {
        /// <summary>
        /// Validate email format
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validate password strength
        /// </summary>
        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;

            // At least one uppercase, one lowercase, one digit
            bool hasUpper = Regex.IsMatch(password, "[A-Z]");
            bool hasLower = Regex.IsMatch(password, "[a-z]");
            bool hasDigit = Regex.IsMatch(password, "[0-9]");

            return hasUpper && hasLower && hasDigit;
        }

        /// <summary>
        /// Validate username
        /// </summary>
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                return false;

            // Alphanumeric and underscores only
            return Regex.IsMatch(username, "^[a-zA-Z0-9_]{3,}$");
        }

        /// <summary>
        /// Validate numeric input
        /// </summary>
        public static bool IsNumeric(string value)
        {
            return int.TryParse(value, out _);
        }

        /// <summary>
        /// Validate decimal input
        /// </summary>
        public static bool IsDecimal(string value)
        {
            return decimal.TryParse(value, out _);
        }

        /// <summary>
        /// Validate required field
        /// </summary>
        public static bool IsRequired(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Validate date format
        /// </summary>
        public static bool IsValidDate(string value)
        {
            return DateTime.TryParse(value, out _);
        }

        /// <summary>
        /// Get error message for validation
        /// </summary>
        public static string GetValidationErrorMessage(string fieldName, string validationType)
        {
            return validationType switch
            {
                "required" => $"{fieldName} is required.",
                "email" => $"{fieldName} must be a valid email address.",
                "password" => $"{fieldName} must be at least 8 characters with uppercase, lowercase, and numbers.",
                "username" => $"{fieldName} must be 3+ characters (letters, numbers, underscores only).",
                "numeric" => $"{fieldName} must be a valid number.",
                "decimal" => $"{fieldName} must be a valid decimal value.",
                "date" => $"{fieldName} must be a valid date.",
                _ => $"{fieldName} is invalid."
            };
        }
    }

    /// <summary>
    /// EncryptionHelper provides password hashing and encryption utilities
    /// </summary>
    public class EncryptionHelper
    {
        /// <summary>
        /// Hash password using SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "";

            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        /// <summary>
        /// Verify password against hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
                return false;

            string hashOfInput = HashPassword(password);
            return hashOfInput.Equals(hash);
        }

        /// <summary>
        /// Generate random string (for tokens, codes)
        /// </summary>
        public static string GenerateRandomString(int length = 16)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[random.Next(chars.Length)])
                .ToArray());
        }

        /// <summary>
        /// Generate unique ID
        /// </summary>
        public static string GenerateUniqueId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
        }
    }

    /// <summary>
    /// Logger provides application logging functionality
    /// </summary>
    public static class Logger
    {
        private static readonly string LogDirectory = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LOGIMA", "Logs");

        static Logger()
        {
            // Create log directory if it doesn't exist
            if (!System.IO.Directory.Exists(LogDirectory))
            {
                System.IO.Directory.CreateDirectory(LogDirectory);
            }
        }

        /// <summary>
        /// Log information message
        /// </summary>
        public static void LogInfo(string message)
        {
            Log("INFO", message);
        }

        /// <summary>
        /// Log warning message
        /// </summary>
        public static void LogWarning(string message)
        {
            Log("WARNING", message);
        }

        /// <summary>
        /// Log error message
        /// </summary>
        public static void LogError(string message, Exception ex = null)
        {
            string fullMessage = ex != null ? $"{message}\n{ex}" : message;
            Log("ERROR", fullMessage);
        }

        /// <summary>
        /// Log debug message
        /// </summary>
        public static void LogDebug(string message)
        {
            Log("DEBUG", message);
        }

        /// <summary>
        /// Internal logging method
        /// </summary>
        private static void Log(string level, string message)
        {
            try
            {
                string logFile = System.IO.Path.Combine(LogDirectory, $"logima_{DateTime.Now:yyyy-MM-dd}.log");
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

                lock (LogDirectory) // Prevent concurrent file access
                {
                    System.IO.File.AppendAllText(logFile, logEntry + Environment.NewLine);
                }

                // Also output to console
                Console.WriteLine(logEntry);
            }
            catch
            {
                // Silently fail to prevent logging from breaking the application
            }
        }

        /// <summary>
        /// Clear old logs (older than specified days)
        /// </summary>
        public static void ClearOldLogs(int daysOld = 30)
        {
            try
            {
                var logFiles = System.IO.Directory.GetFiles(LogDirectory, "logima_*.log");
                foreach (var file in logFiles)
                {
                    var fileInfo = new System.IO.FileInfo(file);
                    if (DateTime.Now - fileInfo.CreationTime > TimeSpan.FromDays(daysOld))
                    {
                        System.IO.File.Delete(file);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError("Error clearing old logs", ex);
            }
        }
    }

    /// <summary>
    /// StringHelper provides string manipulation utilities
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// Truncate string to specified length
        /// </summary>
        public static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// Capitalize first letter
        /// </summary>
        public static string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return char.ToUpper(value[0]) + value.Substring(1);
        }

        /// <summary>
        /// Convert to title case
        /// </summary>
        public static string ToTitleCase(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            System.Globalization.TextInfo textInfo = new System.Globalization.CultureInfo("en-US", false).TextInfo;
            return textInfo.ToTitleCase(value.ToLower());
        }

        /// <summary>
        /// Check if string is null or empty
        /// </summary>
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Format currency
        /// </summary>
        public static string FormatCurrency(decimal value)
        {
            return value.ToString("C2");
        }

        /// <summary>
        /// Format percentage
        /// </summary>
        public static string FormatPercentage(decimal value, int decimals = 2)
        {
            return value.ToString($"F{decimals}") + "%";
        }

        /// <summary>
        /// Format date
        /// </summary>
        public static string FormatDate(DateTime date)
        {
            return date.ToString("MM/dd/yyyy");
        }

        /// <summary>
        /// Format date and time
        /// </summary>
        public static string FormatDateTime(DateTime dateTime)
        {
            return dateTime.ToString("MM/dd/yyyy HH:mm:ss");
        }
    }

    /// <summary>
    /// DateTimeHelper provides date/time utilities
    /// </summary>
    public static class DateTimeHelper
    {
        /// <summary>
        /// Get time span description (e.g., "2 days ago")
        /// </summary>
        public static string GetTimeSpanDescription(DateTime date)
        {
            var span = DateTime.Now - date;

            if (span.TotalSeconds < 60)
                return "just now";
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} minute{((int)span.TotalMinutes != 1 ? "s" : "")} ago";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} hour{((int)span.TotalHours != 1 ? "s" : "")} ago";
            if (span.TotalDays < 7)
                return $"{(int)span.TotalDays} day{((int)span.TotalDays != 1 ? "s" : "")} ago";
            if (span.TotalDays < 30)
                return $"{(int)(span.TotalDays / 7)} week{((int)(span.TotalDays / 7) != 1 ? "s" : "")} ago";

            return date.ToString("MM/dd/yyyy");
        }

        /// <summary>
        /// Check if date is today
        /// </summary>
        public static bool IsToday(DateTime date)
        {
            return date.Date == DateTime.Today;
        }

        /// <summary>
        /// Check if date is tomorrow
        /// </summary>
        public static bool IsTomorrow(DateTime date)
        {
            return date.Date == DateTime.Today.AddDays(1);
        }

        /// <summary>
        /// Check if date is this week
        /// </summary>
        public static bool IsThisWeek(DateTime date)
        {
            var today = DateTime.Today;
            var start = today.AddDays(-(int)today.DayOfWeek);
            var end = start.AddDays(6);
            return date >= start && date <= end;
        }

        /// <summary>
        /// Get days until deadline
        /// </summary>
        public static int GetDaysUntilDeadline(DateTime deadline)
        {
            return (int)(deadline - DateTime.Now).TotalDays;
        }

        /// <summary>
        /// Check if deadline is overdue
        /// </summary>
        public static bool IsOverdue(DateTime deadline)
        {
            return deadline < DateTime.Now;
        }
    }
}
