using System;
using System.Collections.Generic;
using RestaurantIHEC.Models;
using RestaurantIHEC.Utils;

namespace RestaurantIHEC.BLL
{
    public static class ServiceExtensions
    {
        // AuthenticationService
        public static Utilisateur Authentifier(this AuthenticationService svc, string email, string password)
        {
            if (svc.Login(email, password))
            {
                return AuthenticationService.GetCurrentUser();
            }
            return null;
        }

        // UtilisateurService
        public static UtilisateurResult Creer(this UtilisateurService svc, string prenom, string nom, string email, string password, string role)
        {
            return svc.CreateUtilisateur(nom, prenom, email, password, role);
        }

        public static List<Utilisateur> ObtenirTous(this UtilisateurService svc)
        {
            return svc.GetAll();
        }

        public static List<Utilisateur> ObtenirParRole(this UtilisateurService svc, string role)
        {
            return svc.GetByRole(role);
        }

        public static void Supprimer(this UtilisateurService svc, int id)
        {
            svc.DeleteUtilisateur(id);
        }
        
        // It seems ModifierUtilisateurDialog might pass a Utilisateur object? Let's add an extension just in case.
        public static UtilisateurResult Modifier(this UtilisateurService svc, Utilisateur u)
        {
            return svc.UpdateUtilisateur(u.Id, u.Nom, u.Prenom, u.Email, u.Role);
        }

        // MenuService
        public static MenuResult Creer(this MenuService svc, DateTime date, string plat, string dessert, string boisson, decimal prix, int places = 100)
        {
            return svc.CreateMenu(date, plat, dessert, boisson, prix, places, null);
        }

        public static MenuResult Modifier(this MenuService svc, Menu m)
        {
            return svc.UpdateMenu(m.Id, m.PlatPrincipal, m.Dessert, m.Boisson, m.Prix, m.NombrePlacesTotales, m.Description);
        }

        public static List<Menu> ObtenirMenusActuels(this MenuService svc)
        {
            return svc.GetFutureMenus(30);
        }

        public static List<Menu> ObtenirMenusSemaine(this MenuService svc, DateTime date)
        {
            return svc.GetWeekMenus(date);
        }

        public static void Supprimer(this MenuService svc, int id)
        {
            svc.DeleteMenu(id);
        }

        // ReservationService
        public static ReservationResult Creer(this ReservationService svc, Reservation r)
        {
            return svc.ReserverRepas(r.UtilisateurId, r.MenuId);
        }

        public static ReservationResult Annuler(this ReservationService svc, int reservationId)
        {
            // The UI doesn't provide utilisateurId for cancellation, try using the CurrentUser
            return svc.AnnulerReservation(reservationId, AuthenticationService.GetCurrentUser()?.Id ?? 0);
        }

        public static List<Reservation> ObtenirParUtilisateur(this ReservationService svc, int utilisateurId)
        {
            return svc.GetHistoriqueEtudiant(utilisateurId);
        }
    }
}
