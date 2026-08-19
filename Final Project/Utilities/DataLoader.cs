using System;
using Final_Project.DAL;
using Final_Project.Models;

namespace Final_Project.Utilities
{
    /// <summary>
    /// DataLoader provides methods to populate sample data for testing
    /// </summary>
    public class DataLoader
    {
        private UserRepository _userRepository = new UserRepository();
        private OrganizationRepository _orgRepository = new OrganizationRepository();
        private TeamMemberRepository _teamMemberRepository = new TeamMemberRepository();
        private CategoryRepository _categoryRepository = new CategoryRepository();
        private InventoryRepository _inventoryRepository = new InventoryRepository();
        private TaskRepository _taskRepository = new TaskRepository();

        /// <summary>
        /// Load sample data (for demo purposes)
        /// </summary>
        public void LoadSampleData()
        {
            try
            {
                Console.WriteLine("Loading sample data...");

                // Check if sample user exists
                if (_userRepository.GetUserByUsername("nj_castanarez") != null)
                {
                    Console.WriteLine("Sample data already exists. Skipping load.");
                    return;
                }

                // Create users
                Console.WriteLine("Creating sample users...");
                var user1 = CreateSampleUser("NJ Castañarez", "nj@logima.com", "nj_castanarez", "password123");
                var user2 = CreateSampleUser("Ana Santos", "ana@logima.com", "ana_santos", "password123");
                var user3 = CreateSampleUser("Mark Johnson", "mark@logima.com", "mark_johnson", "password123");

                // Create organization
                Console.WriteLine("Creating sample organization...");
                var org = new Organization
                {
                    OrganizationName = "ICPEP-SE UM Davao",
                    Description = "Information and Communications Professional Education Program",
                    TeamCode = _orgRepository.GenerateTeamCode(),
                    CreatedBy = user1.UserId,
                    Status = "Active"
                };
                int orgId = _orgRepository.CreateOrganization(org);

                // Create team members
                Console.WriteLine("Creating team members...");
                CreateTeamMember(orgId, user1.UserId, "Administrator", "Active");
                CreateTeamMember(orgId, user2.UserId, "Logistics Officer", "Active");
                CreateTeamMember(orgId, user3.UserId, "Warehouse Staff", "Active");

                // Create categories
                Console.WriteLine("Creating categories...");
                int catEquipment = CreateCategory(orgId, "Equipment", "Office and logistics equipment");
                int catSupplies = CreateCategory(orgId, "Supplies", "Consumable supplies and materials");
                int catDocuments = CreateCategory(orgId, "Documents", "Important documents and records");
                int catTransport = CreateCategory(orgId, "Transportation", "Vehicles and transport equipment");

                // Create inventory items
                Console.WriteLine("Creating inventory items...");
                CreateInventoryItem(orgId, catSupplies, "Bond Paper A4", 250, "Pack", 5.00m, 100, "Storage Room A", user1.UserId);
                CreateInventoryItem(orgId, catEquipment, "USB Cable", 12, "Piece", 80.00m, 20, "Equipment Cabinet", user3.UserId);
                CreateInventoryItem(orgId, catEquipment, "Mouse", 0, "Piece", 450.00m, 10, "Equipment Cabinet", user1.UserId);
                CreateInventoryItem(orgId, catSupplies, "Printer Ink", 8, "Bottle", 200.00m, 20, "Storage Room B", user2.UserId);
                CreateInventoryItem(orgId, catEquipment, "Monitor Stand", 45, "Piece", 1200.00m, 5, "Storage Room A", user1.UserId);

                // Create tasks
                Console.WriteLine("Creating tasks...");
                CreateTask(orgId, catEquipment, "Booth Setup", user1.UserId, "HIGH", DateTime.Now.AddDays(5), 
                    "Engineering Building", "Prepare booth materials and equipment", user1.UserId);
                CreateTask(orgId, catEquipment, "Equipment Delivery", user3.UserId, "MEDIUM", DateTime.Now.AddDays(6),
                    "Main Campus", "Deliver equipment to designated locations", user1.UserId);
                CreateTask(orgId, catSupplies, "Inventory Audit", user1.UserId, "HIGH", DateTime.Now.AddDays(10),
                    "Storage Room A", "Complete quarterly inventory audit", user1.UserId);

                Console.WriteLine("Sample data loaded successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading sample data: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Create a sample user
        /// </summary>
        private User CreateSampleUser(string fullName, string email, string username, string password)
        {
            try
            {
                // Simple password hashing for demo (not recommended for production)
                string passwordHash = System.Convert.ToBase64String(
                    System.Security.Cryptography.SHA256.Create()
                        .ComputeHash(System.Text.Encoding.UTF8.GetBytes(password)));

                var user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Username = username,
                    PasswordHash = passwordHash,
                    Status = "Active"
                };

                int userId = _userRepository.CreateUser(user);
                user.UserId = userId;
                Console.WriteLine($"  - Created user: {username}");
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user {username}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a team member
        /// </summary>
        private bool CreateTeamMember(int orgId, int userId, string role, string status)
        {
            try
            {
                var member = new TeamMember
                {
                    OrganizationId = orgId,
                    UserId = userId,
                    Role = role,
                    Status = status
                };
                _teamMemberRepository.CreateTeamMember(member);
                Console.WriteLine($"  - Added team member with role: {role}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating team member: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Create a category
        /// </summary>
        private int CreateCategory(int orgId, string categoryName, string description)
        {
            try
            {
                var category = new Category
                {
                    OrganizationId = orgId,
                    CategoryName = categoryName,
                    Description = description,
                    Status = "Active"
                };
                int catId = _categoryRepository.CreateCategory(category);
                Console.WriteLine($"  - Created category: {categoryName}");
                return catId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Create an inventory item
        /// </summary>
        private bool CreateInventoryItem(int orgId, int categoryId, string itemName, int quantity, 
            string unit, decimal unitPrice, int minStock, string location, int assignedPerson)
        {
            try
            {
                var item = new InventoryItem
                {
                    OrganizationId = orgId,
                    CategoryId = categoryId,
                    ItemName = itemName,
                    Quantity = quantity,
                    Unit = unit,
                    UnitPrice = unitPrice,
                    MinimumStock = minStock,
                    Location = location,
                    AssignedPerson = assignedPerson,
                    Description = "",
                    Status = "Available"
                };
                item.UpdateStatus(); // Set correct status based on quantity

                int itemId = _inventoryRepository.CreateInventoryItem(item);
                Console.WriteLine($"  - Created inventory item: {itemName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating inventory item {itemName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Create a task
        /// </summary>
        private bool CreateTask(int orgId, int categoryId, string taskName, int assignedTo, 
            string priority, DateTime deadline, string location, string description, int createdBy)
        {
            try
            {
                var task = new LogisticTask
                {
                    OrganizationId = orgId,
                    CategoryId = categoryId,
                    TaskName = taskName,
                    AssignedTo = assignedTo,
                    Priority = priority,
                    Deadline = deadline,
                    Status = "Pending",
                    Location = location,
                    Description = description,
                    CreatedBy = createdBy
                };

                int taskId = _taskRepository.CreateTask(task);
                Console.WriteLine($"  - Created task: {taskName}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating task {taskName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Clear all data (for testing purposes)
        /// </summary>
        public void ClearAllData()
        {
            try
            {
                // This would require implementing delete methods in repositories
                // For now, users can manually clear data via MySQL
                Console.WriteLine("To clear all data, run: DELETE FROM logima_db.*;");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clearing data: {ex.Message}");
            }
        }
    }
}
