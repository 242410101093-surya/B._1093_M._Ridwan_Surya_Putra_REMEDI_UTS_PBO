using System;
using System.Collections.Generic;
using System.Linq;


// 1. ABSTRAKSI + ENKAPSULASI


public abstract class Barang
{
    public string Kode { get; protected set; }
    public string Nama { get; set; }
    private int stok; // disembunyikan (enkapsulasi)

    public int Stok => stok; // hanya bisa dibaca, tidak bisa diubah langsung

    public Barang(string kode, string nama, int stokAwal = 0)
    {
        Kode = kode.Trim();
        Nama = nama.Trim();
        stok = stokAwal;
    }

    // Barang Masuk
    public (bool, string) BarangMasuk(int jumlah)
    {
        if (jumlah <= 0) return (false, "Jumlah harus > 0");
        stok += jumlah;
        return (true, $"Barang '{Nama}' bertambah {jumlah}. Stok sekarang: {stok}");
    }

    // Barang Keluar (menggunakan validasi dari class turunan)
    public (bool, string) BarangKeluar(int jumlah)
    {
        var (valid, pesan) = ValidasiBarangKeluar(jumlah);
        if (!valid) return (false, pesan);
        stok -= jumlah;
        return (true, $"Barang '{Nama}' berkurang {jumlah}. Sisa stok: {stok}");
    }

    // ABSTRAKSI: method validasi wajib diisi oleh class turunan
    public abstract (bool, string) ValidasiBarangKeluar(int jumlah);

    // Info barang
    public virtual string Info() => $"[{GetType().Name}] {Kode} - {Nama} (Stok: {Stok})";
}


// 2. PEWARISAN + POLIMORFISME


public class BarangUmum : Barang
{
    public BarangUmum(string kode, string nama, int stok = 0) : base(kode, nama, stok) { }

    public override (bool, string) ValidasiBarangKeluar(int jumlah)
    {
        if (jumlah <= 0) return (false, "Jumlah harus lebih dari 0");
        if (jumlah > Stok) return (false, "Stok tidak mencukupi");
        return (true, "OK");
    }
}

public class BarangMudahPecah : Barang
{
    private const int MaksKeluar = 10;

    public BarangMudahPecah(string kode, string nama, int stok = 0) : base(kode, nama, stok) { }

    public override (bool, string) ValidasiBarangKeluar(int jumlah)
    {
        if (jumlah <= 0) return (false, "Jumlah harus lebih dari 0");
        if (jumlah > Stok) return (false, "Stok tidak mencukupi");
        if (jumlah > MaksKeluar) return (false, $"Maksimal {MaksKeluar} unit per transaksi");
        return (true, "OK");
    }

    public override string Info() => base.Info() + $" (Maks keluar: {MaksKeluar})";
}


// 3. KELAS TRANSAKSI (RIWAYAT BARANG MASUK & KELUAR)


public class Transaksi
{
    public string KodeBarang { get; }
    public string NamaBarang { get; }
    public string Jenis { get; } // IN / OUT
    public int Jumlah { get; }
    public DateTime Tanggal { get; }

    public Transaksi(string kode, string nama, string jenis, int jumlah)
    {
        KodeBarang = kode;
        NamaBarang = nama;
        Jenis = jenis;
        Jumlah = jumlah;
        Tanggal = DateTime.Now;
    }

    public string Info() =>
        $"{Tanggal:g} | {Jenis,-3} | {KodeBarang} - {NamaBarang} ({Jumlah} unit)";
}


// 4. KELAS PENGELOLA (WAREHOUSE)


public class Warehouse
{
    private List<Barang> daftarBarang = new();
    private List<Transaksi> daftarTransaksi = new();

    // Tambah barang baru
    public string TambahBarang(Barang b)
    {
        if (daftarBarang.Any(x => x.Kode == b.Kode))
            return "Kode barang sudah terdaftar.";
        daftarBarang.Add(b);
        return $"Barang '{b.Nama}' berhasil ditambahkan.";
    }

    // Ubah nama barang
    public string UbahBarang(string kode, string namaBaru)
    {
        var b = CariBarang(kode);
        if (b == null) return "Barang tidak ditemukan.";
        b.Nama = namaBaru;
        return $"Nama barang {kode} diubah menjadi '{namaBaru}'.";
    }

    // Cari barang berdasarkan kode
    public Barang CariBarang(string kode) => daftarBarang.FirstOrDefault(x => x.Kode == kode.Trim());

    // Transaksi masuk dan keluar
    public string TransaksiBarang(string kode, int jumlah, string jenis)
    {
        var b = CariBarang(kode);
        if (b == null) return "Barang tidak ditemukan.";

        (bool ok, string pesan) hasil;
        if (jenis == "IN") hasil = b.BarangMasuk(jumlah);
        else hasil = b.BarangKeluar(jumlah);

        if (hasil.ok)
            daftarTransaksi.Add(new Transaksi(b.Kode, b.Nama, jenis, jumlah));

        return hasil.pesan;
    }

    // Menampilkan semua barang
    public void LihatBarang()
    {
        if (!daftarBarang.Any()) { Console.WriteLine("Belum ada barang."); return; }
        foreach (var b in daftarBarang) Console.WriteLine(b.Info());
    }

    // Menampilkan riwayat transaksi
    public void LihatRiwayat()
    {
        if (!daftarTransaksi.Any()) { Console.WriteLine("Belum ada transaksi."); return; }
        foreach (var t in daftarTransaksi) Console.WriteLine(t.Info());
    }

    // Ringkasan stok
    public void RingkasanStok()
    {
        Console.WriteLine("=== RINGKASAN STOK BARANG ===");
        foreach (var b in daftarBarang)
            Console.WriteLine($"{b.Kode,-6} | {b.Nama,-20} | Stok: {b.Stok}");
    }
}


// 5. PROGRAM UTAMA (MAIN MENU)


public class Program
{
    static Warehouse gudang = new();

    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SISTEM MANAJEMEN WAREHOUSE ===");
            Console.WriteLine("1. Tambah Barang");
            Console.WriteLine("2. Ubah Data Barang");
            Console.WriteLine("3. Lihat Semua Barang");
            Console.WriteLine("4. Barang Masuk");
            Console.WriteLine("5. Barang Keluar");
            Console.WriteLine("6. Lihat Riwayat Transaksi");
            Console.WriteLine("7. Ringkasan Stok");
            Console.WriteLine("8. Keluar");
            Console.Write("Pilih menu: ");
            string pilih = Console.ReadLine();

            if (pilih == "1") TambahBarang();
            else if (pilih == "2") UbahBarang();
            else if (pilih == "3") gudang.LihatBarang();
            else if (pilih == "4") Transaksi("IN");
            else if (pilih == "5") Transaksi("OUT");
            else if (pilih == "6") gudang.LihatRiwayat();
            else if (pilih == "7") gudang.RingkasanStok();
            else if (pilih == "8") break;
            else Console.WriteLine("Pilihan tidak valid.");

            Console.WriteLine("\nTekan tombol apapun untuk lanjut...");
            Console.ReadKey();
        }
    }

    static void TambahBarang()
    {
        Console.Write("Kode Barang: ");
        string k = Console.ReadLine();
        Console.Write("Nama Barang: ");
        string n = Console.ReadLine();
        Console.Write("Jenis (1=Umum, 2=Mudah Pecah): ");
        string j = Console.ReadLine();
        Barang b = j == "2" ? new BarangMudahPecah(k, n) : new BarangUmum(k, n);
        Console.WriteLine(gudang.TambahBarang(b));
    }

    static void UbahBarang()
    {
        Console.Write("Kode Barang: ");
        string k = Console.ReadLine();
        Console.Write("Nama Baru: ");
        string n = Console.ReadLine();
        Console.WriteLine(gudang.UbahBarang(k, n));
    }

    static void Transaksi(string jenis)
    {
        Console.Write("Kode Barang: ");
        string k = Console.ReadLine();
        Console.Write("Jumlah: ");
        int.TryParse(Console.ReadLine(), out int j);
        Console.WriteLine(gudang.TransaksiBarang(k, j, jenis));
    }
}