namespace RestaurantIHEC.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Repository pour la gestion des utilisateurs
    /// Pattern Repository pour l'accès aux données Utilisateur
    /// </summary>
    public class UtilisateurRepository : DataAccessBase
    {
        /// <summary>
        /// Crée un nouvel utilisateur
        /// </summary>
        public int Create(Utilisateur utilisateur)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Nom", utilisateur.Nom),
                    new SqlParameter("@Prenom", utilisateur.Prenom),
                    new SqlParameter("@Email", utilisateur.Email),
                    new SqlParameter("@MotDePasse", utilisateur.MotDePasse),
                    new SqlParameter("@Role", utilisateur.Role)
                };

                SqlParameter outputIdParam = new SqlParameter("@UtilisateurId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                parameters.Add(outputIdParam);

                this.ExecuteStoredProcedure("SP_Utilisateur_Creer", parameters);

                if (outputIdParam.Value != DBNull.Value)
                {
                    return (int)outputIdParam.Value;
                }

                return -1;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la création d'utilisateur", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère un utilisateur par ID
        /// </summary>
        public Utilisateur GetById(int id)
        {
            try
            {
                string query = @"SELECT Id, Nom, Prenom, Email, MotDePasse, Role, 
                                      DateCreation, DateModification, EstActif 
                               FROM Utilisateur 
                               WHERE Id = @Id AND EstActif = 1";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", id)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return this.MapRowToUtilisateur(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'utilisateur par ID", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère un utilisateur par email
        /// </summary>
        public Utilisateur GetByEmail(string email)
        {
            try
            {
                string query = @"SELECT Id, Nom, Prenom, Email, MotDePasse, Role, 
                                      DateCreation, DateModification, EstActif 
                               FROM Utilisateur 
                               WHERE Email = @Email AND EstActif = 1";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Email", email)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return this.MapRowToUtilisateur(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'utilisateur par email", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère tous les utilisateurs selon le rôle
        /// </summary>
        public List<Utilisateur> GetByRole(string role)
        {
            try
            {
                string query = @"SELECT Id, Nom, Prenom, Email, MotDePasse, Role, 
                                      DateCreation, DateModification, EstActif 
                               FROM Utilisateur 
                               WHERE Role = @Role AND EstActif = 1
                               ORDER BY Nom, Prenom";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Role", role)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);
                List<Utilisateur> utilisateurs = new List<Utilisateur>();

                foreach (DataRow row in dt.Rows)
                {
                    utilisateurs.Add(this.MapRowToUtilisateur(row));
                }

                return utilisateurs;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des utilisateurs par rôle", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère tous les utilisateurs
        /// </summary>
        public List<Utilisateur> GetAll()
        {
            try
            {
                string query = @"SELECT Id, Nom, Prenom, Email, MotDePasse, Role, 
                                      DateCreation, DateModification, EstActif 
                               FROM Utilisateur 
                               WHERE EstActif = 1
                               ORDER BY Role, Nom, Prenom";

                DataTable dt = this.ExecuteQuery(query);
                List<Utilisateur> utilisateurs = new List<Utilisateur>();

                foreach (DataRow row in dt.Rows)
                {
                    utilisateurs.Add(this.MapRowToUtilisateur(row));
                }

                return utilisateurs;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération de tous les utilisateurs", ex);
                throw;
            }
        }

        /// <summary>
        /// Modifie un utilisateur
        /// </summary>
        public bool Update(Utilisateur utilisateur)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", utilisateur.Id),
                    new SqlParameter("@Nom", utilisateur.Nom),
                    new SqlParameter("@Prenom", utilisateur.Prenom),
                    new SqlParameter("@Email", utilisateur.Email),
                    new SqlParameter("@Role", utilisateur.Role)
                };

                this.ExecuteStoredProcedure("SP_Utilisateur_Modifier", parameters);
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la modification d'utilisateur", ex);
                throw;
            }
        }

        /// <summary>
        /// Supprime (soft delete) un utilisateur
        /// </summary>
        public bool Delete(int id)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", id)
                };

                this.ExecuteStoredProcedure("SP_Utilisateur_Supprimer", parameters);
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la suppression d'utilisateur", ex);
                throw;
            }
        }

        /// <summary>
        /// Convertit une ligne DataTable en objet Utilisateur
        /// </summary>
        private Utilisateur MapRowToUtilisateur(DataRow row)
        {
            return new Utilisateur
            {
                Id = (int)row["Id"],
                Nom = row["Nom"].ToString(),
                Prenom = row["Prenom"].ToString(),
                Email = row["Email"].ToString(),
                MotDePasse = row["MotDePasse"].ToString(),
                Role = row["Role"].ToString(),
                DateCreation = (DateTime)row["DateCreation"],
                DateModification = (DateTime)row["DateModification"],
                EstActif = (bool)row["EstActif"]
            };
        }
    }
}
