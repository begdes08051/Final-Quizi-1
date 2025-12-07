using System.Security.AccessControl;

namespace finalquizi1
{
    internal class Program
    {
        static int baslangic = 0;
        static int bitis = 0;
        static int ciftSayisi (int baslangic, int bitis)
        {
            Console.Write("Başlangıç değerini giriniz: ");
            baslangic = Convert.ToInt32(Console.ReadLine());
            Console.Write("Bitiş değerini giriniz: ");
            bitis = Convert.ToInt32(Console.ReadLine());

            if (baslangic > bitis)
            {
                int temp = bitis;
                bitis = baslangic;

                baslangic = temp;
            }

            int sayac = 0;
            int sayi;

            for (; baslangic <= bitis; bitis--)
            {
                if (bitis % 2 == 0)
                {
                    sayac++;
                }
            }

            Console.WriteLine("Çift sayı adedi: " + sayac);
            return sayac;
        }
        static void Main(string[] args)
        {
            ciftSayisi(baslangic, bitis);
        }

        
    }
}
