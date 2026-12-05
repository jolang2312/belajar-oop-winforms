using System;
using System.Windows.Forms;

namespace belajarOOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtNama.Clear();
            txtKelas.Clear();
            txtJurusan.Clear();

            txtNama.Focus();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtNama.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Nama Siswa Harus Di isi",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNama.Focus();
                return;
            }
            if (txtKelas.Text.Trim() == "")
            {
                MessageBox.Show(
                    "kelas Wajib DI isi",
                    "peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtKelas.Focus();
                return;
            }
            if (txtJurusan.Text.Trim() == "")
            {
                MessageBox.Show(
                    "kelas Wajib DI isi",
                    "peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtJurusan.Focus();
                return;

            }
            Siswa siswa = new Siswa(
                txtNama.Text.Trim(),
                txtKelas.Text.Trim(),
                txtJurusan.Text.Trim()
                );
            MessageBox.Show(
                "Data Siswa\n\n"+
                "nama : "+siswa.Nama +"\n"+
                "kelas : "+siswa.Kelas +"\n"+
                "Jurusan :"+siswa.Jurusan,
                "Berhasil");
        }

    }
}
