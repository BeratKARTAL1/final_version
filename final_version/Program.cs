using System;
using System.Collections.Generic;

namespace InterfacePaymentApp
{
    interface IOdeme
    {
        string OdemeNo { get; set; }
        DateTime Tarih { get; set; }

        void OdemeYap(decimal tutar);
        void FisYazdir();
        decimal KomisyonHesapla(decimal tutar);
    }


    interface IIade
    {
        void IadeEt(decimal tutar);
    }


    class KrediKarti : IOdeme, IIade
    {
        public string OdemeNo { get; set; }
        public DateTime Tarih { get; set; }


        public void OdemeYap(decimal tutar)
        {
            Console.WriteLine($"Kredi kartı ile {tutar} TL ödeme yapıldı.");
        }


        public void FisYazdir()
        {
            Console.WriteLine($"Kredi kartı fişi yazdırıldı. No: {OdemeNo}");
        }


        public decimal KomisyonHesapla(decimal tutar)
        {
            return tutar * 0.05m;
        }


        public void IadeEt(decimal tutar)
        {
            Console.WriteLine($"{tutar} TL kredi kartına iade edildi.");
        }
    }



    class Havale : IOdeme, IIade
    {
        public string OdemeNo { get; set; }
        public DateTime Tarih { get; set; }


        public void OdemeYap(decimal tutar)
        {
            Console.WriteLine($"Havale ile {tutar} TL ödeme yapıldı.");
        }


        public void FisYazdir()
        {
            Console.WriteLine($"Havale dekontu yazdırıldı. No: {OdemeNo}");
        }


        public decimal KomisyonHesapla(decimal tutar)
        {
            return tutar * 0.02m;
        }


        public void IadeEt(decimal tutar)
        {
            Console.WriteLine($"{tutar} TL havale iadesi yapıldı.");
        }
    }



    class Nakit : IOdeme
    {
        public string OdemeNo { get; set; }
        public DateTime Tarih { get; set; }


        public void OdemeYap(decimal tutar)
        {
            Console.WriteLine($"Nakit olarak {tutar} TL ödeme alındı.");
        }


        public void FisYazdir()
        {
            Console.WriteLine($"Nakit fişi yazdırıldı. No: {OdemeNo}");
        }


        public decimal KomisyonHesapla(decimal tutar)
        {
            return 0;
        }
    }



    class OdemeService
    {
        private List<IOdeme> odemeler = new List<IOdeme>();


        public void OdemeEkle(IOdeme odeme)
        {
            odemeler.Add(odeme);
        }


        public void TumOdemeleriGoster()
        {
            Console.WriteLine("\n--- Ödeme Listesi ---");

            foreach (IOdeme odeme in odemeler)
            {
                odeme.FisYazdir();
            }
        }


        public void ToplamKomisyonGoster(decimal tutar)
        {
            Console.WriteLine("\n--- Komisyonlar ---");

            foreach (IOdeme odeme in odemeler)
            {
                Console.WriteLine(
                    odeme.GetType().Name +
                    " komisyon: " +
                    odeme.KomisyonHesapla(tutar)
                );
            }
        }
    }



    internal class Program
    {
        static void Main(string[] args)
        {

            OdemeService service = new OdemeService();


            KrediKarti kredi = new KrediKarti()
            {
                OdemeNo = "KK001",
                Tarih = DateTime.Now
            };


            Havale havale = new Havale()
            {
                OdemeNo = "HV001",
                Tarih = DateTime.Now
            };


            Nakit nakit = new Nakit()
            {
                OdemeNo = "NK001",
                Tarih = DateTime.Now
            };



            service.OdemeEkle(kredi);
            service.OdemeEkle(havale);
            service.OdemeEkle(nakit);



            kredi.OdemeYap(5000);
            havale.OdemeYap(3000);
            nakit.OdemeYap(1000);



            service.TumOdemeleriGoster();


            service.ToplamKomisyonGoster(1000);



            kredi.IadeEt(500);
            havale.IadeEt(300);



            Console.ReadLine();
        }
    }
}