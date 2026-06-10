// ============================================
// FILE: Program.cs
// OOPCoffee - Sistem Kasir Kedai Kopi
// ============================================

// === 1. KELAS RIWAYAT TRANSAKSI ===
class RiwayatTransaksi
{
    private string jenisPesanan;
    private int jumlahCup;
    private string tanggalBeli;

    public RiwayatTransaksi(string jenis, int cup, string tanggal)
    {
        jenisPesanan = jenis;
        jumlahCup = cup;
        tanggalBeli = tanggal;
    }

    public void CetakRiwayat(int nomor)
    {
        Console.WriteLine(nomor + ". " + jenisPesanan +
                          " | " + jumlahCup + " cup | " + tanggalBeli);
    }
}

// === 2. ABSTRACT CLASS INDUK ===
abstract class PesananKopi
{
    // Atribut private (Encapsulation)
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    // Constructor
    public PesananKopi(string nama, string nomor, string menu)
    {
        namaPelanggan = nama;
        nomorAntrian = nomor;
        menuKopi = menu;
    }

    // Getter
    public string GetNamaPelanggan() { return namaPelanggan; }
    public string GetNomorAntrian() { return nomorAntrian; }
    public string GetMenuKopi() { return menuKopi; }

    // Setter
    public void SetNamaPelanggan(string nama) { namaPelanggan = nama; }
    public void SetNomorAntrian(string nomor) { nomorAntrian = nomor; }
    public void SetMenuKopi(string menu) { menuKopi = menu; }

    // Metode umum
    public void TampilInfo()
    {
        Console.WriteLine("Nama: " + namaPelanggan +
                          " | No: " + nomorAntrian +
                          " | Menu: " + menuKopi);
    }

    // Metode abstrak - wajib diimplementasi kelas anak (Abstraction + Polymorphism)
    public abstract int HitungTotalBayar();
}

// === 3. KELAS DINE IN (Inheritance) ===
class PesananDineIn : PesananKopi
{
    private int hargaPerCup;
    private int jumlahCup;
    private RiwayatTransaksi riwayat;

    public PesananDineIn(string nama, string nomor, string menu,
                         int harga, int cup)
        : base(nama, nomor, menu)
    {
        hargaPerCup = harga;
        jumlahCup = cup;
    }

    // Override - Polymorphism
    // Rumus: jumlahCup x hargaPerCup
    public override int HitungTotalBayar()
    {
        return jumlahCup * hargaPerCup;
    }

    public void TambahTransaksi(string tanggal)
    {
        riwayat = new RiwayatTransaksi("Dine In", jumlahCup, tanggal);
    }

    public void CetakRiwayat()
    {
        if (riwayat != null) riwayat.CetakRiwayat(1);
    }
}

// === 4. KELAS TAKE AWAY (Inheritance) ===
class PesananTakeAway : PesananKopi
{
    private int hargaPerCup;
    private int jumlahCup;
    private int biayaKemasan;
    private RiwayatTransaksi riwayat;

    public PesananTakeAway(string nama, string nomor, string menu,
                           int harga, int cup, int kemasan)
        : base(nama, nomor, menu)
    {
        hargaPerCup = harga;
        jumlahCup = cup;
        biayaKemasan = kemasan;
    }

    // Override - Polymorphism
    // Rumus: (jumlahCup x hargaPerCup) + biayaKemasan
    public override int HitungTotalBayar()
    {
        return (jumlahCup * hargaPerCup) + biayaKemasan;
    }

    public void TambahTransaksi(string tanggal)
    {
        riwayat = new RiwayatTransaksi("Take Away", jumlahCup, tanggal);
    }

    public void CetakRiwayat()
    {
        if (riwayat != null) riwayat.CetakRiwayat(1);
    }
}

// === 5. MAIN CLASS ===
class OOPCoffee
{
    static void Main(string[] args)
    {
        PesananTakeAway p1 = new PesananTakeAway(
            "Jaki Wayendra", "A01", "Espresso", 25000, 2, 3000
        );

        p1.TambahTransaksi("11-10-2025");
        p1.TampilInfo();
        Console.WriteLine("Total: Rp " + p1.HitungTotalBayar());
        p1.CetakRiwayat();
    }
}