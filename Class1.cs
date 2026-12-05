
namespace belajarOOP
{
    public class Siswa
    {
        public string Nama {  get; set; }
        public string Kelas {  get; set; }
        public string Jurusan { get; set; }

        public Siswa (string nama, string kelas, string jurusan)
        {
            Nama = nama;
            Kelas = kelas;
            Jurusan = jurusan;
        }
    }
}
