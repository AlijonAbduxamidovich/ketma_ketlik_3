using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ketma_ketlik_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////1. Tub sonlar: Foydalanuvchidan kiritilgan sonning tub son ekanligini tekshiruvchi dastur tuzing.Agar kiritilgan son tub bo'lsa, "Tub" degan xabar chiqaring, aks holda "Tub emas" degan xabar chiqaring. 
            ////Input = 7;
            ////Output = “Tub”

            //int input = int.Parse(Console.ReadLine());
            //string output = "tub";

            //for (int i = 2; i < input; i++)
            //{
            //    if (input % i == 0)
            //    {
            //        output = "tub emas";
            //        break;
            //    }
            //}
            //Console.WriteLine(output);



            ////2. Bo'luvchisiz sonlar: Foydalanuvchidan son qabul qilib, shu sonni 2 dan boshlab 10 gacha bo'lgan bo'luvchilarini hisoblovchi dastur yozing. Natijani ekranga chiqaring. Input = 20; 
            ////Output = "Bo'luvchilari: 2, 4, 5, 10"

            //int input = int.Parse(Console.ReadLine());
            //List<int> outputs = new List<int>();

            //for (int i = 2; i <= 10; i++)
            //    if (input % i == 0) outputs.Add(i);

            //string result = "";

            //foreach (int i in outputs)
            //{
            //    result += i+", ";
            //}

            //Console.WriteLine(result.Substring(0,result.Length-2));



            ////3. Daraja hisoblash: Foydalanuvchidan son va uning darajasini qabul qilib, berilgan sonni berilgan darajaga ko'taradigan dastur tuzing. Daraja musbat butun son bo'lishi kerak. 
            ////Input = 3, 4;
            ////Output = 81

            //int input = int.Parse(Console.ReadLine());
            //int daraja = int.Parse(Console.ReadLine());
            //Console.WriteLine(Math.Pow(input, daraja));


            ////4. Harajatlar to'plamini hisoblash: Foydalanuvchidan bir nechta to'plam miqdorlar kiritilgan holda, ularni qo'shib yig'indisini hisoblovchi dastur yozing va natijani ekranga chiqaring. 
            ////Input = [150, 230, 80, 120];
            ////Output = 580

            //int[] sonlar = { 123, 123, 111, 111, 100 };
            //int sum = 0;
            //foreach (int i in sonlar) sum += i;
            //Console.WriteLine(sum);



            ////5. Armstrong sonlar: Foydalanuvchidan son qabul qilib, shu sonni Armstrong son ekanligini aniqlang.Armstrong son, raqamlarining darajasiga mos keladigan sonlardir. Masalan:
            ////Input = 153;
            ////Output = "153 Armstrong son"
            ////153 raqamining raqamlarini darajaga olib, o'lchamalarga ko'paytirib qo'ygan holda, 1^3 + 5^3 + 3^3 = 1 + 125 + 27 = 153 bo'ladi.Bu sababli, 153 raqami Armstrong son hisoblanadi.

            //int input = int.Parse(Console.ReadLine());
            //int test = input;
            //List<int> list = new List<int>();

            //while (input / 10 != 0)
            //{
            //    list.Add(input % 10);
            //    input /= 10;
            //}
            //list.Add(input);

            //double  test2 =0;

            //foreach (int x in list)
            //{
            //    test2 += Math.Pow(Convert.ToDouble(x),Convert.ToDouble(list.Count));
            //}

            //if(test2 == test) Console.WriteLine($"{test} Armstrong son");
            //else Console.WriteLine($"{test} Armstrong son emas");



            //Sifatli bo'luvchilar: Foydalanuvchidan son qabul qilib, shu sonni nechta sifatli bo'luvchilarini hisoblang. Sifatli bo'luvchilar, faqat bittadan o'zidan keyincha bo'lan sonlar hisoblanadi. Masalan: 
            //Input = 20;
            //Output = 4
            //20 raqamining sifatli bo'luvchilari 1, 2, 4, va 5 sonlari hisoblanadi.

            Console.Write("Son: ");
            int n = int.Parse(Console.ReadLine());

            List<int> boluvchilar = new List<int>();

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                    boluvchilar.Add(i);
            }

            boluvchilar.Sort();

            HashSet<int> sifatli = new HashSet<int>();

            for (int i = 0; i < boluvchilar.Count - 1; i++)
            {
                if (boluvchilar[i + 1] - boluvchilar[i] == 1)
                {
                    sifatli.Add(boluvchilar[i]);
                    sifatli.Add(boluvchilar[i + 1]);
                }
            }

            Console.WriteLine("Soni: " + sifatli.Count);
            Console.WriteLine("Ro'yxat: " + string.Join(", ", sifatli));
        }
    }
}
