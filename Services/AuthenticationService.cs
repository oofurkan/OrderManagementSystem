namespace OrderManagementSystem.Services
{
    public class AuthenticationService
    {
        public static bool IsLoggedIn(HttpContext context)
        {
            return context.Session.GetString("IsLoggedIn") == "true";
        }

        public static string? GetCurrentUser(HttpContext context)
        {
            return context.Session.GetString("Username");
        }

        public static void SetLogin(HttpContext context, string username)
        {
            context.Session.SetString("IsLoggedIn", "true");
            context.Session.SetString("Username", username);
        }

        public static void Logout(HttpContext context)
        {
            context.Session.Clear();
        }
    }
}
