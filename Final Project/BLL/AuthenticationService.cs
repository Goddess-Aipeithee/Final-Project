using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Final_Project.DAL;
using Final_Project.Models;

namespace Final_Project.BLL
{
    /// <summary>
    /// AuthenticationService handles user authentication and registration
    /// </summary>
    public class AuthenticationService
    {
        private UserRepository _userRepository = new UserRepository();
        private OrganizationRepository _orgRepository = new OrganizationRepository();
        private TeamMemberRepository _teamMemberRepository = new TeamMemberRepository();

        /// <summary>
        /// Login user and return authentication result
        /// </summary>
        public AuthenticationResult Login(string username, string password)
        {
            try
            {
                var result = new AuthenticationResult();

                // Get user by username
                User user = _userRepository.GetUserByUsername(username);
                if (user == null)
                {
                    result.IsSuccess = false;
                    result.Message = "Invalid username or password.";
                    return result;
                }

                // Check if user is active
                if (user.Status != "Active")
                {
                    result.IsSuccess = false;
                    result.Message = "Your account is not active. Please contact administrator.";
                    return result;
                }

                // Verify password
                if (!VerifyPassword(password, user.PasswordHash))
                {
                    result.IsSuccess = false;
                    result.Message = "Invalid username or password.";
                    return result;
                }

                // Update last login
                _userRepository.UpdateLastLogin(user.UserId);

                // Get user's organization
                TeamMember teamMember = _teamMemberRepository.GetTeamMemberByUserId(user.UserId);

                result.IsSuccess = true;
                result.Message = "Login successful.";
                result.User = user;
                result.OrganizationId = teamMember?.OrganizationId;

                return result;
            }
            catch (Exception ex)
            {
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = $"Login error: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Register new user
        /// </summary>
        public AuthenticationResult Register(string fullName, string email, string username, string password)
        {
            try
            {
                var result = new AuthenticationResult();

                // Validate inputs
                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || 
                    string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    result.IsSuccess = false;
                    result.Message = "All fields are required.";
                    return result;
                }

                // Check email format
                if (!IsValidEmail(email))
                {
                    result.IsSuccess = false;
                    result.Message = "Invalid email format.";
                    return result;
                }

                // Check password strength
                if (password.Length < 8)
                {
                    result.IsSuccess = false;
                    result.Message = "Password must be at least 8 characters long.";
                    return result;
                }

                // Check if username already exists
                if (_userRepository.UsernameExists(username))
                {
                    result.IsSuccess = false;
                    result.Message = "Username already exists.";
                    return result;
                }

                // Check if email already exists
                if (_userRepository.EmailExists(email))
                {
                    result.IsSuccess = false;
                    result.Message = "Email already exists.";
                    return result;
                }

                // Create user
                var user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Username = username,
                    PasswordHash = HashPassword(password),
                    Status = "Active"
                };

                int userId = _userRepository.CreateUser(user);
                user.UserId = userId;

                result.IsSuccess = true;
                result.Message = "User registered successfully.";
                result.User = user;

                return result;
            }
            catch (Exception ex)
            {
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    Message = $"Registration error: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Hash password using SHA256
        /// </summary>
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        /// <summary>
        /// Verify password
        /// </summary>
        private bool VerifyPassword(string password, string hash)
        {
            byte[] hashOfInput = System.Security.Cryptography.SHA256.Create()
                .ComputeHash(Encoding.UTF8.GetBytes(password));
            string hashOfInputStr = Convert.ToBase64String(hashOfInput);
            return hashOfInputStr.Equals(hash);
        }

        /// <summary>
        /// Validate email format
        /// </summary>
        private bool IsValidEmail(string email)
        {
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
    }

    /// <summary>
    /// OrganizationService handles organization-related operations
    /// </summary>
    public class OrganizationService
    {
        private OrganizationRepository _orgRepository = new OrganizationRepository();
        private TeamMemberRepository _teamMemberRepository = new TeamMemberRepository();

        /// <summary>
        /// Create new organization
        /// </summary>
        public Organization CreateOrganization(string organizationName, string description, int createdBy)
        {
            try
            {
                var org = new Organization
                {
                    OrganizationName = organizationName,
                    Description = description,
                    TeamCode = _orgRepository.GenerateTeamCode(),
                    CreatedBy = createdBy,
                    Status = "Active"
                };

                int orgId = _orgRepository.CreateOrganization(org);
                org.OrganizationId = orgId;

                // Add creator as administrator
                var teamMember = new TeamMember
                {
                    OrganizationId = orgId,
                    UserId = createdBy,
                    Role = "Administrator",
                    Status = "Active"
                };
                _teamMemberRepository.CreateTeamMember(teamMember);

                return org;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating organization: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Join organization by team code
        /// </summary>
        public bool JoinOrganization(int userId, string teamCode)
        {
            try
            {
                Organization org = _orgRepository.GetOrganizationByTeamCode(teamCode);
                if (org == null)
                {
                    throw new Exception("Organization not found.");
                }

                var teamMember = new TeamMember
                {
                    OrganizationId = org.OrganizationId,
                    UserId = userId,
                    Role = "Viewer",
                    Status = "Pending Approval"
                };

                _teamMemberRepository.CreateTeamMember(teamMember);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error joining organization: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// InventoryService handles inventory operations
    /// </summary>
    public class InventoryService
    {
        private InventoryRepository _inventoryRepository = new InventoryRepository();
        private ActivityLogRepository _activityLogRepository = new ActivityLogRepository();

        /// <summary>
        /// Get inventory statistics
        /// </summary>
        public Dictionary<string, int> GetInventoryStats(int organizationId)
        {
            try
            {
                var items = _inventoryRepository.GetInventoryByOrganization(organizationId);
                var stats = new Dictionary<string, int>
                {
                    { "Total", items.Count },
                    { "Available", 0 },
                    { "LowStock", 0 },
                    { "OutOfStock", 0 }
                };

                foreach (var item in items)
                {
                    if (item.Status == "Available")
                        stats["Available"]++;
                    else if (item.Status == "Low Stock")
                        stats["LowStock"]++;
                    else if (item.Status == "Out of Stock")
                        stats["OutOfStock"]++;
                }

                return stats;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting inventory stats: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Stock in items
        /// </summary>
        public bool StockIn(int itemId, int quantity, int userId, int organizationId, string notes)
        {
            try
            {
                _inventoryRepository.UpdateQuantity(itemId, quantity);

                // Log transaction
                var transaction = new InventoryTransaction
                {
                    ItemId = itemId,
                    UserId = userId,
                    TransactionType = "Stock In",
                    QuantityChange = quantity,
                    TransactionDate = DateTime.Now,
                    Notes = notes
                };
                // TODO: Log transaction to database

                // Log activity
                var activity = new ActivityLog
                {
                    OrganizationId = organizationId,
                    UserId = userId,
                    Action = "Stock In",
                    Description = $"Added {quantity} units to inventory item {itemId}",
                    RelatedEntityType = "Inventory",
                    RelatedEntityId = itemId,
                    ActivityDate = DateTime.Now
                };
                _activityLogRepository.LogActivity(activity);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during stock in: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Stock out items
        /// </summary>
        public bool StockOut(int itemId, int quantity, int userId, int organizationId, string notes)
        {
            try
            {
                InventoryItem item = _inventoryRepository.GetInventoryItemById(itemId);
                if (item == null)
                {
                    throw new Exception("Item not found.");
                }

                if (item.Quantity < quantity)
                {
                    throw new Exception("Insufficient quantity in stock.");
                }

                _inventoryRepository.UpdateQuantity(itemId, -quantity);

                // Log activity
                var activity = new ActivityLog
                {
                    OrganizationId = organizationId,
                    UserId = userId,
                    Action = "Stock Out",
                    Description = $"Removed {quantity} units from inventory item {itemId}",
                    RelatedEntityType = "Inventory",
                    RelatedEntityId = itemId,
                    ActivityDate = DateTime.Now
                };
                _activityLogRepository.LogActivity(activity);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during stock out: {ex.Message}", ex);
            }
        }
    }

    /// <summary>
    /// TaskService handles task operations
    /// </summary>
    public class TaskService
    {
        private TaskRepository _taskRepository = new TaskRepository();
        private ActivityLogRepository _activityLogRepository = new ActivityLogRepository();

        /// <summary>
        /// Get dashboard statistics for tasks
        /// </summary>
        public Dictionary<string, int> GetTaskStats(int organizationId)
        {
            try
            {
                var tasks = _taskRepository.GetTasksByOrganization(organizationId);
                var stats = new Dictionary<string, int>
                {
                    { "Total", tasks.Count },
                    { "Pending", 0 },
                    { "InProgress", 0 },
                    { "Completed", 0 },
                    { "Overdue", 0 }
                };

                foreach (var task in tasks)
                {
                    if (task.IsOverdue())
                        stats["Overdue"]++;
                    else if (task.Status == "Pending")
                        stats["Pending"]++;
                    else if (task.Status == "In Progress")
                        stats["InProgress"]++;
                    else if (task.Status == "Completed")
                        stats["Completed"]++;
                }

                return stats;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting task stats: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new task
        /// </summary>
        public LogisticTask CreateTask(LogisticTask task, int organizationId, int userId)
        {
            try
            {
                task.OrganizationId = organizationId;
                task.CreatedBy = userId;
                task.Status = "Pending";

                int taskId = _taskRepository.CreateTask(task);
                task.TaskId = taskId;

                // Log activity
                var activity = new ActivityLog
                {
                    OrganizationId = organizationId,
                    UserId = userId,
                    Action = "Create Task",
                    Description = $"Created task: {task.TaskName}",
                    RelatedEntityType = "Task",
                    RelatedEntityId = taskId,
                    ActivityDate = DateTime.Now
                };
                _activityLogRepository.LogActivity(activity);

                return task;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating task: {ex.Message}", ex);
            }
        }
    }
}
