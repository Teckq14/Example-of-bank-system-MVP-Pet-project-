using System.Text.Json.Serialization;

namespace BankApi.Models;

public class Account
{
    public int Id { get; set; }
    public string Owner { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow.AddHours(3);

    [JsonIgnore] // Чтобы Swagger не просил передавать транзакции при создании счета
    public List<Transaction> Transactions { get; set; } = new();
}
