namespace RestaurantIHEC.BLL
{
    using System;
    using System.Collections.Generic;
    using RestaurantIHEC.DAL;
    using RestaurantIHEC.Models;
    using RestaurantIHEC.Utils;

    /// <summary>
    /// Service de gestion des menus
    /// </summary>
    public class MenuService
    {
        private readonly MenuRepository menuRepository;

        public MenuService()
        {
            this.menuRepository = new MenuRepository();
        }

        /// <summary>
        /// Crée un nouveau menu
        /// </summary>
        public MenuResult CreateMenu(DateTime dateMenu, string platPrincipal, string dessert, string boisson, 
                                      decimal prix, int nombrePlaces = 100, string description = null)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(platPrincipal))
                    return new MenuResult { Success = false, Message = "Le plat principal est obligatoire" };

                if (prix <= 0)
                    return new MenuResult { Success = false, Message = "Le prix doit être positif" };

                if (nombrePlaces <= 0)
                    return new MenuResult { Success = false, Message = "Le nombre de places doit être positif" };

                // Vérifier que la date n'existe pas
                Menu existant = this.menuRepository.GetByDate(dateMenu);
                if (existant != null)
                    return new MenuResult { Success = false, Message = "Un menu existe déjà pour cette date" };

                Menu menu = new Menu
                {
                    DateMenu = dateMenu,
                    PlatPrincipal = platPrincipal,
                    Dessert = dessert,
                    Boisson = boisson,
                    Prix = prix,
                    NombrePlacesDisponibles = nombrePlaces,
                    NombrePlacesTotales = nombrePlaces,
                    EstActif = true,
                    Description = description,
                    DateCreation = DateTime.Now,
                    DateModification = DateTime.Now
                };

                int id = this.menuRepository.Create(menu);

                if (id > 0)
                {
                    LoggerHelper.Log($"Menu créé - {menu.DateMenu:dd/MM/yyyy} - {platPrincipal}");
                    return new MenuResult { Success = true, Message = "Menu créé avec succès", MenuId = id };
                }

                return new MenuResult { Success = false, Message = "Erreur lors de la création du menu" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la création du menu", ex);
                return new MenuResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Récupère un menu par ID
        /// </summary>
        public Menu GetMenu(int id)
        {
            try
            {
                return this.menuRepository.GetById(id);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération du menu", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère les menus de la semaine
        /// </summary>
        public List<Menu> GetWeekMenus(DateTime dateDebut = default)
        {
            try
            {
                return this.menuRepository.GetWeekMenus(dateDebut);
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la récupération des menus de la semaine", ex);
                throw;
            }
        }

        /// <summary>
        /// Récupère les menus futurs
        /// </summary>
        public List<Menu> GetFutureMenus(int nombreJours = 30)
        {
            try
            {
                return this.menuRepository.GetFutureMenus(nombreJours);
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
        public MenuResult UpdateMenu(int id, string platPrincipal, string dessert, string boisson, 
                                      decimal prix, int nombrePlaces, string description = null)
        {
            try
            {
                Menu menu = this.menuRepository.GetById(id);
                if (menu == null)
                    return new MenuResult { Success = false, Message = "Menu non trouvé" };

                menu.PlatPrincipal = platPrincipal;
                menu.Dessert = dessert;
                menu.Boisson = boisson;
                menu.Prix = prix;
                menu.NombrePlacesTotales = nombrePlaces;
                menu.Description = description;
                menu.DateModification = DateTime.Now;

                this.menuRepository.Update(menu);
                LoggerHelper.Log($"Menu modifié - {menu.DateMenu:dd/MM/yyyy}");
                return new MenuResult { Success = true, Message = "Menu modifié" };
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la modification du menu", ex);
                return new MenuResult { Success = false, Message = ex.Message };
            }
        }

        /// <summary>
        /// Supprime (soft delete) un menu
        /// </summary>
        public bool DeleteMenu(int id)
        {
            try
            {
                this.menuRepository.Delete(id);
                LoggerHelper.Log($"Menu supprimé (ID: {id})");
                return true;
            }
            catch (Exception ex)
            {
                LoggerHelper.LogError("Erreur lors de la suppression du menu", ex);
                return false;
            }
        }
    }

    /// <summary>
    /// Classe de résultat pour les opérations sur menus
    /// </summary>
    public class MenuResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int MenuId { get; set; }
    }
}
