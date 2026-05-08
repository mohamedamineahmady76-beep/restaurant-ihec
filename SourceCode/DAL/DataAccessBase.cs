namespace RestaurantIHEC.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Classe de base pour l'accès aux données (Data Access Layer)
    /// Gère la connexion à la base de données
    /// </summary>
    public abstract class DataAccessBase
    {
        /// <summary>
        /// Chaîne de connexion à la base de données
        /// </summary>
        protected string ConnectionString { get; private set; }

        public DataAccessBase()
        {
            this.ConnectionString = ConfigurationHelper.GetConnectionString();
        }

        /// <summary>
        /// Crée une nouvelle connexion SQL
        /// </summary>
        protected SqlConnection GetConnection()
        {
            return new SqlConnection(this.ConnectionString);
        }

        /// <summary>
        /// Exécute une commande SQL et retourne le nombre de lignes affectées
        /// </summary>
        protected int ExecuteNonQuery(string commandText, List<SqlParameter> parameters = null)
        {
            try
            {
                using (SqlConnection conn = this.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(commandText, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters.ToArray());

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur ExecuteNonQuery", ex);
                throw;
            }
        }

        /// <summary>
        /// Exécute une procédure stockée
        /// </summary>
        protected int ExecuteStoredProcedure(string procedureName, List<SqlParameter> parameters = null)
        {
            try
            {
                using (SqlConnection conn = this.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters.ToArray());

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur ExecuteStoredProcedure", ex);
                throw;
            }
        }

        /// <summary>
        /// Exécute une requête et retourne un DataTable
        /// </summary>
        protected DataTable ExecuteQuery(string commandText, List<SqlParameter> parameters = null)
        {
            try
            {
                DataTable dt = new DataTable();
                
                using (SqlConnection conn = this.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(commandText, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters.ToArray());

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }

                return dt;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur ExecuteQuery", ex);
                throw;
            }
        }

        /// <summary>
        /// Exécute une procédure stockée et retourne un DataTable
        /// </summary>
        protected DataTable ExecuteStoredProcedureQuery(string procedureName, List<SqlParameter> parameters = null)
        {
            try
            {
                DataTable dt = new DataTable();
                
                using (SqlConnection conn = this.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters.ToArray());

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }

                return dt;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur ExecuteStoredProcedureQuery", ex);
                throw;
            }
        }

        /// <summary>
        /// Exécute une requête scalaire (retourne un seul résultat)
        /// </summary>
        protected object ExecuteScalar(string commandText, List<SqlParameter> parameters = null)
        {
            try
            {
                using (SqlConnection conn = this.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(commandText, conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters.ToArray());

                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur ExecuteScalar", ex);
                throw;
            }
        }

        /// <summary>
        /// Teste la connexion à la base de données
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = this.GetConnection())
                {
                    conn.Open();
                    LoggerHelper.Log("Connexion à la base de données réussie");
                    return true;
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur de connexion à la base de données", ex);
                return false;
            }
        }
    }
}
