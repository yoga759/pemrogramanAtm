using System.ComponentModel.Design;

string pil_menu,running;
int pin = 21343;
decimal saldo = 1000000000;
int kesempatan = 0;
bool ulang = true;


Console.WriteLine("** SELAMAT DATANG DI ATM INDONESIA **");

while (kesempatan < 3)
{
    Console.Write("Masukkan pin anda:");
    pin = int.Parse(Console.ReadLine());

    if (pin == 21343)
    {
        Console.WriteLine("Login Berhasil,Silakan Masuk");


        do
        {
            Console.WriteLine("== Pilihan Menu");
            Console.WriteLine("A - Cek saldo");
            Console.WriteLine("B - Tarik tunai");
            Console.WriteLine("C - Setor tunai");
            Console.WriteLine("D - Cek data");
            Console.WriteLine("E - Keluar");
            Console.WriteLine(" Masukkan pilihan anda: (A/B/C/D/E)?");
            pil_menu = Console.ReadLine().Trim().ToUpper();

            switch (pil_menu)
            {
                case "A":
                    Console.WriteLine("Saldo anda saat ini: Rp 1.000.000.000");
                    break;
                case "B":
                    Console.Write("Masukkan jumlah yang ingin ditarik: Rp  ");
                    decimal tarik = Convert.ToDecimal(Console.ReadLine());
                    if (tarik % 50000 != 0)
                    {
                        Console.WriteLine("ATM hanya mengeluarkan kelipatan: Rp 50000");
                    }
                    else if (tarik == saldo)
                    {
                        Console.WriteLine("Saldo tidak mencukupi");
                    }
                    else
                    {
                        saldo -= tarik;
                        Console.WriteLine($"Tarik tunai berhasil! Sisa saldo anda:Rp {saldo}");
                    }
                    break;
                case "C":
                    Console.Write("Masukkan jumlah yang ingin ditarik: Rp");
                    decimal setor = Convert.ToDecimal(Console.ReadLine());

                    saldo -= setor;
                    Console.WriteLine($"Setor tunai berhasil! Sisa saldo anda: Rp{saldo}");
                    break;
                case "D":
                    Console.WriteLine("Nama Pengguna: AHMADA YOGA P.N.H");
                    Console.WriteLine("Nomor ID: 854630347");
                    Console.WriteLine("Sandi ATM:21343 ");
                    Console.WriteLine("Dibuat pada tanggal: 20,8,2009");
                    break;
                case "E":
                    Console.WriteLine("=================================");
                    Console.WriteLine("TERIMAKASIH TELAH DATANG KEMARI");
                    Console.WriteLine("=================================");
                    return;

                default:
                    Console.WriteLine("Pilihan tidak valid - -");
                    break;
            }
            


        }
        while (ulang);
        break;
    }
    else if (kesempatan !< 3)
    {
        kesempatan++;
        Console.WriteLine("Pin anda salah silakan coba lagi");
    }
    else
    {
        kesempatan--;
        Console.WriteLine("Kesempatan anda telah habis silakan coba besok lagi!!");
        return;
        
       
    }
    
        
        
    



}

