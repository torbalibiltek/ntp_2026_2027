using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static int[] kuponOlustur()
        { int[] sayilar = { 0, 0, 0, 0, 0, 0 };
           while (true)
            {
                Random rastgele = new Random();
                int sayi = rastgele.Next(1, 50);
                if (!(sayilar.Contains(sayi)))
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        if (sayilar[i] == 0)
                        {
                            sayilar[i] = sayi;
                            break;
                        }
                    }
                }
                if (!(sayilar.Contains(0)))
                    return sayilar;
            }
        }
            static void Main(string[] args)
            {
                int[] kuponum = kuponOlustur();
            //int[] kuponum = { 1, 2, 3, 4, 5, 6};
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine(kuponum[i]);

            }
            int[] kuponum2 = new int[] {8,45,32,25,14,2};


        }
        }
    }
