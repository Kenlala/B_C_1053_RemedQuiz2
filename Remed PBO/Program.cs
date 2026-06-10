using System;
using System.Collections.Generic;

namespace OOPCinema
{
    
    // POIN 5 (OPTIONAL) - Class RiwayatNonton (Composition)
    class RiwayatNonton
    {
        public string JenisStudio { get; set; }
        public int JumlahTiket { get; set; }
        public string TanggalNonton { get; set; }

        public RiwayatNonton(string jenisStudio, int jumlahTiket, string tanggalNonton)
        {
            JenisStudio = jenisStudio;
            JumlahTiket = jumlahTiket;
            TanggalNonton = tanggalNonton;
        }
    }

    // POIN 4 - Abstract Class TiketBioskop
    // POIN 1 - Encapsulation (atribut private + getter/setter)
    abstract class TiketBioskop
    {
        // POIN 1 - Atribut private (Encapsulation)
        private string namaPenonton;
        private string idBooking;
        private string judulFilm;

        // Getter dan Setter
        public string NamaPenonton
        {
            get { return namaPenonton; }
            set { namaPenonton = value; }
        }

        public string IdBooking
        {
            get { return idBooking; }
            set { idBooking = value; }
        }

        public string JudulFilm
        {
            get { return judulFilm; }
            set { judulFilm = value; }
        }

        // POIN 5 (OPTIONAL) - Composition: RiwayatNonton dibuat di dalam TiketBioskop
        private List<RiwayatNonton> daftarRiwayat = new List<RiwayatNonton>();

        // Constructor
        public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
        {
            this.namaPenonton = namaPenonton;
            this.idBooking = idBooking;
            this.judulFilm = judulFilm;
        }

        // POIN 4 - Metode abstrak (wajib di-override di kelas turunan)
        public abstract double HitungTotalHarga(int jumlahTiket);

        // POIN 1 - Metode umum tampilInfo()
        public void TampilInfo()
        {
            Console.WriteLine($"Nama: {namaPenonton} | ID: {idBooking} | Film: {judulFilm}");
        }

        // POIN 5 (OPTIONAL) - Method tambahRiwayat dan cetakRiwayat
        public void TambahRiwayat(string jenisStudio, int jumlahTiket, string tanggalNonton)
        {
            RiwayatNonton riwayat = new RiwayatNonton(jenisStudio, jumlahTiket, tanggalNonton);
            daftarRiwayat.Add(riwayat);
        }

        public void CetakRiwayat()
        {
            for (int i = 0; i < daftarRiwayat.Count; i++)
            {
                RiwayatNonton r = daftarRiwayat[i];
                Console.WriteLine($"{i + 1}. {r.JenisStudio} | {r.JumlahTiket} tiket | {r.TanggalNonton}");
            }
        }
    }

    // POIN 2 - Inheritance: TiketReguler turunan dari TiketBioskop
    // POIN 3 - Polymorphism: Override HitungTotalHarga()
    class TiketReguler : TiketBioskop
    {
        public double HargaTiket { get; set; }

        public TiketReguler(string namaPenonton, string idBooking, string judulFilm, double hargaTiket)
            : base(namaPenonton, idBooking, judulFilm)
        {
            this.HargaTiket = hargaTiket;
        }

        // POIN 3 - Override: total = jumlahTiket x hargaTiket
        public override double HitungTotalHarga(int jumlahTiket)
        {
            return jumlahTiket * HargaTiket;
        }
    }

    // POIN 2 - Inheritance: TiketPremiere turunan dari TiketBioskop
    // POIN 3 - Polymorphism: Override HitungTotalHarga()
    class TiketPremiere : TiketBioskop
    {
        public double HargaTiket { get; set; }
        public double BiayaLounge { get; set; }

        public TiketPremiere(string namaPenonton, string idBooking, string judulFilm, double hargaTiket, double biayaLounge)
            : base(namaPenonton, idBooking, judulFilm)
        {
            this.HargaTiket = hargaTiket;
            this.BiayaLounge = biayaLounge;
        }

        // POIN 3 - Override: total = (jumlahTiket x hargaTiket) + biayaLounge
        public override double HitungTotalHarga(int jumlahTiket)
        {
            return (jumlahTiket * HargaTiket) + BiayaLounge;
        }
    }

    // MAIN PROGRAM
    class Program
    {
        static void Main(string[] args)
        {
            TiketPremiere tiket1 = new TiketPremiere("Andi", "BKS02", "Spider-Man", 70000, 40000);

            int jumlahTiket = 3;

            tiket1.TampilInfo();
            Console.WriteLine($"Total: Rp {tiket1.HitungTotalHarga(jumlahTiket)}");

            tiket1.TambahRiwayat("Premiere", jumlahTiket, "12-10-2025");
            tiket1.CetakRiwayat();
        }
    }
}