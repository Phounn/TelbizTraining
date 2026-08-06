namespace Shared.Entities
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Type { get; set; } = default!;
        public string Username { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? Bio { get; set; }

        public string? AvatarUrl { get; set; }

        public UserRole Role { get; set; } = UserRole.Reader;

        public bool IsActive { get; set; } = true;

        public decimal CreatedAt { get; set; } 

        public decimal UpdatedAt { get; set; } 

    }

    public enum UserRole
    {
        Reader = 0,
        Author = 1,
        Admin = 2
    }
}
