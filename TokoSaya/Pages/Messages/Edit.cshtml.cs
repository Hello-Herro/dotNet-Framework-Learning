using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TokoSaya.Models;
using TokoSaya.Models.DTOs;
using TokoSaya.Services;

namespace TokoSaya.Pages.Messages;

// ============================================================
// PAGE MODEL: EDIT MESSAGE
// Menangani proses mengambil dan memperbarui pesan.
// ============================================================

public class EditModel : PageModel
{
    // Service yang bertanggung jawab mengakses data pesan.
    private readonly MessageService _messageService;

    // Menampung data yang akan ditampilkan atau diedit.
    [BindProperty]
    public MessageFormModel Input { get; set; } = new();

    // Menyimpan ID pesan yang sedang diedit.
    public int MessageId { get; private set; }

    // Constructor Injection.
    public EditModel(MessageService messageService)
    {
        _messageService = messageService;
    }

    // ========================================================
    // HTTP GET
    // Mengambil data lama berdasarkan ID.
    // ========================================================

    public async Task<IActionResult> OnGetAsync(int id) // OnGetAsync(int id) => Mengambil data lama untuk ditampilkan pada form Edit
    {
        MessageId = id;

        // Mencari pesan berdasarkan ID.
        var message = await _messageService.GetMessageByIdAsync(id);

        // Jika pesan tidak ditemukan, tampilkan halaman 404.
        if (message is null)
        {
            return NotFound();
        }

        // Memindahkan data Entity ke Form Model.
        Input = new MessageFormModel
        {
            Name = message.Name,
            Message = message.MessageText
        };

        return Page();
    }

    // ========================================================
    // HTTP POST
    // Menyimpan perubahan pesan.
    // ========================================================

    public async Task<IActionResult> OnPostAsync(int id) // OnPostAsync(int id) => Menerima perubahan dan menyimpannya ke database
    {
        MessageId = id;

        // Memeriksa validasi input.
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Memindahkan data form ke DTO Update.
        var dto = new UpdateMessageDto
        {
            Name = Input.Name,
            Message = Input.Message
        };

        // Memanggil service untuk memperbarui pesan.
        bool updated = await _messageService.UpdateMessageAsync(id, dto);

        // Jika data tidak ditemukan, tampilkan 404.
        if (!updated)
        {
            return NotFound();
        }

        // Menyiapkan pesan keberhasilan untuk halaman daftar.
        TempData["ResultMessage"] = $"Pesan ID {id} berhasil diperbarui.";

        // Kembali ke halaman daftar pesan.
        return RedirectToPage("/FormDemo");
    }
}