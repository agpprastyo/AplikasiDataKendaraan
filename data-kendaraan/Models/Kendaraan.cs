using System.ComponentModel.DataAnnotations;

namespace data_kendaraan.Models;

public class Kendaraan
{
    [Key]
    [Display(Name = "Nomor Registrasi")]
    [MaxLength(20)]
    [Required(ErrorMessage = "Nomor Registrasi wajib diisi")]
    public string NomorRegistrasi { get; set; } = string.Empty;

    [Display(Name = "Nama Pemilik")]
    [MaxLength(100)]
    [Required(ErrorMessage = "Nama Pemilik wajib diisi")]
    public string NamaPemilik { get; set; } = string.Empty;

    [Display(Name = "Alamat")]
    [MaxLength(250)]
    public string? Alamat { get; set; }

    [Display(Name = "Merk Kendaraan")]
    [MaxLength(100)]
    public string? MerkKendaraan { get; set; }

    [Display(Name = "Tahun Pembuatan")]
    [Range(1000, 9999, ErrorMessage = "Tahun harus 4 digit angka")]
    public int? TahunPembuatan { get; set; }

    [Display(Name = "Kapasitas Silinder")]
    public int? KapasitasSilinder { get; set; }

    [Display(Name = "Warna Kendaraan")]
    [MaxLength(50)]
    [RegularExpression("^(Merah|Hitam|Biru|Abu-Abu)$", ErrorMessage = "Warna Kendaraan harus dipilih dari opsi yang tersedia.")]
    public string? WarnaKendaraan { get; set; }

    [Display(Name = "Bahan Bakar")]
    [MaxLength(20)]
    public string? BahanBakar { get; set; }

    public static readonly string[] WarnaKendaraanOptions = ["Merah", "Hitam", "Biru", "Abu-Abu"];
}

