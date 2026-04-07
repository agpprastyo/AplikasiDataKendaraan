using data_kendaraan.Data;
using data_kendaraan.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace data_kendaraan.Controllers;

public class KendaraanController(ApplicationDbContext context) : Controller
{
    private readonly ApplicationDbContext _context = context;

    private IActionResult RedirectToIndexWithMessage(string type, string message)
    {
        TempData["FlashType"] = type;
        TempData["FlashMessage"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchNoReg, string? searchNama)
    {
        IQueryable<Kendaraan> query = _context.Kendaraan.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchNoReg))
        {
            var searchNoRegLower = searchNoReg.Trim().ToLower();
            query = query.Where(k => k.NomorRegistrasi.ToLower().Contains(searchNoRegLower));
        }

        if (!string.IsNullOrWhiteSpace(searchNama))
        {
            var searchNamaLower = searchNama.Trim().ToLower();
            query = query.Where(k => k.NamaPemilik.ToLower().Contains(searchNamaLower));
        }

        ViewData["SearchNoReg"] = searchNoReg;
        ViewData["SearchNama"] = searchNama;

        var data = await query.OrderBy(k => k.NomorRegistrasi).ToListAsync();
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Kendaraan model)
    {
        if (await _context.Kendaraan.AnyAsync(k => k.NomorRegistrasi == model.NomorRegistrasi))
        {
            ModelState.AddModelError(nameof(Kendaraan.NomorRegistrasi), "Nomor Registrasi sudah terdaftar.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _context.Kendaraan.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToIndexWithMessage("success", "Data kendaraan berhasil ditambahkan.");
    }

    [HttpGet]
    public async Task<IActionResult> Detail(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToIndexWithMessage("warning", "Nomor registrasi tidak valid.");
        }

        var kendaraan = await _context.Kendaraan
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.NomorRegistrasi == id);

        if (kendaraan is null)
        {
            return RedirectToIndexWithMessage("warning", "Data kendaraan tidak ditemukan.");
        }

        return View(kendaraan);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToIndexWithMessage("warning", "Nomor registrasi tidak valid.");
        }

        var kendaraan = await _context.Kendaraan
            .AsNoTracking()
            .FirstOrDefaultAsync(k => k.NomorRegistrasi == id);

        if (kendaraan is null)
        {
            return RedirectToIndexWithMessage("warning", "Data kendaraan tidak ditemukan.");
        }

        return View(kendaraan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Kendaraan model)
    {
        if (!string.Equals(id, model.NomorRegistrasi, StringComparison.Ordinal))
        {
            return RedirectToIndexWithMessage("danger", "Permintaan edit tidak valid.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var exists = await _context.Kendaraan.AnyAsync(k => k.NomorRegistrasi == id);
        if (!exists)
        {
            return RedirectToIndexWithMessage("warning", "Data kendaraan tidak ditemukan.");
        }

        _context.Kendaraan.Update(model);
        await _context.SaveChangesAsync();

        return RedirectToIndexWithMessage("success", "Data kendaraan berhasil diperbarui.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return RedirectToIndexWithMessage("warning", "Nomor registrasi tidak valid.");
        }

        var kendaraan = await _context.Kendaraan.FindAsync(id);
        if (kendaraan is null)
        {
            return RedirectToIndexWithMessage("warning", "Data kendaraan sudah tidak tersedia.");
        }

        _context.Kendaraan.Remove(kendaraan);
        await _context.SaveChangesAsync();

        return RedirectToIndexWithMessage("success", "Data kendaraan berhasil dihapus.");
    }
}

