namespace UniversalNotes.ViewModels
{
    public class UserViewModel
    {
        public string Login { get; set; } // логин пользователя
        public string Password { get; set; } // пароль пользователя
        public string Keyword { get; set; } // ключевое слово для восстановления пароля
    }
}