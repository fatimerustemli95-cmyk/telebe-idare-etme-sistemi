using System;
using System.Collections.Generic;

namespace TelebeMuellimSistemi
{
  
    class Muellim
    {
        public string Ad { get; set; }
        public string Fenn { get; set; }

        public Muellim(string ad, string fenn)
        {
            Ad = ad;
            Fenn = fenn;
        }
    }

   
    class Telebe
    {
        public string Ad { get; set; }
        public List<int> Qiymetler { get; set; }

        public Telebe(string ad)
        {
            Ad = ad;
         
        }

        public void QiymetElaveEt(int qiymet)
        {
            Qiymetler.Add(qiymet);
        }

        public void MelumatGoster()
        {
            Console.WriteLine($"Tələbə: {Ad}");
            Console.Write("Qiymətlər: ");
            foreach (var q in Qiymetler)
            {
                Console.Write(q + " ");
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
         
            Muellim muellim = new Muellim("Kamran Əliyev", "Proqramlaşdırma");
            Console.WriteLine($"Müəllim: {muellim.Ad}, Fənn: {muellim.Fenn}\n");

           
            Telebe telebe = new Telebe("Aysel Məmmədova");

            telebe.QiymetElaveEt(85);
            telebe.QiymetElaveEt(92);
  
            telebe.MelumatGoster();

          
            Console.ReadLine()
        }
    }
}