using Microsoft.EntityFrameworkCore;
using TokoSaya.Data;
using TokoSaya.Models;
using TokoSaya.Models.DTOs;

namespace TokoSaya.Services;

// ============================================================
// SERVICE
// Bertanggung jawab memproses data pesan yang diterima.
// ============================================================
public class MessageService
{
    // METHOD
    // Menerima DTO dan menghasilkan informasi hasil pemrosesan.
    public string CreateMessage(CreateMessageDto dto)
    {
        return $"Data diterima: Nama = {dto.Name}; Pesan = {dto.Message}";
    }

    /*
        'public string CreateMessage(CreateMessageDto dto)'
    Artinya, MessageService menerima sebuah object bertipe CreateMessageDto.
    Service tidak perlu mengetahui apakah data tersebut berasal dari Razor Page, API, atau bagian aplikasi lainnya.
    Itulah salah satu manfaat DTO.
    Untuk sekarang, method ini baru menghasilkan string sebagai simulasi pemrosesan. Belum ada database atau penyimpanan permanen.
    */

    // Menyimpan referensi DbContext agar service
    // dapat berinteraksi dengan database.
    private readonly TokoSayaDbContext _context;

    // Constructor Injection.
    // ASP.NET Core menyediakan TokoSayaDbContext
    // melalui Dependency Injection.
    public MessageService(TokoSayaDbContext context)
    {
        _context = context;
    }

    // ============================================================
    // CREATE MESSAGE
    // Menyimpan pesan baru ke database.
    // ============================================================

    public async Task<int> SaveMessageAsync(CreateMessageDto dto)
    {
        // 1. Mengubah DTO menjadi Entity Message.
        var message = new Message
        {
            Name = dto.Name,
            MessageText = dto.Message,
            CreatedAt = DateTime.UtcNow,
        };

        // 2. Menambahkan Entity ke DbSet Messages.
        // Pada tahap ini, data belum dikirim ke database.
        _context.Messages.Add(message);
        /*
        Artinya, Entity message dimasukkan ke dalam pengelolaan DbSet Messages dan ditandai sebagai data baru (Added) oleh EF Core.
        Pada tahap ini, SQL Server belum menerima perintah INSERT.
        */

        // 3. Memerintahkan EF Core menyimpan perubahan
        // ke SQL Server menggunakan perintah INSERT.
        await _context.SaveChangesAsync();
        // Di sinilah EF Core mengirim perubahan ke database.

        // 4. Mengembalikan ID yang dihasilkan oleh SQL Server.
        return message.Id;
        /*
        Kolom Id pada tabel kita menggunakan IDENTITY, sehingga SQL Server menghasilkan ID secara otomatis.
        Setelah penyimpanan berhasil, EF Core memperbarui nilai message.Id dengan ID yang dihasilkan tersebut.
        */
    }

    // ============================================================
    // READ MESSAGE
    // Mengambil seluruh pesan dari database.
    // ============================================================

    public async Task<List<Message>> GetMessagesAsync()
    {
        return await _context
            .Messages.AsNoTracking()
            .OrderByDescending(message => message.Id)
            .ToListAsync();
    }

    /*
        'public async Task<List<Message>> GetMessagesAsync()'
    Artinya method ini akan mengembalikan sekumpulan data Message setelah proses asynchronous selesai.
    - Task = operasi asynchronous.
    - List<Message> = kumpulan objek bertipe Entity Message.
    - GetMessagesAsync() = nama method untuk mengambil data.

        '.AsNoTracking()'
    Memberi tahu EF Core bahwa data yang diambil hanya akan dibaca, bukan diubah dan disimpan kembali.
    Mengapa digunakan?
    Ketika mengambil data untuk ditampilkan di halaman, kita tidak membutuhkan EF Core melacak perubahan setiap Entity. Ini dapat mengurangi pekerjaan yang dilakukan EF Core.

        '.OrderByDescending(message => message.Id)'
    Mengurutkan data berdasarkan ID dari terbesar ke terkecil.

        '.ToListAsync();'
    Menjalankan query ke database dan mengambil hasilnya sebagai List<Message>.
    Berbeda dengan Add() yang menandai data baru untuk disimpan, ToListAsync() menjalankan query SELECT untuk membaca data.
    */

    // ============================================================
    // GET MESSAGE BY ID
    // Mengambil satu pesan berdasarkan primary key (Id).
    // ============================================================

    public async Task<Message?> GetMessageByIdAsync(int id)
    {
        return await _context.Messages.FindAsync(id);
    }

    /*
    Penjelasan:
    - int id: ID pesan yang ingin dicari.
    - FindAsync(id): mencari Entity berdasarkan primary key.
    - Message?: hasilnya berupa Entity Message, atau null apabila data tidak ditemukan.
    - await: menunggu proses pencarian selesai.
    */

    // ============================================================
    // UPDATE MESSAGE
    // Memperbarui data pesan yang sudah tersimpan.
    // ============================================================

    public async Task<bool> UpdateMessageAsync(int id, UpdateMessageDto dto)
    {
        // 1. Mencari pesan berdasarkan ID.
        var message = await _context.Messages.FindAsync(id);

        // 2. Memastikan data ditemukan.
        if (message is null)
        {
            return false;
        }

        // 3. Mengubah property Entity.
        message.Name = dto.Name;
        message.MessageText = dto.Message;

        // 4. Menyimpan perubahan ke database.
        await _context.SaveChangesAsync();

        // 5. Menandakan proses Update berhasil.
        return true;
    }

    /*
    1. FindAsync(id)
        EF Core mencari data berdasarkan ID dan mengembalikan Entity yang dilacak.
    2. Mengubah property
        Nilai Name dan MessageText pada Entity diubah.
    3. SaveChangesAsync()
        EF Core mendeteksi perubahan dan mengirim perintah UPDATE ke SQL Server.
    4. Database diperbarui
        Nilai pada baris pesan yang sama berubah. Tidak membuat baris baru.
    */

    // ============================================================
    // DELETE MESSAGE
    // Menghapus pesan berdasarkan ID.
    // ============================================================

    public async Task<bool> DeleteMessageAsync(int id)
    {
        // 1. Mencari pesan berdasarkan ID.
        var message = await _context.Messages.FindAsync(id);

        // 2. Memeriksa apakah pesan ditemukan.
        if (message is null)
        {
            return false;
        }

        // 3. Menandai Entity agar dihapus oleh EF Core.
        _context.Messages.Remove(message);

        // 4. Menjalankan penghapusan ke SQL Server.
        await _context.SaveChangesAsync();

        // 5. Mengembalikan status bahwa penghapusan berhasil.
        return true;
    }
    /*
        'FindAsync(id)'
    var message = await _context.Messages.FindAsync(id);
    Mencari Entity berdasarkan primary key, yaitu Id.

    Pemeriksaan null
        if (message is null)
        {
            return false;
        }
    Artinya, apabila pesan tidak ditemukan, proses penghapusan dihentikan.
    Mengapa perlu diperiksa? Karena kita tidak boleh menghapus Entity yang tidak ditemukan.
    
        'Remove()'
    _context.Messages.Remove(message);
    Menandai Entity sebagai Deleted di Change Tracker EF Core.

        'SaveChangesAsync()'
    await _context.SaveChangesAsync();
    Menjalankan perubahan yang sudah ditandai oleh EF Core ke database.

        'return true;'
    Menandakan bahwa proses penghapusan berhasil diselesaikan.
    */
}
