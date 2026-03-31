using Microsoft.AspNetCore.Mvc;
using Sube1HelloMVC.Models;
using Sube1HelloMVC.Models.ViewModels;

namespace Sube1HelloMVC.Controllers
{
    public class OgrenciController : Controller
    {
        public ViewResult Index()
        {
            var list = new List<Ogrenci> {

            new Ogrenci { Ad = "Elif", Soyad = "Özdemir" },
            new Ogrenci { Ad = "Hasret", Soyad = "Özdemir" },

            };

            return View(list);
        }

        public string OgrenciBilgi(int id)
        {
            string ogr;
            if (id == 1)
            {
                ogr = "Elif";
            }
            else if (id == 2)
            {
                ogr = "Sude Hasret Sıla";
            }
            else
            {
                ogr = "öğrenci bulunamadı.";
            }
            return ogr;
        }

        public ViewResult OgrenciDetay()
        {
            var ogrenci = new Ogrenci();
            ogrenci.Ad = "Hasret";
            ogrenci.Soyad = "Özdemir";

            var ogrt = new Ogretmen();
            ogrt.Ad = "Cihan";
            ogrt.Soyad = "Yetişken";

            ViewData["ogrenci"] = ogrenci;
            ViewBag.Student = ogrenci;


            var vm = new DetayViewModel();
            vm.Ogretmen = ogrt;
            vm.Ogrenci = ogrenci;
            return View("Detay", vm);

        }

    }
   
}
//ViewResult: Görünüm sonucu döndüren bir eylem yöntemi türüdür. Bu, bir HTML sayfası veya başka bir görsel temsil döndürmek için kullanılır.
//string: Bir metin dizesi döndüren bir eylem yöntemi türüdür. Bu, genellikle basit metin yanıtları veya JSON verileri döndürmek için kullanılır.
//ViewData: Bir eylem yönteminden görünümüne veri aktarmak için kullanılan bir sözlük nesnesidir. ViewData["anahtar"] = "değer" şeklinde veri eklenir ve görünümde bu veriye erişilebilir.Oject tipinde veri saklayabilir, ancak genellikle string türünde verilerle kullanılır. ViewData, geçici olarak veri taşımak için kullanılır ve görünümün yaşam döngüsü boyunca geçerlidir. ViewData, sadece tek bir istek için kullanılabilir ve sonraki isteklerde veriler kaybolur.
//veri taşıma yöntemlerinden biridir.Key-Value Pair (Anahtar-Değer Çifti) yapısında çalışır. ViewData, genellikle küçük miktarda veri taşımak için kullanılır ve geçici olarak saklanır. ViewData, görünümün yaşam döngüsü boyunca geçerlidir ve sadece tek bir istek için kullanılabilir.
//ViewBag: Dinamik bir nesne olarak kullanılan ve görünümle veri paylaşmak için kullanılan bir yapıdır. ViewBag, ViewData gibi geçici veri taşımak için kullanılır, ancak dinamik özellikler sayesinde daha esnek bir kullanım sağlar. ViewBag, ViewData ile aynı şekilde çalışır ve tek bir istek için geçerlidir. ViewBag, genellikle küçük miktarda veri taşımak için tercih edilir ve görünümde kolayca erişilebilir.
//ViewData ve ViewBag, her ikisi de geçici veri taşımak için kullanılır, ancak ViewBag dinamik özellikler sunarken, ViewData anahtar-değer çiftleri kullanır. Her iki yöntem de görünümle veri paylaşmak için kullanılabilir, ancak tercih genellikle geliştiricinin tercihlerine ve projenin ihtiyaçlarına bağlıdır.
//Action: Controller sınıfında tanımlanan ve gelen HTTP isteklerini işleyen yöntemlere verilen addır. Her bir Action, belirli bir URL'ye karşılık gelir ve bu URL'ye yapılan istekler bu Action tarafından işlenir. Action'lar, genellikle bir ViewResult veya başka bir türde sonuç döndürürler ve bu sonuç, istemciye geri gönderilir. Action'lar, kullanıcıdan gelen verileri alabilir, işleyebilir ve uygun yanıtları oluşturabilirler.
//OgrenciController, OgrenciDetay gibi bir Action içerir. Bu Action, bir Ogrenci nesnesi oluşturur, bu nesneyi ViewData'ya ekler ve Detay adlı bir görünümü döndürür. Bu şekilde, OgrenciDetay Action'ı, Ogrenci nesnesini görünümle paylaşarak kullanıcıya detaylı bilgi sunar.
//daynamic: bu yapı herşeyi yapmanıza izin veirir kullanınca hata alırsınız 
//Bİr class bir interface'i implemente ettiğinde, o interface'de tanımlanan tüm üyeleri (metotlar, özellikler vb.) kendi içinde tanımlamak zorundadır. Bu, interface'in bir sözleşme olduğunu ve onu implement eden sınıfın bu sözleşmeye uyması gerektiğini gösterir. Eğer bir sınıf, implement ettiği interface'deki üyeleri tanımlamazsa, derleyici hata verecektir çünkü sınıf, interface'in gereksinimlerini karşılamamış olur. Bu nedenle, bir class bir interface'i implement ettiğinde, o interface'deki tüm üyeleri tanımlamak zorundadır.