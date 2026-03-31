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
            //int sayi1= 15 , sayi2=20;
            ////int sayi3 = "25"; //hata verir çünkü ArrayList Object tipinde veri taşıdığı için herhangi bir türde veri ekleyebilirsiniz, ancak bu türler arasında uyumsuzluk olabilir. Örneğin, sayi3 değişkeni int türünde tanımlanmış, ancak "25" ifadesi string türünde olduğu için bu atama geçersizdir ve derleme hatası oluşur. ArrayList, farklı türlerde verileri saklayabilir, ancak bu türler arasında uyumsuzluk durumlarında hatalar ortaya çıkabilir.
            //var dizi= new int[2];
            //dizi[0]=sayi1;
            //dizi[1]=sayi2;

            //ArrayList list = new ArrayList();
            //list.Add("Gazi");
            //list.Add(sayi1);
            //list.Add(sayi2);
            //list.Add(98);
            //list.Add(85); 
            //list.Add("52");
            //list.Add(44); 
            //list.Add(88);
            //list.Add(22);
            //list.Capacity = list.Count;
            //Console.WriteLine(list.Capacity);
            //Console.WriteLine((int)list[1] + (int)list[2]);//toplama yapabilmek için kendi veritiplerine dönüştürmeniz lazım
            ////Unboxing: Object tipindeki veriyi kendi türüne dönüştürme işlemine denir. Örneğin, list[1] ve list[2] öğeleri Object türünde saklanır, ancak biz onları int türünde toplamak istediğimizde unboxing yapmamız gerekir. Bu, (int)list[1] ve (int)list[2] şeklinde yapılır.
            //Console.WriteLine(dizi[0] + dizi[1]);

            //// Generic Collections: Tip güvrnliği sağlanan koleksiyonlardır . Generic Collections, belirli bir türde veri saklamak için tasarlanmıştır ve bu türdeki verileri güvenli bir şekilde yönetirler. Örneğin, List<T> sınıfı, belirli bir türdeki verileri saklamak için kullanılan bir generic koleksiyondur. List<int> gibi bir tanımlama yaparak sadece int türünde veriler ekleyebilir ve bu verilere güvenli bir şekilde erişebilirsiniz. Generic Collections, tip güvenliği sağlar ve performans açısından daha verimli olabilirler çünkü tür dönüşümlerine gerek kalmaz.
            //List<int> List2 = new List<int>();
            //List2.Add(sayi1);
            //List2.Add(sayi2);

            //Console.WriteLine(List2[0] + List2[1]);

            //var t=new Test<int>();
            //t.value1 = 10;
            //t.value2 = 20;
            //Console.WriteLine(t.value1 + t.value2);

            //var t2 = new Test<string>();
            //t2.value1 = "Gazi";
            //t2.value2 = "üniversitesi";

            ITest  d = new Deneme();
            d.Yazdir("Deneme");
            //d.DenemeSayi = 15;
             d=new Deneme2();
            d.Yazdir("Deneme2Yazdir");
        }
    }
    //Generic Class: Generic sınıflar, belirli bir türde veri saklamak ve yönetmek için tasarlanmış sınıflardır. Generic sınıflar, tür parametreleri kullanarak esnek ve yeniden kullanılabilir kod yazmanıza olanak tanır. Örneğin, Test<T> adlı bir generic sınıf tanımlayarak, T türünde iki değer saklayabilirsiniz. Bu sınıfı kullanarak int türünde bir Test nesnesi oluşturabilir ve value1 ile value2 alanlarına int değerler atayabilirsiniz. Aynı şekilde, string türünde bir Test nesnesi oluşturarak string değerler de atayabilirsiniz. Generic sınıflar, farklı türlerde veri saklamak için aynı kodu kullanmanıza olanak tanır ve bu da kodunuzu daha esnek ve yeniden kullanılabilir hale getirir.
    class Test<T>
    {
        public T value1;
        public T value2;
           

        void Ekle (T value)
        {
            //Ekleme işlemi
        }
    }
    interface ITest
    {
        void Yazdir(string value);

    }

    class Deneme : ITest
    {
        public int DenemeSayi { get; set; }
        public void Yazdir(string value)
        {
            throw new NotImplementedException();
        }
    }

    class Deneme2 : ITest
    {
        public int Deneme2Sayi { get; set; }
        public void Yazdir(string value)
        {
            throw new NotImplementedException();
        }
    }
}

//İnterface'ler bir sınıfın base olarak kullanıldıklarında class i.çinde interface gövdesi olmayan tüm üyeleri bulunmak zroundadır.
//Farklı classlardan aynı interfaceler base olarak kullanılırsa , bu interface referansı ile bu classların nesneleri temsil edilebilir. Bu sayede, farklı classların aynı interfaceleri implement etmesi durumunda, bu classların nesneleri aynı türdeymiş gibi kullanılabilir ve bu da kodun esnekliğini artırır. Örneğin, ITest interfaceni implement eden Deneme ve Deneme2 sınıfları, ITest türünde bir referansla temsil edilebilir ve bu referans üzerinden Yazdir metodunu çağırarak her iki sınıfın da aynı şekilde davranmasını sağlayabilirsiniz. Bu, polymorphism (çok biçimlilik) olarak adlandırılan bir kavramdır ve nesne yönelimli programlamada önemli bir özelliktir.
//Bu açılardan,interfaceler classlar arası kullanılan bir standart gibi düşünülebilir. Interfaceler, farklı classların aynı interfaceleri implement etmesi durumunda, bu classların nesneleri aynı türdeymiş gibi kullanılabilir ve bu da kodun esnekliğini artırır. Interfaceler, bir sınıfın belirli bir davranışı sergilemesini sağlamak için kullanılır ve bu davranışın nasıl gerçekleştirileceği konusunda herhangi bir kısıtlama getirmez. Bu sayede, farklı sınıflar aynı interfaceleri implement ederek farklı şekillerde davranabilirler, ancak yine de aynı türdeymiş gibi kullanılabilirler.
//ICollection: System.Collections namespace'inde bulunan bir arayüzdür. ICollection, bir koleksiyonun temel özelliklerini ve işlevselliğini tanımlar. ICollection arayüzü, koleksiyonun eleman sayısını, koleksiyonun boş olup olmadığını ve koleksiyona eleman ekleme, çıkarma gibi temel işlemleri gerçekleştirmek için gerekli yöntemleri içerir. ICollection arayüzü, ArrayList gibi non-generic koleksiyonlar tarafından implement edilir ve bu sayede bu koleksiyonların temel işlevselliği sağlanır. ICollection arayüzü, koleksiyonların genel davranışını tanımlayan bir sözleşme olarak hizmet eder ve farklı koleksiyon türlerinin aynı temel işlevselliği paylaşmasını sağlar.
//IEnumerable: System.Collections namespace'inde bulunan bir arayüzdür. IEnumerable, bir koleksiyonun üzerinde dolaşmak için kullanılan bir arayüzdür. IEnumerable arayüzü, koleksiyonun elemanlarını sırayla döndüren GetEnumerator() yöntemini içerir. Bu yöntem, koleksiyonun elemanlarına erişmek için kullanılan bir enumerator nesnesi döndürür. IEnumerable arayüzü, ArrayList gibi non-generic koleksiyonlar tarafından implement edilir ve bu sayede bu koleksiyonların üzerinde dolaşmak mümkün olur. IEnumerable arayüzü, koleksiyonların üzerinde dolaşmak için kullanılan bir sözleşme olarak hizmet eder ve farklı koleksiyon türlerinin aynı şekilde dolaşılmasını sağlar.
//IList: System.Collections namespace'inde bulunan bir arayüzdür. IList, bir koleksiyonun sıralı bir şekilde elemanlar içermesini sağlayan bir arayüzdür. IList arayüzü, koleksiyonun elemanlarına indeksleme yoluyla erişim sağlar ve eleman ekleme, çıkarma gibi işlemleri gerçekleştirmek için gerekli yöntemleri içerir. IList arayüzü, ArrayList gibi non-generic koleksiyonlar tarafından implement edilir ve bu sayede bu koleksiyonların sıralı bir şekilde elemanlar içermesi sağlanır. IList arayüzü, sıralı koleksiyonların temel işlevselliğini tanımlayan bir sözleşme olarak hizmet eder ve farklı koleksiyon türlerinin aynı şekilde sıralı elemanlar içermesini sağlar.
//IEnumerable, ICollection ve IList arayüzleri, koleksiyonların temel işlevselliğini tanımlayan ve farklı koleksiyon türlerinin aynı şekilde davranmasını sağlayan önemli arayüzlerdir. IEnumerable, koleksiyonun üzerinde dolaşmak için kullanılırken, ICollection koleksiyonun temel özelliklerini ve işlemlerini tanımlar. IList ise koleksiyonun sıralı bir şekilde elemanlar içermesini sağlar. Bu arayüzler, koleksiyonların esnek ve tutarlı bir şekilde kullanılmasını sağlar ve farklı koleksiyon türlerinin aynı temel işlevselliği paylaşmasını mümkün kılar.
//Generic Collections, belirli bir türde veri saklamak için tasarlanmıştır ve bu türdeki verileri güvenli bir şekilde yönetirler. Örneğin, List<T> sınıfı, belirli bir türdeki verileri saklamak için kullanılan bir generic koleksiyondur. List<int> gibi bir tanımlama yaparak sadece int türünde veriler ekleyebilir ve bu verilere güvenli bir şekilde erişebilirsiniz. Generic Collections, tip güvenliği sağlar ve performans açısından daha verimli olabilirler çünkü tür dönüşümlerine gerek kalmaz.
//Generic Collections, belirli bir türde veri saklamak için tasarlanmıştır ve bu türdeki verileri güvenli bir şekilde yönetirler. Örneğin, List<T> sınıfı, belirli bir türdeki verileri saklamak için kullanılan bir generic koleksiyondur. List<int> gibi bir tanımlama yaparak sadece int türünde veriler ekleyebilir ve bu verilere güvenli bir şekilde erişebilirsiniz. Generic Collections, tip güvenliği sağlar ve performans açısından daha verimli olabilirler çünkü tür dönüşümlerine gerek kalmaz. Generic Collections, farklı türlerde veri saklamak için aynı kodu kullanmanıza olanak tanır ve bu da kodunuzu daha esnek ve yeniden kullanılabilir hale getirir.
//Generic Class: Generic sınıflar, belirli bir türde veri saklamak ve yönetmek için tasarlanmış sınıflardır. Generic sınıflar, tür parametreleri kullanarak esnek ve yeniden kullanılabilir kod yazmanıza olanak tanır. Örneğin, Test<T> adlı bir generic sınıf tanımlayarak, T türünde iki değer saklayabilirsiniz. Bu sınıfı kullanarak int türünde bir Test nesnesi oluşturabilir ve value1 ile value2 alanlarına int değerler atayabilirsiniz. Aynı şekilde, string türünde bir Test nesnesi oluşturarak string değerler de atayabilirsiniz. Generic sınıflar, farklı türlerde veri saklamak için aynı kodu kullanmanıza olanak tanır ve bu da kodunuzu daha esnek ve yeniden kullanılabilir hale getirir.
