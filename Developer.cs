namespace Responsi2
{
    // 1. ENCAPSULATION
    // Membungkus data karyawan dalam sebuah objek (Class Model)
    // Field dibuat private, akses dilakukan lewat Property public.
    public class Developer
    {
        private string _id_dev;
        private string _id_proyek_dev;
        private string _nama_dev;
        private string _status_kontrak;
        private int _fitur_selesai;
        private int _jumlah_bug;


        public string IdDev
        {
            get { return _id_dev; }
            set { _id_dev = value; }
        }

        public string IdProjDev
        {
            get { return _id_proyek_dev; }
            set { _id_proyek_dev = value; }
        }

        public string Nama
        {
            get { return _nama_dev; }
            set { _nama_dev = value; }
        }

        public string StatusKontrak
        {
            get { return _status_kontrak; }
            set { _status_kontrak = value; }
        }

        public int FiturSelesai
        {
            get { return _fitur_selesai; }
            set { _fitur_selesai = value; }
        }

        public int JumlahBug
        {
            get { return _jumlah_bug; }
            set { _jumlah_bug = value; }
        }
    }
}