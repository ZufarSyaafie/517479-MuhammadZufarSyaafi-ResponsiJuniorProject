using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace Responsi2
{
    // 2. ABSTRACTION
    // Membuat abstract class sebagai kerangka dasar untuk koneksi database.
    // Kita menyembunyikan detail koneksi (connection string) dari dunia luar.
    public abstract class BaseRepo
    {
        // Protected agar hanya bisa diakses oleh class turunan (Inheritance)
        protected string connstring = "Host=localhost;Port=5433;Username=postgres;Password=padma212;Database=responsi";
        protected NpgsqlConnection conn;

        public BaseRepo()
        {
            conn = new NpgsqlConnection(connstring);
        }

        // Method abstract yang WAJIB di-override oleh class turunan
        public abstract DataTable LoadData();
    }
}
