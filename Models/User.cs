namespace UniversalNotes.Models
{
    public class User
    {
        public int Id { get; set; } // id пользователя
        public string Login { get; set; } // логин пользователя
        public string Password { get; set; } // пароль пользователя
        public string Keyword { get; set; } // ключевое слово для восстановления пароля
    }
}