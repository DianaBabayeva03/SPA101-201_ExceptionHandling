using System;
using System.Data;

namespace exceptionHandlinggg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                DaxilEt();
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("emeliyyat tamamlandi");
            }
        }

        //istifadeciden iki eded alsin ve bolme emeliyyatini yerine yetirsin.
        //0a bolmek olmasin
        //herf daxil etmek olmasin
        static int ededDaxilEt()
        {
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());

            return a / b;
        }

        //istifadeciden 1 eded al, eger 0-dan kicikdirse mene xeta mesaji qaytarsin ki,
        //"eded 0-dan kicik ola bilmez"
        //eks halda da mene kvadratini hesablasin

        static void kvadrathesabla()
        {
            int a = Convert.ToInt32(Console.ReadLine());
            if (a < 0)
            {
                throw new Exception("eded sifirdan kicik ola bilmez");
            }
            else
            {
                Console.WriteLine(a * a);
            }
        }

        //5 elementden ibaret bir array yaradin.
        //istifadeciden bir index alin(0-4)
        //sonra hemin indexdeki elementi ekrana cixarsin
        //amma:
        //eger istifadeci eded evezine herf daxile etse -FormatException
        //eger sehv index daxil etse - IndexOutOfRangeException
        //finally blokunda ise "emeliyyat tamamlandi" yazilsin
        static void IndexDaxilEt()
        {
            int[] arr = { 1, 2, 3, 4, 5 };
            int index = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(arr[index]);
        }

        //istifadechiden bank balansini ve chekeceyi meblegi daxil etmesini iste
        //eger istifadechi mebleg yerine herf daxil ederse - FormatException
        //eger mebleg balansdan coxdursa - throw new Exception("mebleg balansdan coxdur);
        //eks halda balansdan meblegi cix ve neticeni ekrana yazdir
        //finally hissesinde "emeliyyat bitdi"
        static void DaxilEt()
        {
            Console.WriteLine("balansi daxil edin:");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("meblegi daxil edin:");
            int b = Convert.ToInt32(Console.ReadLine());
            if (a <b)
            {
                throw new Exception("mebleg balansdan coxdur");
            }
            else
            {
                Console.WriteLine(a - b);
            }
        }
    }
}
