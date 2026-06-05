namespace Pharmacy_Management_System.BL
{
    public static class LoginSession
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentUserRole { get; set; }
        
        public static bool IsAdmin() => CurrentUserRole == "Admin";
        
        public static void Logout() => CurrentUserId = 0;
    }
}
