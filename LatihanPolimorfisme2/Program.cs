


using System.Reflection.Metadata.Ecma335;

class MetodePembayaran
{
    public virtual void Bayar(int jumlah)
    {
        Console.WriteLine($"Pembayaran kamu sedang di proses: " + jumlah + "ke nomor 1234554321");
    }
   
}
class BankTransfer : MetodePembayaran
    {
        public override void Bayar(int jumlah)
        {
            Console.WriteLine($"Pembayaraan anda melalui Transfer: " + jumlah);
        }
    }
class EWallet : MetodePembayaran
    {
        public override void Bayar(int jumlah)
        {
            Console.WriteLine($"Pembayaran anda melalui E-wallet: " + jumlah);
        }
    }
class KartuKredit : MetodePembayaran
    {
        public override void Bayar(int jumlah)
        {
            Console.WriteLine($"Pembayaran anda melalui Kartu kredit: " + jumlah);
        }
    }
     class Program
     {
        static void Main()
        {
           
            
                Console.WriteLine("-----Simulasi Checkout-----");
                Console.WriteLine("Pilih metode: ");
                Console.WriteLine("1. Bank Transfer \n2. E-Wallet \n3. Kartu kredit");
                

                Console.Write("Silahkan pilih: ");
                int pilihan = int.Parse(Console.ReadLine());

                MetodePembayaran metode = null;
            int jumlah = 1000000;

            switch (pilihan)
            { 
              
                case 1:
                    metode = new BankTransfer();
                    break;
                case 2:
                    metode = new EWallet();
                    break;
                case 3:
                    metode = new KartuKredit();
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid");
                    break;
            }


          metode.Bayar(jumlah);
        } 

     }