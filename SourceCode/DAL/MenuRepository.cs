namespace RestaurantIHEC.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.SqlClient;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Repository pour la gestion des menus
    /// </summary>
    public class MenuRepository : DataAccessBase
    {
        /// <summary>
        /// Crée un nouveau menu
        /// </summary>
        public int Create(Menu menu)
        {
            try
            {
                string query = @"INSERT INTO Menu (DateMenu, PlatPrincipal, Dessert, Boisson, Prix, 
                                                   NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description)
                               VALUES (@DateMenu, @PlatPrincipal, @Dessert, @Boisson, @Prix, 
                                      @NombrePlacesDisponibles, @NombrePlacesTotales, @EstActif, @Description);
                               SELECT SCOPE_IDENTITY();";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@DateMenu", menu.DateMenu),
                    new SqlParameter("@PlatPrincipal", menu.PlatPrincipal),
                    new SqlParameter("@Dessert", menu.Dessert ?? (object)DBNull.Value),
                    new SqlParameter("@Boisson", menu.Boisson ?? (object)DBNull.Value),
                    new SqlParameter("@Prix", menu.Prix),
                    new SqlParameter("@NombrePlacesDisponibles", menu.NombrePlacesDisponibles),
                    new SqlParameter("@NombrePlacesTotales", menu.NombrePlacesTotales),
                    new SqlParameter("@EstActif", menu.EstActif),
                    new SqlParameter("@Description", menu.Description ?? (object)DBNull.Value)
                };

                object result = this.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : -1;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la création d'un menu", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère un menu par ID
        /// </summary>
        public Menu GetById(int id)
        {
            try
            {
                string query = @"SELECT Id, DateMenu, PlatPrincipal, Dessert, Boisson, Prix, 
                                      NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description,
                                      DateCreation, DateModification
                               FROM Menu 
                               WHERE Id = @Id AND EstActif = 1";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", id)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return this.MapRowToMenu(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'un menu par ID", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère un menu par sa date
        /// </summary>
        public Menu GetByDate(DateTime date)
        {
            try
            {
                string query = @"SELECT Id, DateMenu, PlatPrincipal, Dessert, Boisson, Prix, 
                                      NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description,
                                      DateCreation, DateModification
                               FROM Menu 
                               WHERE CAST(DateMenu AS DATE) = @DateMenu AND EstActif = 1";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@DateMenu", date.Date)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    return this.MapRowToMenu(dt.Rows[0]);
                }

                return null;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération d'un menu par date", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère tous les menus de la semaine
        /// </summary>
        public List<Menu> GetWeekMenus(DateTime dateDebut = default)
        {
            try
            {
                if (dateDebut == default)
                    dateDebut = DateTime.Now;

                DateTime dateFin = dateDebut.AddDays(6);

                string query = @"SELECT Id, DateMenu, PlatPrincipal, Dessert, Boisson, Prix, 
                                      NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description,
                                      DateCreation, DateModification
                               FROM Menu 
                               WHERE DateMenu BETWEEN @DateDebut AND @DateFin AND EstActif = 1
                               ORDER BY DateMenu";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@DateDebut", dateDebut.Date),
                    new SqlParameter("@DateFin", dateFin.Date)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);
                List<Menu> menus = new List<Menu>();

                foreach (DataRow row in dt.Rows)
                {
                    menus.Add(this.MapRowToMenu(row));
                }

                return menus;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des menus de la semaine", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère tous les menus futurs
        /// </summary>
        public List<Menu> GetFutureMenus(int nombreJours = 30)
        {
            try
            {
                DateTime dateDebut = DateTime.Now;
                DateTime dateFin = dateDebut.AddDays(nombreJours);

                string query = @"SELECT Id, DateMenu, PlatPrincipal, Dessert, Boisson, Prix, 
                                      NombrePlacesDisponibles, NombrePlacesTotales, EstActif, Description,
                                      DateCreation, DateModification
                               FROM Menu 
                               WHERE DateMenu BETWEEN @DateDebut AND @DateFin AND EstActif = 1
                               ORDER BY DateMenu";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@DateDebut", dateDebut.Date),
                    new SqlParameter("@DateFin", dateFin.Date)
                };

                DataTable dt = this.ExecuteQuery(query, parameters);
                List<Menu> menus = new List<Menu>();

                foreach (DataRow row in dt.Rows)
                {
                    menus.Add(this.MapRowToMenu(row));
                }

                return menus;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des menus futurs", ex);
                throw;
            }
        }

        /// <summary>
        /// Modifie un menu
        /// </summary>
        public bool Update(Menu menu)
        {
            try
            {
                string query = @"UPDATE Menu 
                               SET DateMenu = @DateMenu, 
                                   PlatPrincipal = @PlatPrincipal,
                                   Dessert = @Dessert,
                                   Boisson = @Boisson,
                                   Prix = @Prix,
                                   NombrePlacesTotales = @NombrePlacesTotales,
                                   EstActif = @EstActif,
                                   Description = @Description,
                                   DateModification = GETDATE()
                               WHERE Id = @Id";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", menu.Id),
                    new SqlParameter("@DateMenu", menu.DateMenu),
                    new SqlParameter("@PlatPrincipal", menu.PlatPrincipal),
                    new SqlParameter("@Dessert", menu.Dessert ?? (object)DBNull.Value),
                    new SqlParameter("@Boisson", menu.Boisson ?? (object)DBNull.Value),
                    new SqlParameter("@Prix", menu.Prix),
                    new SqlParameter("@NombrePlacesTotales", menu.NombrePlacesTotales),
                    new SqlParameter("@EstActif", menu.EstActif),
                    new SqlParameter("@Description", menu.Description ?? (object)DBNull.Value)
                };

                this.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la modification d'un menu", ex);
                throw;
            }
        }

        /// <summary>
        /// Supprime (soft delete) un menu
        /// </summary>
        public bool Delete(int id)
        {
            try
            {
                string query = @"UPDATE Menu 
                               SET EstActif = 0, DateModification = GETDATE()
                               WHERE Id = @Id";

                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    new SqlParameter("@Id", id)
                };

                this.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la suppression d'un menu", ex);
                throw;
            }
        }

        /// <summary>
        /// Convertit une ligne DataTable en objet Menu
        /// </summary>
        private Menu MapRowToMenu(DataRow row)
        {
            return new Menu
            {
                Id = (int)row["Id"],
                DateMenu = (DateTime)row["DateMenu"],
                PlatPrincipal = row["PlatPrincipal"].ToString(),
                Dessert = row["Dessert"] != DBNull.Value ? row["Dessert"].ToString() : null,
                Boisson = row["Boisson"] != DBNull.Value ? row["Boisson"].ToString() : null,
                Prix = (decimal)row["Prix"],
                NombrePlacesDisponibles = (int)row["NombrePlacesDisponibles"],
                NombrePlacesTotales = (int)row["NombrePlacesTotales"],
                EstActif = (bool)row["EstActif"],
                Description = row["Description"] != DBNull.Value ? row["Description"].ToString() : null,
                DateCreation = (DateTime)row["DateCreation"],
                DateModification = (DateTime)row["DateModification"]
            };
        }
    }
}
