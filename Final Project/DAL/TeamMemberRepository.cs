using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using Final_Project.Models;

namespace Final_Project.DAL
{
    /// <summary>
    /// TeamMemberRepository handles team membership operations
    /// </summary>
    public class TeamMemberRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Get team member by user ID
        /// </summary>
        public TeamMember GetTeamMemberByUserId(int userId)
        {
            try
            {
                string query = "SELECT * FROM team_members WHERE user_id = @userId AND status = 'Active' LIMIT 1";
                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return MapRowToTeamMember(dt.Rows[0]);
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting team member: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get all team members for an organization
        /// </summary>
        public List<TeamMember> GetTeamMembersByOrganization(int organizationId)
        {
            try
            {
                string query = "SELECT * FROM team_members WHERE organization_id = @orgId ORDER BY joined_date DESC";
                MySqlParameter[] parameters = { new MySqlParameter("@orgId", organizationId) };
                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);

                List<TeamMember> members = new List<TeamMember>();
                foreach (DataRow row in dt.Rows)
                {
                    members.Add(MapRowToTeamMember(row));
                }
                return members;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting team members: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Create team member
        /// </summary>
        public int CreateTeamMember(TeamMember member)
        {
            try
            {
                string query = @"
                    INSERT INTO team_members (organization_id, user_id, role, status, joined_date)
                    VALUES (@orgId, @userId, @role, @status, UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", member.OrganizationId),
                    new MySqlParameter("@userId", member.UserId),
                    new MySqlParameter("@role", member.Role),
                    new MySqlParameter("@status", member.Status)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating team member: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Map DataRow to TeamMember
        /// </summary>
        private TeamMember MapRowToTeamMember(DataRow row)
        {
            return new TeamMember
            {
                TeamMemberId = Convert.ToInt32(row["team_member_id"]),
                OrganizationId = Convert.ToInt32(row["organization_id"]),
                UserId = Convert.ToInt32(row["user_id"]),
                Role = row["role"].ToString(),
                Status = row["status"].ToString(),
                JoinedDate = Convert.ToDateTime(row["joined_date"])
            };
        }
    }

    /// <summary>
    /// ActivityLogRepository handles activity logging
    /// </summary>
    public class ActivityLogRepository
    {
        private DatabaseProvider _dbProvider = DatabaseProvider.Instance;

        /// <summary>
        /// Log an activity
        /// </summary>
        public int LogActivity(ActivityLog activity)
        {
            try
            {
                string query = @"
                    INSERT INTO activity_log (organization_id, user_id, action, description, 
                        related_entity_type, related_entity_id, activity_date)
                    VALUES (@orgId, @userId, @action, @desc, @entityType, @entityId, UTC_TIMESTAMP())";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", activity.OrganizationId),
                    new MySqlParameter("@userId", activity.UserId),
                    new MySqlParameter("@action", activity.Action),
                    new MySqlParameter("@desc", activity.Description ?? ""),
                    new MySqlParameter("@entityType", activity.RelatedEntityType ?? ""),
                    new MySqlParameter("@entityId", activity.RelatedEntityId ?? (object)DBNull.Value)
                };

                _dbProvider.ExecuteNonQuery(query, parameters);
                return (int)_dbProvider.ExecuteScalar("SELECT LAST_INSERT_ID();");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error logging activity: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get recent activities
        /// </summary>
        public List<string> GetRecentActivities(int organizationId, int limit = 10)
        {
            try
            {
                string query = @"
                    SELECT CONCAT(u.full_name, ' ', a.action, ': ', a.description)
                    FROM activity_log a
                    JOIN users u ON a.user_id = u.user_id
                    WHERE a.organization_id = @orgId
                    ORDER BY a.activity_date DESC
                    LIMIT @limit";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@orgId", organizationId),
                    new MySqlParameter("@limit", limit)
                };

                DataTable dt = _dbProvider.ExecuteQuery(query, parameters);
                List<string> activities = new List<string>();

                foreach (DataRow row in dt.Rows)
                {
                    activities.Add(row[0].ToString());
                }

                return activities;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting recent activities: {ex.Message}", ex);
            }
        }
    }
}
