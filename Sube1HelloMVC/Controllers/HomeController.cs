using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sube1HelloMVC.Models;

namespace Sube1HelloMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
//Controller:Uygulamaya gelen isteklri karşılayan ve gerekli cevapları hazırlayarak geri döndüren yapılardır.Bu İstekler controller classları içerisinde bulunan metotlar (Action)tarafından işletilir.
//ISS Internet Information Services: Microsoft tarafından geliştirilen bir web sunucusudur. ASP.NET uygulamalarını barındırmak ve yönetmek için kullanılır. IIS, HTTP isteklerini alır, ASP.NET uygulamasına yönlendirir ve yanıtları istemcilere geri gönderir. IIS, güvenlik, performans ve ölçeklenebilirlik gibi özellikler sunarak web uygulamalarının sorunsuz çalışmasını sağlar.
//kestrel: ASP.NET Core uygulamalarını barındırmak için kullanılan bir web sunucusudur. Kestrel, yüksek performanslı ve çapraz platform desteği sunar. ASP.NET Core uygulamaları, Kestrel üzerinde çalıştırılarak HTTP isteklerini alır ve yanıtları geri gönderir. Kestrel, genellikle IIS veya Nginx gibi ters proxy sunucularıyla birlikte kullanılır, ancak doğrudan da kullanılabilir.
//MVC Model-View-Controller: Yazılım geliştirme mimarilerinden biridir. Uygulamanın üç ana bileşenini tanımlar: Model (veri ve iş mantığı), View (kullanıcı arayüzü) ve Controller (istekleri işleyen ve yanıtları hazırlayan). MVC, uygulama geliştirmede düzeni sağlar, kodun yeniden kullanılabilirliğini artırır ve test edilebilirliği kolaylaştırır. ASP.NET MVC, Microsoft'un bu mimariyi destekleyen bir web uygulama framework'üdür.