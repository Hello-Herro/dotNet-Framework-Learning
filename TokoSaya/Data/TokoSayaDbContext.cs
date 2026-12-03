
using Microsoft.EntityFrameworkCore;
using TokoSaya.Models;

namespace TokoSaya.Data;

// ============================================================
// DB CONTEXT
// Mengelola interaksi Entity TokoSaya dengan database.
// ============================================================
public class TokoSayaDbContext : DbContext
{
    // CONSTRUCTOR
    // Menerima konfigurasi DbContext dari DI Container.
    public TokoSayaDbContext(
        DbContextOptions<TokoSayaDbContext> options)
        : base(options)
    {
    }

    // DB SET
    // Mengelola kumpulan Entity Message.
    public DbSet<Message> Messages => Set<Message>();
}
