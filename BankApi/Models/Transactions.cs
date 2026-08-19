using System.Text.Json.Serialization; // <-- Не забудь заимпортировать

namespace BankApi.Models;

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow.AddHours(3);

    [JsonIgnore]
    public Account? Account { get; set; }
}
