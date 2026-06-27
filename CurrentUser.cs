namespace CyberClub
{
    // Статический класс — хранит данные того, кто сейчас залогинился.
    // Статический = нам не нужно создавать объект через "new", 
    // мы обращаемся напрямую: CurrentUser.Login, CurrentUser.Role и т.д.
    public static class CurrentUser
    {
        public static int UserID { get; set; }
        public static string Login { get; set; } = "";
        public static string FullName { get; set; } = "";
        public static string Phone { get; set; } = "";
        public static string Email { get; set; } = "";
        public static string Role { get; set; } = "User";

        // Очищаем данные при выходе из аккаунта
        public static void Clear()
        {
            UserID = 0; Login = ""; FullName = "";
            Phone = ""; Email = ""; Role = "User";
        }
    }
}
