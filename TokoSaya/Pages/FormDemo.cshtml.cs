using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TokoSaya.Models;
using TokoSaya.Models.DTOs;
using TokoSaya.Services;

namespace TokoSaya.Pages;

// Fungsi dari Class FormDemoModel: Menangani request GET/POST, binding, validasi, dan alur halaman.

// ============================================================
// PAGE MODEL
// Menangani HTTP GET, POST, Model Binding, dan Validation.
// ============================================================
public class FormDemoModel : PageModel
{
    // FIELD / DEPENDENCY
    // Service yang akan memproses DTO.
    private readonly MessageService _messageService;

    // ========================================================
    // BIND PROPERTY
    // Menerima seluruh data dari MessageFormModel.
    // ========================================================
    [BindProperty]
    public MessageFormModel Input { get; set; } = new MessageFormModel();

    // Sebelumnya mempunyai dua property Name dan Message, sekarang diganti menjadi satu property Input yang menampung seluruh data dari MessageFormModel.
    // Kita membuat object MessageFormModel dan menyimpannya dalam property bernama Input.

    // PROPERTY
    // Menyimpan HTTP Method yang sedang diproses.
    public string RequestMethod { get; private set; } = string.Empty;

    // PROPERTY
    // Menyimpan hasil pemrosesan form.
    public string Result { get; private set; } = string.Empty;

    // Menampung informasi setelah proses penyimpanan.
    // public string? ResultMessage { get; set; }
    [TempData]
    public string? ResultMessage { get; set; }

    // TempData adalah mekanisme ASP.NET Core untuk menyimpan data sementara agar bisa dibaca pada request berikutnya, misalnya setelah redirect.

    // Menampung kumpulan pesan yang diambil dari database.
    public List<Message> Messages { get; set; } = new();

    /*
    Mengapa menggunakan List<Message>?
    Karena hasil dari GetMessagesAsync() adalah kumpulan data Message, bukan hanya satu objek Message.
    Property ini menjadi tempat menyimpan hasil query sebelum dikirim ke halaman Razor.
    */

    // CONSTRUCTOR INJECTION
    public FormDemoModel(MessageService messageService)
    {
        _messageService = messageService;
    }

    // ========================================================
    // HANDLER: HTTP GET
    // Membuka halaman sekaligus mengambil data dari database.
    // ========================================================
    // public void OnGet()
    // {
    //     RequestMethod = HttpContext.Request.Method;
    // }

    public async Task OnGetAsync()
    {
        // Mengambil HTTP method yang sedang diproses.
        RequestMethod = HttpContext.Request.Method;

        // Mengambil seluruh pesan melalui MessageService.
        Messages = await _messageService.GetMessagesAsync();
    }

    /*
    Sebelumnya OnGet() hanya mengatur informasi HTTP Method.
    Sekarang OnGetAsync() juga meminta MessageService mengambil data dari database.
    */

    // ========================================================
    // HANDLER: HTTP POST
    // Dijalankan ketika pengguna mengirim form.
    // ========================================================
    // public void OnPost()
    // {
    //     RequestMethod = HttpContext.Request.Method;

    //     // Memeriksa seluruh aturan validasi property.
    //     if (!ModelState.IsValid)
    //     {
    //         return;
    //     }
    //     // ModelState adalah objek yang menyimpan informasi hasil model binding dan validasi.
    //     // Sedangkan:
    //     //      'ModelState.IsValid'
    //     // menghasilkan nilai boolean:
    //     // - true: tidak ada kesalahan validasi yang tercatat.
    //     // - false: terdapat kesalahan model binding atau validasi.
    //     // Tanda ! berarti negasi atau kebalikan.
    //     // dibaca: Jika ModelState tidak valid, hentikan pemrosesan berikutnya.

    //     // Membuat DTO berdasarkan data form.
    //     var dto = new CreateMessageDto { Name = Input.Name, Message = Input.Message };

    //     // Mengirim DTO kepada MessageService.
    //     Result = _messageService.CreateMessage(dto);

    //     // Sebelumnya, kita membuat hasil pemrosesan langsung di PageModel:
    //     // // Jika semua validasi lolos, proses data.
    //     // Result = $"Data diterima: Nama = {Input.Name}; Pesan = {Input.Message}";

    //     /*
    //         Sekarang, kita mengubahnya menjadi tiga tahap.
    //         1. Membuat DTO berdasarkan data form.
    //         2. Mengirim DTO kepada MessageService.
    //         3. MessageService memproses DTO dan mengembalikan hasilnya.
    //     */
    // }

    // ============================================================
    // ON POST ASYNC
    // Menerima form dan menyimpan data ke database.
    // ============================================================

    // ============================================================
    // HANDLER: HTTP POST
    // Menyimpan pesan baru dan memperbarui daftar pesan.
    // ============================================================

    public async Task<IActionResult> OnPostAsync()
    {
        // Mengambil HTTP method yang sedang diproses.
        RequestMethod = HttpContext.Request.Method;

        // 1. Memeriksa validasi data form.
        if (!ModelState.IsValid)
        {
            // Mengambil ulang daftar pesan agar tetap tampil.
            Messages = await _messageService.GetMessagesAsync();

            return Page();
        }

        // 2. Memindahkan data Form Model ke DTO.
        var dto = new CreateMessageDto { Name = Input.Name, Message = Input.Message };

        // 3. Menyimpan data ke database.
        int savedId = await _messageService.SaveMessageAsync(dto);

        // 4. Menampilkan informasi hasil penyimpanan.
        ResultMessage = $"Pesan berhasil disimpan! ID: {savedId}";

        // 5. Mengambil ulang data setelah proses Insert.
        Messages = await _messageService.GetMessagesAsync();

        // 6. Menampilkan kembali halaman.
        return Page();
    }

    // ============================================================
    // HANDLER: HTTP POST DELETE
    // Menghapus pesan berdasarkan ID.
    // ============================================================

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        // 1. Memanggil MessageService untuk menghapus pesan.
        bool deleted = await _messageService.DeleteMessageAsync(id);

        // 2. Menyiapkan notifikasi berdasarkan hasil penghapusan.
        if (deleted)
        {
            ResultMessage = $"Pesan ID {id} berhasil dihapus.";
        }
        else
        {
            ResultMessage = $"Pesan ID {id} tidak ditemukan.";
        }

        // 3. Kembali ke halaman FormDemo.
        // Halaman akan menjalankan GET dan mengambil ulang daftar pesan.
        return RedirectToPage();
    }
}
