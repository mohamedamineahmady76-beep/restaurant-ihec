namespace RestaurantIHEC.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Repository pour la gestion des réservations
    /// </summary>
    public class ReservationRepository : DataAccessBase
    {
        /// <summary>
        /// Crée une réservation via la procédure stockée
        /// </summary>
        public int Create(int utilisateurId, int menuId)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UtilisateurId", utilisateurId),
                    new SqlParameter("@MenuId", menuId),
                    new SqlParameter("@ReservationId", SqlDbType.Int) 
                    { 
                        Direction = ParameterDirection.Output 
                    }
                };

                this.ExecuteStoredProcedure("SP_Reservation_Creer", parameters);

                if (parameters[2].Value == DBNull.Value)
                {
                    throw new Exception("La réservation n'a pas pu être validée. " +
                        "Veuillez vérifier que vous n'avez pas déjà réservé ce jour " +
                        "ou qu'il reste suffisamment de places disponibles.");
                }

                return (int)parameters[2].Value;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la création d'une réservation", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère une réservation par ID
        /// </summary>
        public Reservation GetById(int id)
        {
            try
            {
                string query = @"SELECT r.Id, r.UtilisateurId, r.MenuId, r.DateReservation, r.Statut,
                                       r.DateAnnulation, r.Commentaire, r.DateCreation, r.DateModification
                                FROM Reservation r
                                WHERE r.Id = @Id";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", id)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return this.MapRowToReservation(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'une réservation par ID", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère toutes les réservations d'un utilisateur
        /// </summary>
        public List<Reservation> GetByUtilisateur(int utilisateurId, string statut = null)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@UtilisateurId", utilisateurId)
                };

                if (!string.IsNullOrEmpty(statut))
                    parameters.Add(new SqlParameter("@Statut", statut));

                DataTable dt = this.ExecuteStoredProcedureQuery("SP_Util_ObtenirReservationsUtilisateur", parameters);
                List<Reservation> reservations = new List<Reservation>();

                foreach (DataRow row in dt.Rows)
                {
                    reservations.Add(this.MapRowToReservation(row));
                }

                return reservations;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des réservations d'un utilisateur", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère toutes les réservations pour un menu
        /// </summary>
        public List<Reservation> GetByMenu(int menuId)
        {
            try
            {
                string query = @"SELECT r.Id, r.UtilisateurId, r.MenuId, r.DateReservation, r.Statut,
                                       r.DateAnnulation, r.Commentaire, r.DateCreation, r.DateModification
                                FROM Reservation r
                                WHERE r.MenuId = @MenuId AND r.Statut = 'Confirmee'
                                ORDER BY r.DateReservation";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@MenuId", menuId)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);
                List<Reservation> reservations = new List<Reservation>();

                foreach (DataRow row in dt.Rows)
                {
                    reservations.Add(this.MapRowToReservation(row));
                }

                return reservations;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des réservations pour un menu", ex);
                throw;
            }
        }

        /// <summary>
        /// Énumère toutes les réservations confirmées du jour
        /// </summary>
        public List<Reservation> GetDayReservations(DateTime date)
        {
            try
            {
                string query = @"SELECT r.Id, r.UtilisateurId, r.MenuId, r.DateReservation, r.Statut,
                                       r.DateAnnulation, r.Commentaire, r.DateCreation, r.DateModification,
                                       u.Nom, u.Prenom, u.Email
                                FROM Reservation r
                                INNER JOIN Menu m ON r.MenuId = m.Id
                                INNER JOIN Utilisateur u ON r.UtilisateurId = u.Id
                                WHERE CAST(m.DateMenu AS DATE) = @Date AND r.Statut = 'Confirmee'
                                ORDER BY r.DateReservation";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Date", date.Date)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);
                List<Reservation> reservations = new List<Reservation>();

                foreach (DataRow row in dt.Rows)
                {
                    reservations.Add(this.MapRowToReservation(row));
                }

                return reservations;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des réservations du jour", ex);
                throw;
            }
        }

        /// <summary>
        /// Annule une réservation
        /// </summary>
        public bool Cancel(int reservationId, int utilisateurId)
        {
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@ReservationId", reservationId),
                    new SqlParameter("@UtilisateurId", utilisateurId)
                };

                this.ExecuteStoredProcedure("SP_Reservation_Annuler", parameters);
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de l'annulation d'une réservation", ex);
                throw;
            }
        }

        /// <summary>
        /// Convertit une ligne DataTable en objet Reservation
        /// </summary>
        private Reservation MapRowToReservation(DataRow row)
        {
            return new Reservation
            {
                Id = row.Table.Columns.Contains("Id") ? (int)row["Id"] : 0,
                UtilisateurId = row.Table.Columns.Contains("UtilisateurId") && row["UtilisateurId"] != DBNull.Value ? (int)row["UtilisateurId"] : 0,
                MenuId = row.Table.Columns.Contains("MenuId") ? (int)row["MenuId"] : 0,
                DateReservation = row.Table.Columns.Contains("DateReservation") && row["DateReservation"] != DBNull.Value ? (DateTime)row["DateReservation"] : DateTime.MinValue,
                Statut = row.Table.Columns.Contains("Statut") ? row["Statut"].ToString() : null,
                DateAnnulation = row.Table.Columns.Contains("DateAnnulation") && row["DateAnnulation"] != DBNull.Value ? (DateTime?)row["DateAnnulation"] : null,
                Commentaire = row.Table.Columns.Contains("Commentaire") && row["Commentaire"] != DBNull.Value ? row["Commentaire"].ToString() : null,
                DateCreation = row.Table.Columns.Contains("DateCreation") && row["DateCreation"] != DBNull.Value ? (DateTime)row["DateCreation"] : DateTime.MinValue,
                DateModification = row.Table.Columns.Contains("DateModification") && row["DateModification"] != DBNull.Value ? (DateTime)row["DateModification"] : DateTime.MinValue,
                
                // Peuplement de l'objet Menu si les colonnes sont présentes (cas des jointures)
                Menu = row.Table.Columns.Contains("DateMenu") ? new Menu
                {
                    Id = row.Table.Columns.Contains("MenuId") ? (int)row["MenuId"] : 0,
                    DateMenu = (DateTime)row["DateMenu"],
                    PlatPrincipal = row.Table.Columns.Contains("PlatPrincipal") ? row["PlatPrincipal"].ToString() : null,
                    Dessert = row.Table.Columns.Contains("Dessert") ? row["Dessert"].ToString() : null,
                    Prix = row.Table.Columns.Contains("Prix") ? (decimal)row["Prix"] : 0
                } : null,

                // Peuplement de l'objet Utilisateur si les colonnes sont présentes
                Utilisateur = row.Table.Columns.Contains("Nom") ? new Utilisateur
                {
                    Id = row.Table.Columns.Contains("UtilisateurId") ? (int)row["UtilisateurId"] : 0,
                    Nom = row["Nom"].ToString(),
                    Prenom = row["Prenom"].ToString(),
                    Email = row["Email"].ToString()
                } : null
            };
        }
    }
}
