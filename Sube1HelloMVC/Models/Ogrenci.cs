namespace Sube1HelloMVC.Models
{
    public class Ogrenci
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }

        public override string ToString()
        {
            return $"Ad:{this.Ad} Soyad: { this.Soyad}";
            ;
        }
    }
}
