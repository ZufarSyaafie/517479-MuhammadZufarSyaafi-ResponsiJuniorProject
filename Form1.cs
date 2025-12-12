using System;
using System.Data;

namespace Responsi2
{
    public partial class Form1 : Form
    {
        // Panggil Repository yang sudah dibuat
        DevRepo repo;

        public Form1()
        {
            InitializeComponent();
            repo = new DevRepo(); // Inisialisasi objek dari class turunan
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDataGrid();
            LoadComboProj();
            LoadComboKontrak();
            ClearFields();
        }

        private void ClearFields()
        {
            tb_Dev.Clear();
            tb_Bug.Clear();
            tb_Fitur.Clear();
            cb_Proj.SelectedIndex = -1;
            cb_Kontrak.SelectedIndex = -1;
        }

        private void LoadDataGrid()
        {
            try
            {
                // Memanggil method Polymorphism LoadData()
                dgv_Dev.DataSource = repo.LoadData();

                // hilangkan kolom id dari tampilan
                dgv_Dev.Columns["_id_proyek_dev"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadComboProj()
        {
            try
            {
                cb_Proj.DisplayMember = "nama_proyek";
                cb_Proj.ValueMember = "id_proyek";
                cb_Proj.DataSource = repo.LoadProyek();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadComboKontrak()
        {
            try
            {
                //buat manual DataTable dengan 2 opsi kontrak
                DataTable dt = new DataTable();
                dt.Columns.Add("status_kontrak");
                dt.Rows.Add("freelance");
                dt.Rows.Add("full time");

                cb_Kontrak.DisplayMember = "status_kontrak";
                cb_Kontrak.ValueMember = "status_kontrak";
                cb_Kontrak.DataSource = dt;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                // Menggunakan Encapsulation (Object Karyawan)
                Developer newDev = new Developer();
                newDev.Nama = tb_Dev.Text;
                newDev.IdProjDev = cb_Proj.SelectedValue.ToString();
                newDev.StatusKontrak = cb_Kontrak.SelectedValue.ToString();
                newDev.FiturSelesai = int.Parse(tb_Fitur.Text);
                newDev.JumlahBug = int.Parse(tb_Bug.Text);

                repo.InsertDev(newDev);

                MessageBox.Show("Data berhasil ditambahkan!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {

            try
            {
                // Menggunakan Encapsulation
                Developer updateDev = new Developer();
                updateDev.Nama = dgv_Dev.CurrentRow.Cells["_nama_dev"].Value.ToString();
                updateDev.IdProjDev = dgv_Dev.CurrentRow.Cells["_id_proyek_dev"].Value.ToString();
                updateDev.StatusKontrak = dgv_Dev.CurrentRow.Cells["_status_kontak"].Value.ToString();
                updateDev.FiturSelesai = int.Parse(dgv_Dev.CurrentRow.Cells["_fitur_selesai"].Value.ToString());
                updateDev.JumlahBug = int.Parse(dgv_Dev.CurrentRow.Cells["_jumlah_bug"].Value.ToString());

                repo.UpdateDev(updateDev);

                MessageBox.Show("Data berhasil diubah!", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btn_Delete_Click_1(object sender, EventArgs e)
        {

            if (MessageBox.Show("Yakin hapus?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string id = dgv_Dev.CurrentRow.Cells["_id_dev"].Value.ToString();
                    repo.DeleteDev(id);

                    MessageBox.Show("Data berhasil dihapus!");
                    LoadDataGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dgv_Dev_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tb_Bug.Text = dgv_Dev.Rows[e.RowIndex].Cells["_jumlah_bug"].Value.ToString();
                tb_Fitur.Text = dgv_Dev.Rows[e.RowIndex].Cells["_fitur_selesai"].Value.ToString();
                tb_Dev.Text = dgv_Dev.Rows[e.RowIndex].Cells["_nama_dev"].Value.ToString();
                cb_Kontrak.SelectedValue = dgv_Dev.Rows[e.RowIndex].Cells["_status_kontak"].Value.ToString();
                cb_Proj.SelectedValue = dgv_Dev.Rows[e.RowIndex].Cells["_id_proyek_dev"].Value.ToString();
            }
        }


    }
}