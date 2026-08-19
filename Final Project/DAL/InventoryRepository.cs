using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Final_Project.Models;

namespace Final_Project.DAL
{
    /// <summary>
    /// InventoryRepository handles all database operations for InventoryItem entity
    /// </summary>
    public class InventoryRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get all inventory items for an organization
        /// </summary>
        public List<InventoryItem> GetInventoryByOrganization(int organizationId)
        {
            try
            {
                string query = @"
                    SELECT * FROM inventory 
                    WHERE organization_id = @orgId 
                    ORDER BY item_name";

                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<InventoryItem> items = new List<InventoryItem>();
                foreach (DataRow row in dt.Rows)
                {
                    items.Add(MapRowToInventoryItem(row));
                }
                return items;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting inventory: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get low stock items for an organization
        /// </summary>
        public List<InventoryItem> GetLowStockItems(int organizationId)
        {
            try
            {
                string query = @"
                    SELECT * FROM inventory 
                    WHERE organization_id = @orgId 
                    AND (quantity <= minimum_stock OR quantity = 0)
                    ORDER BY quantity ASC";

                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<InventoryItem> items = new List<InventoryItem>();
                foreach (DataRow row in dt.Rows)
                {
                    items.Add(MapRowToInventoryItem(row));
                }
                return items;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting low stock items: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get inventory item by ID
        /// </summary>
        public InventoryItem GetInventoryItemById(int itemId)
        {
            try
            {
                string query = "SELECT * FROM inventory WHERE item_id = @itemId";
                MySqlParameter[] parameters = { new MySqlParameter("@itemId", itemId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToInventoryItem(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting inventory item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new inventory item
        /// </summary>
        public int CreateInventoryItem(InventoryItem item)
        {
            try
            {
                item.UpdateStatus();

                string query = @"
                    INSERT INTO inventory (organization_id, category_id, item_name, quantity, unit, 
                        unit_price, minimum_stock, location, assigned_person, description, status, created_date, last_updated)
                    VALUES (@orgId, @catId, @name, @qty, @unit, @price, @minStock, @loc, @assigned, @desc, @status, UTC_TIMESTAMP(), UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", item.OrganizationId),
                    new MySqlParameter("@catId", item.CategoryId),
                    new MySqlParameter("@name", item.ItemName),
                    new MySqlParameter("@qty", item.Quantity),
                    new MySqlParameter("@unit", item.Unit ?? ""),
                    new MySqlParameter("@price", item.UnitPrice),
                    new MySqlParameter("@minStock", item.MinimumStock),
                    new MySqlParameter("@loc", item.Location ?? ""),
                    new MySqlParameter("@assigned", item.AssignedPerson ?? (object)DBNull.Value),
                    new MySqlParameter("@desc", item.Description ?? ""),
                    new MySqlParameter("@status", item.Status)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating inventory item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update inventory item
        /// </summary>
        public bool UpdateInventoryItem(InventoryItem item)
        {
            try
            {
                item.UpdateStatus();

                string query = @"
                    UPDATE inventory 
                    SET item_name = @name, category_id = @catId, quantity = @qty, 
                        unit = @unit, unit_price = @price, minimum_stock = @minStock,
                        location = @loc, assigned_person = @assigned, description = @desc,
                        status = @status, last_updated = UTC_TIMESTAMP()
                    WHERE item_id = @itemId";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@name", item.ItemName),
                    new MySqlParameter("@catId", item.CategoryId),
                    new MySqlParameter("@qty", item.Quantity),
                    new MySqlParameter("@unit", item.Unit ?? ""),
                    new MySqlParameter("@price", item.UnitPrice),
                    new MySqlParameter("@minStock", item.MinimumStock),
                    new MySqlParameter("@loc", item.Location ?? ""),
                    new MySqlParameter("@assigned", item.AssignedPerson ?? (object)DBNull.Value),
                    new MySqlParameter("@desc", item.Description ?? ""),
                    new MySqlParameter("@status", item.Status),
                    new MySqlParameter("@itemId", item.ItemId)
                };

                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating inventory item: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update inventory quantity (stock in or stock out)
        /// </summary>
        public bool UpdateQuantity(int itemId, int quantityChange)
        {
            try
            {
                string query = @"
                    UPDATE inventory 
                    SET quantity = quantity + @change, last_updated = UTC_TIMESTAMP()
                    WHERE item_id = @itemId";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@change", quantityChange),
                    new MySqlParameter("@itemId", itemId)
                };

                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);

                // Update status after quantity change
                if (rowsAffected > 0)
                {
                    InventoryItem item = GetInventoryItemById(itemId);
                    UpdateInventoryItemStatus(itemId, item.Status);
                }

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating quantity: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update inventory item status
        /// </summary>
        public bool UpdateInventoryItemStatus(int itemId, string status)
        {
            try
            {
                string query = "UPDATE inventory SET status = @status, last_updated = UTC_TIMESTAMP() WHERE item_id = @itemId";
                MySqlParameter[] parameters = {
                    new MySqlParameter("@status", status),
                    new MySqlParameter("@itemId", itemId)
                };
                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating status: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get total inventory value for an organization
        /// </summary>
        public decimal GetTotalInventoryValue(int organizationId)
        {
            try
            {
                string query = "SELECT SUM(quantity * unit_price) FROM inventory WHERE organization_id = @orgId";
                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                object result = _dbProvider.ExecuteScalar(query, parameters);
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calculating total inventory value: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to InventoryItem object
        /// </summary>
        private InventoryItem MapRowToInventoryItem(DataRow row)
        {
            return new InventoryItem
            {
                ItemId = Convert.ToInt32(row["item_id"]),
                OrganizationId = Convert.ToInt32(row["organization_id"]),
                CategoryId = Convert.ToInt32(row["category_id"]),
                ItemName = row["item_name"].ToString(),
                Quantity = Convert.ToInt32(row["quantity"]),
                Unit = row["unit"].ToString(),
                UnitPrice = Convert.ToDecimal(row["unit_price"]),
                MinimumStock = Convert.ToInt32(row["minimum_stock"]),
                Location = row["location"]?.ToString() ?? "",
                AssignedPerson = row["assigned_person"] == DBNull.Value ? null : Convert.ToInt32(row["assigned_person"]),
                Description = row["description"]?.ToString() ?? "",
                Status = row["status"].ToString(),
                CreatedDate = Convert.ToDateTime(row["created_date"]),
                LastUpdated = Convert.ToDateTime(row["last_updated"])
            };
        }
    }

    /// <summary>
    /// TaskRepository handles all database operations for LogisticTask entity
    /// </summary>
    public class TaskRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get all tasks for an organization
        /// </summary>
        public List<LogisticTask> GetTasksByOrganization(int organizationId)
        {
            try
            {
                string query = @"
                    SELECT * FROM tasks 
                    WHERE organization_id = @orgId 
                    ORDER BY deadline ASC, priority DESC";

                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<LogisticTask> tasks = new List<LogisticTask>();
                foreach (DataRow row in dt.Rows)
                {
                    tasks.Add(MapRowToTask(row));
                }
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting tasks: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get tasks assigned to a specific user
        /// </summary>
        public List<LogisticTask> GetTasksAssignedToUser(int userId)
        {
            try
            {
                string query = @"
                    SELECT * FROM tasks 
                    WHERE assigned_to = @userId 
                    ORDER BY deadline ASC";

                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<LogisticTask> tasks = new List<LogisticTask>();
                foreach (DataRow row in dt.Rows)
                {
                    tasks.Add(MapRowToTask(row));
                }
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user tasks: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get overdue tasks
        /// </summary>
        public List<LogisticTask> GetOverdueTasks(int organizationId)
        {
            try
            {
                string query = @"
                    SELECT * FROM tasks 
                    WHERE organization_id = @orgId 
                    AND deadline < NOW() 
                    AND status != 'Completed'
                    ORDER BY deadline ASC";

                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<LogisticTask> tasks = new List<LogisticTask>();
                foreach (DataRow row in dt.Rows)
                {
                    tasks.Add(MapRowToTask(row));
                }
                return tasks;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting overdue tasks: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new task
        /// </summary>
        public int CreateTask(LogisticTask task)
        {
            try
            {
                string query = @"
                    INSERT INTO tasks (organization_id, category_id, task_name, assigned_to, priority, 
                        deadline, status, location, description, created_by, created_date, last_updated)
                    VALUES (@orgId, @catId, @name, @assignedTo, @priority, @deadline, 
                           @status, @location, @desc, @createdBy, UTC_TIMESTAMP(), UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", task.OrganizationId),
                    new MySqlParameter("@catId", task.CategoryId ?? (object)DBNull.Value),
                    new MySqlParameter("@name", task.TaskName),
                    new MySqlParameter("@assignedTo", task.AssignedTo),
                    new MySqlParameter("@priority", task.Priority),
                    new MySqlParameter("@deadline", task.Deadline ?? (object)DBNull.Value),
                    new MySqlParameter("@status", task.Status),
                    new MySqlParameter("@location", task.Location ?? ""),
                    new MySqlParameter("@desc", task.Description ?? ""),
                    new MySqlParameter("@createdBy", task.CreatedBy)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating task: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update task
        /// </summary>
        public bool UpdateTask(LogisticTask task)
        {
            try
            {
                string query = @"
                    UPDATE tasks 
                    SET task_name = @name, category_id = @catId, assigned_to = @assignedTo,
                        priority = @priority, deadline = @deadline, status = @status,
                        location = @location, description = @desc, last_updated = UTC_TIMESTAMP()
                    WHERE task_id = @taskId";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@name", task.TaskName),
                    new MySqlParameter("@catId", task.CategoryId ?? (object)DBNull.Value),
                    new MySqlParameter("@assignedTo", task.AssignedTo),
                    new MySqlParameter("@priority", task.Priority),
                    new MySqlParameter("@deadline", task.Deadline ?? (object)DBNull.Value),
                    new MySqlParameter("@status", task.Status),
                    new MySqlParameter("@location", task.Location ?? ""),
                    new MySqlParameter("@desc", task.Description ?? ""),
                    new MySqlParameter("@taskId", task.TaskId)
                };

                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating task: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to LogisticTask object
        /// </summary>
        private LogisticTask MapRowToTask(DataRow row)
        {
            return new LogisticTask
            {
                TaskId = Convert.ToInt32(row["task_id"]),
                OrganizationId = Convert.ToInt32(row["organization_id"]),
                CategoryId = row["category_id"] == DBNull.Value ? null : Convert.ToInt32(row["category_id"]),
                TaskName = row["task_name"].ToString(),
                AssignedTo = Convert.ToInt32(row["assigned_to"]),
                Priority = row["priority"].ToString(),
                Deadline = row["deadline"] == DBNull.Value ? null : Convert.ToDateTime(row["deadline"]),
                Status = row["status"].ToString(),
                Location = row["location"].ToString(),
                Description = row["description"]?.ToString() ?? "",
                CreatedBy = Convert.ToInt32(row["created_by"]),
                CreatedDate = Convert.ToDateTime(row["created_date"]),
                LastUpdated = Convert.ToDateTime(row["last_updated"])
            };
        }
    }
}
