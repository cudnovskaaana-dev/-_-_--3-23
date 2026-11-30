namespace backend.Models;
public sealed class AppUser { public int Id { get; set; } public string Login { get; set; } = ""; public string Role { get; set; } = "Dispatcher"; public string PasswordHash { get; set; } = ""; }
