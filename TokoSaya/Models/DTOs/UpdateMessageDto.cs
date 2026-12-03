namespace TokoSaya.Models.DTOs;

// DTO untuk membawa data yang akan diperbarui.
public class UpdateMessageDto
{
    public string Name { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}