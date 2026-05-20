namespace MinhaApi.DTOs.User;

public class CreateUserDto
{
    public string ?Name { get; set; }
    public string ?Email { get; set; }
    public string ?Password { get; set; }
    public decimal ?Saldo { get; set; }
}
