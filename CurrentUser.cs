namespace CyberClubV2
{
    // Статический класс для хранения данных текущего пользователя.
    // Заполняется при входе в LoginForm, очищается при выходе.
    // Доступен из любого места программы без создания объекта.
    public static class CurrentUser
    {
        public static int    UserID   { get; set; }
        public static string Login    { get; set; } = "";
        public static string FullName { get; set; } = "";
        public static string Phone    { get; set; } = "";
        public static string Email    { get; set; } = "";
        public static string Role     { get; set; } = "User";

        // Вычисляемое свойство — true если пользователь администратор
        public static bool IsAdmin => Role == "Admin";

        // Сбрасывает все данные при выходе из аккаунта
        public static void Clear()
        {
            UserID   = 0;
            Login    = "";
            FullName = "";
            Phone    = "";
            Email    = "";
            Role     = "User";
        }
    }
}
