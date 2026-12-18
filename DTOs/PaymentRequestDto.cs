namespace TradeScout.API.DTOs;

public class PaymentRequestDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string SelectedSlot { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? Occupation { get; set; }
}