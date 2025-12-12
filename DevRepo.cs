using Npgsql;
using System;
using System.Data;

namespace Responsi2
{
    // 3. INHERITANCE
    // Class KaryawanRepository mewarisi sifat dan field dari BaseRepository.
    // Tidak perlu menulis ulang connstring dan inisialisasi koneksi.
    public class DevRepo : BaseRepo
    {
        // 4. POLYMORPHISM
        // Menggunakan 'override' untuk mengubah perilaku method LoadData() 
        // sesuai kebutuhan spesifik tabel Karyawan.
        public override DataTable LoadData()
        {
            DataTable dt = new DataTable();
            try
            {
                conn.Open();
                string sql = "SELECT * FROM dev_select()";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    NpgsqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                throw ex; // Lempar error ke Form untuk ditampilkan
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }

        // Method tambahan untuk fitur lain (Insert, Update, Delete, Load Departemen)
        public DataTable LoadProyek()
        {
            DataTable dt = new DataTable();
            conn.Open();
            string sql = "SELECT id_proyek, nama_proyek FROM proyek";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
            }
            conn.Close();
            return dt;
        }

        public void InsertDev(Developer dev)
        {
            conn.Open();
            string sql = $"SELECT dev_insert('{dev.Nama}', '{dev.IdProjDev}', '{dev.StatusKontrak}', '{dev.FiturSelesai}', '{dev.JumlahBug}')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }

        public void UpdateDev(Developer dev)
        {
            conn.Open();
            string sql = $"SELECT dev_update('{dev.IdDev}', '{dev.Nama}', '{dev.IdProjDev}', '{dev.StatusKontrak}', '{dev.FiturSelesai}', '{dev.JumlahBug}')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }

        public void DeleteDev(string id)
        {
            conn.Open();
            string sql = $"SELECT dev_delete('{id}')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }
    }
}