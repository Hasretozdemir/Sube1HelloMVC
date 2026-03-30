using System.Collections;
using System.Net;

namespace Sube1.CollectionsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
   
            //Collections

            //Non-Generic Collections: Object tipinde veri taşıyan koleksiyonlardır 

            //ArrayList
            int sayi1= 15 , sayi2=20;
            //int sayi3 = "25"; //hata verir çünkü ArrayList Object tipinde veri taşıdığı için herhangi bir türde veri ekleyebilirsiniz, ancak bu türler arasında uyumsuzluk olabilir. Örneğin, sayi3 değişkeni int türünde tanımlanmış, ancak "25" ifadesi string türünde olduğu için bu atama geçersizdir ve derleme hatası oluşur. ArrayList, farklı türlerde verileri saklayabilir, ancak bu türler arasında uyumsuzluk durumlarında hatalar ortaya çıkabilir.
            var dizi= new int[2];
            dizi[0]=sayi1;
            dizi[1]=sayi2;

            ArrayList list = new ArrayList();
            list.Add("Gazi");
            list.Add(sayi1);
            list.Add(sayi2);
            list.Add(98);
            list.Add(85); 
            list.Add("52");
            list.Add(44); 
            list.Add(88);
            list.Add(22);
            list.Capacity = list.Count;
            Console.WriteLine(list.Capacity);
            Console.WriteLine((int)list[1] + (int)list[2]);//toplama yapabilmek için kendi veritiplerine dönüştürmeniz lazım
            //Unboxing: Object tipindeki veriyi kendi türüne dönüştürme işlemine denir. Örneğin, list[1] ve list[2] öğeleri Object türünde saklanır, ancak biz onları int türünde toplamak istediğimizde unboxing yapmamız gerekir. Bu, (int)list[1] ve (int)list[2] şeklinde yapılır.
            Console.WriteLine(dizi[0] + dizi[1]);

            // Generic Collections: Tip güvrnliği sağlanan koleksiyonlardır . Generic Collections, belirli bir türde veri saklamak için tasarlanmıştır ve bu türdeki verileri güvenli bir şekilde yönetirler. Örneğin, List<T> sınıfı, belirli bir türdeki verileri saklamak için kullanılan bir generic koleksiyondur. List<int> gibi bir tanımlama yaparak sadece int türünde veriler ekleyebilir ve bu verilere güvenli bir şekilde erişebilirsiniz. Generic Collections, tip güvenliği sağlar ve performans açısından daha verimli olabilirler çünkü tür dönüşümlerine gerek kalmaz.
            List<int> List2 = new List<int>();
            List2.Add(sayi1);
            List2.Add(sayi2);

            Console.WriteLine(List2[0] + List2[1]);

            var t=new Test<int>();
            t.value1 = 10;
            t.value2 = 20;
            Console.WriteLine(t.value1 + t.value2);

            var t2 = new Test<string>();
            t2.value1 = "Gazi";
            t2.value2 = "üniversitesi";
        }
    }
    //Generic Class: Generic sınıflar, belirli bir türde veri saklamak ve yönetmek için tasarlanmış sınıflardır. Generic sınıflar, tür parametreleri kullanarak esnek ve yeniden kullanılabilir kod yazmanıza olanak tanır. Örneğin, Test<T> adlı bir generic sınıf tanımlayarak, T türünde iki değer saklayabilirsiniz. Bu sınıfı kullanarak int türünde bir Test nesnesi oluşturabilir ve value1 ile value2 alanlarına int değerler atayabilirsiniz. Aynı şekilde, string türünde bir Test nesnesi oluşturarak string değerler de atayabilirsiniz. Generic sınıflar, farklı türlerde veri saklamak için aynı kodu kullanmanıza olanak tanır ve bu da kodunuzu daha esnek ve yeniden kullanılabilir hale getirir.
    class Test<T>
    {
        public T value1;
        public T value2;
           
     }
}

