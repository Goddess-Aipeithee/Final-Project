using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Final_Project.Models;

namespace Final_Project.DAL
{
    /// <summary>
    /// UserRepository handles all database operations for User entity
    /// </summary>
    public class UserRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get user by username
        /// </summary>
        public User GetUserByUsername(string username)
        {
            try
            {
                string query = "SELECT * FROM users WHERE username = @username LIMIT 1";
                MySqlParameter[] parameters = { new MySqlParameter("@username", username) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToUser(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user by username: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get user by email
        /// </summary>
        public User GetUserByEmail(string email)
        {
            try
            {
                string query = "SELECT * FROM users WHERE email = @email LIMIT 1";
                MySqlParameter[] parameters = { new MySqlParameter("@email", email) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToUser(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user by email: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public User GetUserById(int userId)
        {
            try
            {
                string query = "SELECT * FROM users WHERE user_id = @userId";
                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToUser(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting user by ID: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new user
        /// </summary>
        public int CreateUser(User user)
        {
            try
            {
                string query = @"
                    INSERT INTO users (full_name, email, username, password_hash, status, created_date)
                    VALUES (@fullName, @email, @username, @passwordHash, @status, UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@fullName", user.FullName),
                    new MySqlParameter("@email", user.Email),
                    new MySqlParameter("@username", user.Username),
                    new MySqlParameter("@passwordHash", user.PasswordHash),
                    new MySqlParameter("@status", user.Status)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating user: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update user
        /// </summary>
        public bool UpdateUser(User user)
        {
            try
            {
                string query = @"
                    UPDATE users 
                    SET full_name = @fullName, email = @email, username = @username, 
                        password_hash = @passwordHash, status = @status
                    WHERE user_id = @userId";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@fullName", user.FullName),
                    new MySqlParameter("@email", user.Email),
                    new MySqlParameter("@username", user.Username),
                    new MySqlParameter("@passwordHash", user.PasswordHash),
                    new MySqlParameter("@status", user.Status),
                    new MySqlParameter("@userId", user.UserId)
                };

                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating user: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Update last login time
        /// </summary>
        public bool UpdateLastLogin(int userId)
        {
            try
            {
                string query = "UPDATE users SET last_login = UTC_TIMESTAMP() WHERE user_id = @userId";
                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                int rowsAffected = _dbProvider.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating last login: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Check if username exists
        /// </summary>
        public bool UsernameExists(string username)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM users WHERE username = @username";
                MySqlParameter[] parameters = { new MySqlParameter("@username", username) };
                object result = _dbProvider.ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking username existence: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Check if email exists
        /// </summary>
        public bool EmailExists(string email)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM users WHERE email = @email";
                MySqlParameter[] parameters = { new MySqlParameter("@email", email) };
                object result = _dbProvider.ExecuteScalar(query, parameters);
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error checking email existence: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to User object
        /// </summary>
        private User MapRowToUser(DataRow row)
        {
            return new User
            {
                UserId = Convert.ToInt32(row["user_id"]),
                FullName = row["full_name"].ToString(),
                Email = row["email"].ToString(),
                Username = row["username"].ToString(),
                PasswordHash = row["password_hash"].ToString(),
                Status = row["status"].ToString(),
                CreatedDate = Convert.ToDateTime(row["created_date"]),
                LastLogin = row["last_login"] == DBNull.Value ? null : Convert.ToDateTime(row["last_login"])
            };
        }
    }

    /// <summary>
    /// OrganizationRepository handles all database operations for Organization entity
    /// </summary>
    public class OrganizationRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get organization by ID
        /// </summary>
        public Organization GetOrganizationById(int organizationId)
        {
            try
            {
                string query = "SELECT * FROM organizations WHERE organization_id = @orgId";
                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToOrganization(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting organization: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get organization by team code
        /// </summary>
        public Organization GetOrganizationByTeamCode(string teamCode)
        {
            try
            {
                string query = "SELECT * FROM organizations WHERE team_code = @teamCode AND status = 'Active'";
                MySqlParameter[] parameters = { new MySqlParameter("@teamCode", teamCode) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToOrganization(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting organization by team code: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new organization
        /// </summary>
        public int CreateOrganization(Organization org)
        {
            try
            {
                string query = @"
                    INSERT INTO organizations (organization_name, description, team_code, created_by, status, created_date)
                    VALUES (@name, @desc, @teamCode, @createdBy, @status, UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@name", org.OrganizationName),
                    new MySqlParameter("@desc", org.Description ?? ""),
                    new MySqlParameter("@teamCode", org.TeamCode),
                    new MySqlParameter("@createdBy", org.CreatedBy),
                    new MySqlParameter("@status", org.Status)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating organization: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Generate unique team code
        /// </summary>
        public string GenerateTeamCode()
        {
            try
            {
                string teamCode = "";
                bool exists = true;

                while (exists)
                {
                    teamCode = "LGM-" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
                    string query = "SELECT COUNT(*) FROM organizations WHERE team_code = @teamCode";
                    MySqlParameter[] parameters = { new MySqlParameter("@teamCode", teamCode) };
                    object result = _dbProvider.ExecuteScalar(query, parameters);
                    exists = Convert.ToInt32(result) > 0;
                }

                return teamCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating team code: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to Organization object
        /// </summary>
        private Organization MapRowToOrganization(DataRow row)
        {
            return new Organization
            {
                OrganizationId = Convert.ToInt32(row["organization_id"]),
                OrganizationName = row["organization_name"].ToString(),
                Description = row["description"].ToString(),
                TeamCode = row["team_code"].ToString(),
                CreatedBy = Convert.ToInt32(row["created_by"]),
                CreatedDate = Convert.ToDateTime(row["created_date"]),
                Status = row["status"].ToString()
            };
        }
    }

    /// <summary>
    /// CategoryRepository handles all database operations for Category entity
    /// </summary>
    public class CategoryRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get all categories for an organization
        /// </summary>
        public List<Category> GetCategoriesByOrganization(int organizationId)
        {
            try
            {
                string query = "SELECT * FROM categories WHERE organization_id = @orgId AND status = 'Active' ORDER BY category_name";
                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<Category> categories = new List<Category>();
                foreach (DataRow row in dt.Rows)
                {
                    categories.Add(MapRowToCategory(row));
                }
                return categories;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting categories: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create new category
        /// </summary>
        public int CreateCategory(Category category)
        {
            try
            {
                string query = @"
                    INSERT INTO categories (organization_id, category_name, description, status, created_date)
                    VALUES (@orgId, @name, @desc, @status, UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", category.OrganizationId),
                    new MySqlParameter("@name", category.CategoryName),
                    new MySqlParameter("@desc", category.Description ?? ""),
                    new MySqlParameter("@status", category.Status)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating category: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to Category object
        /// </summary>
        private Category MapRowToCategory(DataRow row)
        {
            return new Category
            {
                CategoryId = Convert.ToInt32(row["category_id"]),
                OrganizationId = Convert.ToInt32(row["organization_id"]),
                CategoryName = row["category_name"].ToString(),
                Description = row["description"].ToString(),
                Status = row["status"].ToString(),
                CreatedDate = Convert.ToDateTime(row["created_date"])
            };
        }
    }
}
