using System;

namespace Final_Project.Models
{
    /// <summary>
    /// User entity representing a system user
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Status { get; set; } // Active, Inactive, Pending
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLogin { get; set; }
    }

    /// <summary>
    /// Organization entity representing a team/company
    /// </summary>
    public class Organization
    {
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public string Description { get; set; }
        public string TeamCode { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Status { get; set; } // Active, Inactive
    }

    /// <summary>
    /// TeamMember entity representing user membership in an organization
    /// </summary>
    public class TeamMember
    {
        public int TeamMemberId { get; set; }
        public int OrganizationId { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } // Administrator, Logistics Officer, Warehouse Staff, Personnel, Viewer
        public string Status { get; set; } // Active, Inactive, Pending Approval
        public DateTime JoinedDate { get; set; }
    }

    /// <summary>
    /// Category entity for organizing inventory items
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public int OrganizationId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Active, Inactive
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Inventory item entity
    /// </summary>
    public class InventoryItem
    {
        public int ItemId { get; set; }
        public int OrganizationId { get; set; }
        public int CategoryId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public int MinimumStock { get; set; }
        public string Location { get; set; }
        public int? AssignedPerson { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Available, Low Stock, Out of Stock
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdated { get; set; }

        /// <summary>
        /// Calculate total value of inventory item
        /// </summary>
        public decimal GetTotalValue()
        {
            return Quantity * UnitPrice;
        }

        /// <summary>
        /// Check if item is low stock or out of stock
        /// </summary>
        public void UpdateStatus()
        {
            if (Quantity == 0)
                Status = "Out of Stock";
            else if (Quantity <= MinimumStock)
                Status = "Low Stock";
            else
                Status = "Available";
        }
    }

    /// <summary>
    /// Inventory transaction entity for tracking stock changes
    /// </summary>
    public class InventoryTransaction
    {
        public int TransactionId { get; set; }
        public int ItemId { get; set; }
        public int UserId { get; set; }
        public string TransactionType { get; set; } // Stock In, Stock Out, Adjustment, Transfer
        public int QuantityChange { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>
    /// Task entity for logistics tasks and assignments
    /// </summary>
    public class LogisticTask
    {
        public int TaskId { get; set; }
        public int OrganizationId { get; set; }
        public int? CategoryId { get; set; }
        public string TaskName { get; set; }
        public int AssignedTo { get; set; }
        public string Priority { get; set; } // LOW, MEDIUM, HIGH
        public DateTime? Deadline { get; set; }
        public string Status { get; set; } // Pending, In Progress, Completed, Overdue
        public string Location { get; set; }
        public string Description { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastUpdated { get; set; }

        /// <summary>
        /// Check if task is overdue
        /// </summary>
        public bool IsOverdue()
        {
            return Deadline.HasValue && Deadline.Value < DateTime.Now && Status != "Completed";
        }

        /// <summary>
        /// Get days until deadline
        /// </summary>
        public int GetDaysUntilDeadline()
        {
            if (!Deadline.HasValue)
                return -1;
            return (int)(Deadline.Value - DateTime.Now).TotalDays;
        }
    }

    /// <summary>
    /// Notification entity for user notifications
    /// </summary>
    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string NotificationType { get; set; } // Stock Alert, Task Deadline, Member Request, System
        public string Message { get; set; }
        public int? RelatedItemId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// Activity log entity for audit trail
    /// </summary>
    public class ActivityLog
    {
        public int ActivityId { get; set; }
        public int OrganizationId { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; }
        public string Description { get; set; }
        public string RelatedEntityType { get; set; }
        public int? RelatedEntityId { get; set; }
        public DateTime ActivityDate { get; set; }
    }

    /// <summary>
    /// Authentication result entity
    /// </summary>
    public class AuthenticationResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public User User { get; set; }
        public int? OrganizationId { get; set; }
    }

    /// <summary>
    /// Dashboard statistics entity
    /// </summary>
    public class DashboardStats
    {
        public int TotalInventoryItems { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
        public int PendingTasks { get; set; }
        public int OverdueTasks { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public List<string> RecentActivity { get; set; }
    }
}
