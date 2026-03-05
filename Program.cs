using System;

public class HelloWorld
{
public static void Main(string[] args)
{

// PS YANG TERSEDIA
int PS4 = 9;
int PS5 = 6;

// ROOM YANG TERSEDIA
int RROOM = 12;
int VIPROOM = 3;

// HARGA PS DAN ROOM PER JAM
int PS4RROOM = 5000;
int PS5RROOM = 8000;
int PS5VIPROOM = 15000;

// LIHAT MAKANAN DAN MINUMAN YANG TERSEDIA

// MAKANAN YANG TERSEDIA
int MSOTO = 5;
int MKAYAM = 5;
int MABAWANG = 5;
int MRENDANG = 5;
int MACEH = 5;
int MAGEPREK = 5;
int IGORENG = 5;

// MINUMAN NUTRISARI YANG TERSEDIA
int SORANGE = 5;
int JNIPIS = 5;
int JPERAS = 5;
int FORANGE = 5;
int MORANGE = 5;
int SMANGO = 5;
int ANGGUR = 5;
int BLEWAH = 5;
int MARKISA = 5;

// MINUMAN GOOD DAY YANG TERSEDIA
int MOCACINNO = 5;
int CNUT = 5;
int CHOCOCINNO = 5;
int FHM = 5;
int FCR = 5;
int VLATTE = 5;
int ORIGINAL = 5;

// MINUMAN AIR MINERAL YANG TERSEDIA
int AM = 5;

// PELENGKAP MIE / MAKANAN YANG TERSEDIA
int TELUR = 10;

// HARGA MAKANAN DAN MINUMAN
int Mie_kuah_atau_goreng = 8000;
int Mie_kuah_atau_goreng_telur = 12000;
int Nutrisari = 5000;
int Good_Day = 7000;
int Air_Mineral = 2000;

// VARIABEL BATAS PESAN PS 5 REGULER ROOM
int PS5BATASRROOM = 0; 

// WELCOME!!!
Console.WriteLine ("==================== RENTAL PLAYSTATION EXCLUSIVE ====================");
Console.WriteLine ("            Selamat Datang Di Rental Playstation Exclusive       ");
Console.WriteLine ("\nOPEN  = 10.00 AM");
Console.WriteLine ("CLOSE = 23.59 PM");

while (true)
{
// TAMPILAN MENU
Console.WriteLine ("\n========================= PLAYSTATION ADMIN =========================");
Console.WriteLine ("1. Lihat PS Yang Tersedia ");
Console.WriteLine ("2. Lihat ROOM Yang Tersedia ");
Console.WriteLine ("3. Pesan PS ");
Console.WriteLine ("4. Lihat Persediaan Makanan dan Minuman ");
Console.WriteLine ("5. Pesan Makanan dan Minuman ");
Console.WriteLine ("6. Keluar");

Console.WriteLine ("Pilih Opsi Yang Anda Inginkan (1/2/3/4/5/6)");
Console.Write ("Pilihan Anda = ");
int Pilihan = Convert.ToInt32(Console.ReadLine());

// PILIH OPSI MENU
switch (Pilihan)
{

// 1. PS YANG TERSEDIA
case 1:
Console.WriteLine ("\nPS Yang Tersedia");
Console.WriteLine ("PS 4 = " + PS4);
Console.WriteLine ("PS 5 = " + PS5);
break;

// 2. ROOM YANG TERSEDIA
case 2:
Console.WriteLine ("\nROOM Yang Tersedia");
Console.WriteLine ("REGULER ROOM = " + RROOM);
Console.WriteLine ("VIP ROOM     = " + VIPROOM);
break;

// 3. PESAN PS
case 3:
Console.WriteLine("\nPesan PS Yang Ingin Anda Mainkan : ");
Console.WriteLine ("1. PS 4 ");
Console.WriteLine ("2. PS 5");
Console.WriteLine ("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write ("Pilihan Anda = ");
int PPS = Convert.ToInt32(Console.ReadLine());

switch (PPS)
{

// MEMILIH PS 4
case 1:
if (PS4 > 0 && RROOM > 0)
{
Console.WriteLine ("\nAnda Memesan PS 4");
Console.Write ("Anda Ingin Bermain Berapa Jam = ");
int PS4Jam = Convert.ToInt32(Console.ReadLine());

Console.WriteLine ($"Anda Memesan PS 4 Selama {PS4Jam} Jam");
PS4--;
RROOM--;
int THPS = (PS4RROOM * PS4Jam);
Console.WriteLine ($"Jadi Total Harga = {THPS}");

if (LakukanPembayaranatauKembali())
{
LakukanPembayaran(ref THPS);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan PS 4 Tidak Tersedia");
}
break;

// MEMILIH PS 5
case 2:
if (PS5 > 0)
{
Console.WriteLine ("\nAnda Memesan PS 5");
Console.WriteLine ("Pilih ROOM Untuk Bermain");
Console.WriteLine ("1. REGULER ROOM ");
Console.WriteLine ("2. VIP ROOM ");
Console.WriteLine ("NOTE : JIKA ANDA BERMAIN PS 5 DI VIP ROOM MAKA ANDA AKAN MENDAPAT FREE MIE DAN NUTRISARI");
Console.WriteLine ("\nPilih Opsi Yang Anda Inginkan (1/2) ");
Console.Write ("Pilihan Anda = ");
int PROOM = Convert.ToInt32(Console.ReadLine());

switch (PROOM)
{

// PS 5 REGULER ROOM
case 1:
if (PS5BATASRROOM >= 3)
{
Console.WriteLine("PS 5 REGULER ROOM Tidak Tersedia");
}
else if (RROOM > 0)
{
Console.WriteLine ("Anda Bermain PS 5 di REGULER ROOM");
Console.Write ("Anda Ingin Bermain Berapa Jam = ");
int PS5RRJAM = Convert.ToInt32(Console.ReadLine());

RROOM--; 
PS5--; 
PS5BATASRROOM++;
int THPS = (PS5RROOM * PS5RRJAM);
Console.WriteLine ($"Jadi Total Harga = {THPS}");

if (LakukanPembayaranatauKembali())
{
LakukanPembayaran(ref THPS);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("PS 5 REGULER ROOM TIDAK TERSEDIA");
}
break;

// PS 5 VIP ROOM
case 2:
if (VIPROOM > 0)
{
Console.WriteLine ("Anda Bermain PS 5 di VIP ROOM ");
Console.Write ("Anda Ingin Bermain Berapa Jam = ");
int PS5VIPRJAM = Convert.ToInt32(Console.ReadLine());

VIPROOM--; 
PS5--; 
int THPS = (PS5VIPROOM * PS5VIPRJAM);
Console.WriteLine ($"Jadi Total Harga = {THPS}");
if (LakukanPembayaranatauKembali())
{
LakukanPembayaran(ref THPS);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("PS 5 VIP ROOM TIDAK TERSEDIA");
}
break;

default:
Console.WriteLine ("Pilihan Anda Tidak Valid");
break;

}
}
else
{
Console.WriteLine ("PERSEDIAAN PS 5 TIDAK TERSEDIA");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;

}
break;

bool LakukanPembayaranatauKembali()
{
Console.WriteLine("\nApakah anda ingin melanjutkan ke pembayaran atau kembali ?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke Menu Sebelumnya");
Console.Write("Pilihan Anda (1/2): ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input anda tidak valid, Kembali ke menu sebelumnya");
return false;

}
break;


static void LakukanPembayaran(ref int THPS)
{
Console.WriteLine($"\nTotal Tagihan Anda = {THPS}");
Console.WriteLine("Pilih Metode Pembayaran");
Console.WriteLine("1. Tunai");
Console.WriteLine("2. E-Wallet (Dana, OVO, Gopay)");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda: ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang = ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THPS)
{
int Kembalian = Uang - THPS;
Console.WriteLine($"Pembayaran Berhasil!!!, Kembalian Anda =  {Kembalian}");
THPS = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup, Silahkan Coba Lagi");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 087700556867");
Console.Write("Ketik 'DONE' Jika Anda Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!!!");
THPS = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal, Silahkan Coba Lagi.");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;

}
}
break;

// 4. MAKANAN DAN MINUMAN YANG TERSEDIA
case 4:
Console.WriteLine ("\nKetersediaan Makanan dan Minuman");
Console.WriteLine ("\nKetersediaan Makanan");
Console.WriteLine ("1. Mie Soto = " + MSOTO);
Console.WriteLine ("2. Mie Kari Ayam = "+ MKAYAM);
Console.WriteLine ("3. Mie Ayam Bawang = " + MABAWANG);
Console.WriteLine ("4. Mie Rendang = " + MRENDANG);
Console.WriteLine ("5. Mie Aceh = " + MACEH);
Console.WriteLine ("6. Mie Ayam Geprek = "+ MAGEPREK);
Console.WriteLine ("7. Indomie Goreng = " + IGORENG);

Console.WriteLine ("\nKetersediaan Minuman Nutrisari");
Console.WriteLine ("1. Nutrisari Sweet Orange = " + SORANGE);
Console.WriteLine ("2. Nutrisari Jeruk Nipis = "+ JNIPIS);
Console.WriteLine ("3. Nutrisari Jeruk Peras = " + JPERAS);
Console.WriteLine ("4. Nutrisari Florida Orange = " + FORANGE);
Console.WriteLine ("5. Nutrisari Milky Orange = " + MORANGE);
Console.WriteLine ("6. Nutrisari Sweet Mango = " + SMANGO);
Console.WriteLine ("7. Nutrisari Anggur = " + ANGGUR);
Console.WriteLine ("8. Nutrisari Blewah = " + BLEWAH);
Console.WriteLine ("9. Nutrisari Markisa = " + MARKISA);

Console.WriteLine ("\nKetersediaan Minuman Good Day");
Console.WriteLine ("1. Good Day Mocacinno = " + MOCACINNO);
Console.WriteLine ("2. Good Day Carrebian Nut = " + CNUT);
Console.WriteLine ("3. Good Day Chococinno = " + CHOCOCINNO);
Console.WriteLine ("4. Good Day Freeze Hazelnut Macchiato = " + FHM);
Console.WriteLine ("5. Good Day Freeze Choc'O'Range = " + FCR);
Console.WriteLine ("6. Good Day Vanilla Latte = " + VLATTE);
Console.WriteLine ("7. Good Day Original = " + ORIGINAL);

//MINUMAN AIR MINERAL
Console.WriteLine ("\nKetersediaan Minuman Air Mineral");
Console.WriteLine ("Air Mineral = " + AM);

//PELENGKAP MIE/MAKANAN
Console.WriteLine ("\nKetersediaan Telur / Pelengkap Makanan");
Console.WriteLine ("Telur = " + TELUR);
break;

// PESAN MAKANAN DAN MINUMAN                
case 5:
Console.WriteLine ("\nPesan Makanan dan Minuman");
Console.WriteLine ("1. Mie Kuah atau Mie Goreng");
Console.WriteLine ("2. Mie Kuah atau Mie Goreng + Telur");
Console.WriteLine ("3. Nutrisari");
Console.WriteLine ("4. Good Day");
Console.WriteLine ("5. Air Mineral");
Console.WriteLine ("Pilih Opsi Yang Anda Inginkan (1/2/3/4/5)");
Console.Write ("Pilihan Anda = ");
int PilihMakanan = Convert.ToInt32(Console.ReadLine());

int THMie = 0;
int Porsi ;

switch (PilihMakanan)
{

// MIE KUAH ATAU MIE GORENG
case 1:
Console.WriteLine ("\nAnda Memesan Mie Kuah atau Mie Goreng Tanpa Telur");
Console.WriteLine ("\nPilih Jenis Mie Yang Anda Inginkan ");
Console.WriteLine ("1. Mie Soto");
Console.WriteLine ("2. Mie Kari Ayam");
Console.WriteLine ("3. Mie Ayam Bawang");
Console.WriteLine ("4. Mie Rendang");
Console.WriteLine ("5. Mie Aceh");
Console.WriteLine ("6. Mie Ayam Geprek");
Console.WriteLine ("7. Indomie Goreng");
Console.WriteLine ("Pilih Opsi Mie Yang Anda Inginkan (1-7) ");
Console.Write ("Pilihan Anda = ");
int PilihanMie = Convert.ToInt32(Console.ReadLine());

Console.Write ("Berapa Porsi Yang Ingin Anda Pesan = ");
Porsi = Convert.ToInt32(Console.ReadLine());

switch (PilihanMie)
{
case 1:
if (MSOTO >= Porsi)
{

Console.WriteLine ($"Anda Memesan Mie Soto Sebanyak {Porsi} Porsi");
MSOTO -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Soto Telah Habis");
}
break;

case 2:
if (MKAYAM >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Kari Ayam Sebanyak {Porsi} Porsi");
MKAYAM -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Kari Ayam Telah Habis");
}
break;

case 3:
if (MABAWANG >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Ayam Bawang Sebanyak {Porsi} Porsi");
MABAWANG -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Ayam Bawang Telah Habis");
}
break;

case 4:
if (MRENDANG >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Rendang Sebanyak {Porsi} Porsi");
MRENDANG -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Rendang Telah Habis");
}
break;

case 5:
if (MACEH >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Aceh Sebanyak {Porsi} Porsi");
MACEH -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Aceh Telah Habis");
}
break;

case 6:
if (MAGEPREK >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Ayam Geprek Sebanyak {Porsi} Porsi");
MAGEPREK -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Ayam Geprek Telah Habis");
}
break;

case 7:
if (IGORENG >= Porsi )
{
Console.WriteLine ($"Anda Memesan Indomie Goreng Sebanyak {Porsi} Porsi");
IGORENG -= Porsi;
THMie = Mie_kuah_atau_goreng * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMie}");
if (PembayaranMieatauKembali())
{
PembayaranMie(ref THMie);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Indomie Goreng Telah Habis");
}
break;

default:
Console.WriteLine ("Pilihan Anda Tidak Valid"); 
break;

bool PembayaranMieatauKembali()
{
Console.WriteLine("\nApakah Anda ingin melanjutkan ke pembayaran atau kembali?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke Menu Sebelumnya");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda (1/2): ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input tidak valid, Kembali ke menu sebelumnya.");
return false;

}
break;

static void PembayaranMie(ref int THMie)
{
Console.WriteLine($"\nTotal Tagihan Anda: {THMie}");
Console.WriteLine("Pilih Metode Pembayaran");
Console.WriteLine("1. Tunai");
Console.WriteLine("2. E-Wallet (Dana, OVO, Gopay)");
Console.Write("Pilihan Anda: ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang: ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THMie)
{
int Kembalian = Uang - THMie;
Console.WriteLine($"Pembayaran Berhasil!!! Kembalian Anda = {Kembalian}");
THMie = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup, Silahkan Coba Lagi.");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 087700556867.");
Console.Write("Ketik 'DONE' Jika Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!!!");
THMie = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal, Silahkan Coba Lagi.");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;

}
}
break;

}
break;

int THMTelur = 0;

// MIE KUAH / MIE GORENG + TELUR
case 2:
Console.WriteLine ("\nAnda Memesan Mie Kuah atau Mie Goreng + Telur");
Console.WriteLine ("\nPilih Jenis Mie Yang Anda Inginkan");
Console.WriteLine ("1. Mie Soto");
Console.WriteLine ("2. Mie Kari Ayam");
Console.WriteLine ("3. Mie Ayam Bawang");
Console.WriteLine ("4. Mie Rendang");
Console.WriteLine ("5. Mie Aceh");
Console.WriteLine ("6. Mie Ayam Geprek");
Console.WriteLine ("7. Indomie Goreng");
Console.WriteLine ("Pilih Opsi Mie Yang Anda Inginkan (1-7)");
Console.Write ("Pilihan Anda = ");
PilihanMie = Convert.ToInt32(Console.ReadLine());

Console.Write ("Berapa Porsi Yang Ingin Anda Pesan = ");
Porsi = Convert.ToInt32(Console.ReadLine());

switch (PilihanMie)
{
case 1:
if (MSOTO >= Porsi && TELUR >= Porsi)
{
Console.WriteLine ($"Anda Memesan Mie Soto Sebanyak {Porsi} Porsi");
MSOTO -= Porsi;
TELUR -= Porsi;
THMTelur= Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Soto atau Telur Telah Habis");
}
break;

case 2:
if (MKAYAM >= Porsi && TELUR >= Porsi)
{
Console.WriteLine ($"Anda Memesan Mie Kari Ayam Sebanyak {Porsi} Porsi");
MKAYAM -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Kari Ayam atau Telur Telah Habis");
}
break;

case 3:
if (MABAWANG >= Porsi && TELUR >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Ayam Bawang Sebanyak {Porsi} Porsi");
MABAWANG -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Ayam Bawang atau Telur Telah Habis");
}
break;

case 4:
if (MRENDANG >= Porsi && TELUR >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Rendang Sebanyak {Porsi} Porsi");
MRENDANG -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Rendang atau Telur Telah Habis");
}
break;

case 5:
if (MACEH >= Porsi && TELUR >= Porsi)
{
Console.WriteLine ($"Anda Memesan Mie Aceh Sebanyak {Porsi} Porsi");
MACEH -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Aceh atau Telur Telah Habis");
}
break;

case 6:
if (MAGEPREK >= Porsi && TELUR >= Porsi )
{
Console.WriteLine ($"Anda Memesan Mie Ayam Geprek Sebanyak {Porsi} Porsi");
MAGEPREK -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}

}
else
{
Console.WriteLine ("Persediaan Mie Ayam Geprek atau Telur Telah Habis");
}
break;

case 7:
if (IGORENG >= Porsi && TELUR >= Porsi )
{
Console.WriteLine ($"Anda Memesan Indomie Goreng Sebanyak {Porsi} Porsi");
IGORENG -= Porsi;
TELUR -= Porsi;
THMTelur = Mie_kuah_atau_goreng_telur * Porsi;
Console.WriteLine ($"Jadi Total Harga = {THMTelur}");
if (PembayaranTeluratauKembali())
{
PembayaranTelur(ref THMTelur);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Indomie Goreng atau Telur Telah Habis");
}
break;

default:
Console.WriteLine ("Pilihan Anda Tidak Valid"); 
break;

bool PembayaranTeluratauKembali()
{
Console.WriteLine("\nApakah Anda ingin melanjutkan ke pembayaran atau kembali ?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke Menu Sebelumnya");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda (1/2): ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input tidak valid. Kembali ke menu sebelumnya.");
return false;
}
break;

static void PembayaranTelur(ref int THMTelur)
{
Console.WriteLine($"\nTotal Tagihan Anda: {THMTelur}");
Console.WriteLine("Pilih Metode Pembayaran");
Console.WriteLine("1. Tunai");
Console.WriteLine("2. E-Wallet (Dana, OVO, Gopay)");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda: ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang: ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THMTelur)
{
int Kembalian = Uang - THMTelur;
Console.WriteLine($"Pembayaran Berhasil! Kembalian Anda: {Kembalian}");
THMTelur = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup. Silakan Coba Lagi.");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 081234567890.");
Console.Write("Ketik 'DONE' Jika Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!");
THMTelur = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal. Silakan Coba Lagi.");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;
}
}
break;

}
break;

int THNutrisari = 0;

// NUTRISARI           
case 3:
Console.WriteLine ("\nAnda Memesan Nutrisari");
Console.WriteLine ("\nPilih Rasa Nutrisari:");
Console.WriteLine ("1. Sweet Orange");
Console.WriteLine ("2. Jeruk Nipis");
Console.WriteLine ("3. Jeruk Peras");
Console.WriteLine ("4. Florida Orange");
Console.WriteLine ("5. Milky Orange");
Console.WriteLine ("6. Sweet Mango");
Console.WriteLine ("7. Anggur");
Console.WriteLine ("8. Blewah");
Console.WriteLine ("9. Markisa");
Console.WriteLine ("Pilih Rasa Nutrisari Yang Anda Inginkan (1-9)");
Console.Write ("Pilihan Anda = ");
int PRNutrisari = Convert.ToInt32(Console.ReadLine());

Console.Write ("Berapa Gelas Yang Ingin Anda Pesan = ");
int JumlahGelasNutrisari = Convert.ToInt32(Console.ReadLine());

switch (PRNutrisari)
{
case 1:
if (SORANGE >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Sweet Orange Sebanyak {JumlahGelasNutrisari} Gelas");
SORANGE -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}

}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Sweet Orange Telah Habis");
}
break;

case 2:
if (JNIPIS >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Jeruk Nipis Sebanyak {JumlahGelasNutrisari} Gelas");
JNIPIS -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Jeruk Nipis Telah Habis");
}
break;

case 3:
if (JPERAS >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Jeruk Peras Sebanyak {JumlahGelasNutrisari} Gelas");
JPERAS -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Jeruk Peras Telah Habis");
}
break;

case 4:
if (FORANGE >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Florida Orange Sebanyak {JumlahGelasNutrisari} Gelas");
FORANGE -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Florida Orange Telah Habis");
}
break;

case 5:
if (MORANGE >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Milky Orange Sebanyak {JumlahGelasNutrisari} Gelas");
MORANGE -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Milky Orange Telah Habis");
}
break;

case 6:
if (SMANGO >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Sweet Mango Sebanyak {JumlahGelasNutrisari} Gelas");
SMANGO -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Sweet Mango Telah Habis");
}
break;

case 7:
if ( ANGGUR >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Sweet Orange Sebanyak {JumlahGelasNutrisari} Gelas");
ANGGUR -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Anggur Telah Habis");
}
break;

case 8:
if (BLEWAH >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Blewah Sebanyak {JumlahGelasNutrisari} Gelas");
BLEWAH -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Blewah Telah Habis");
}
break;

case 9:
if (MARKISA >= JumlahGelasNutrisari)
{
Console.WriteLine ($"Anda memesan Nutrisari rasa Markisa Sebanyak {JumlahGelasNutrisari} Gelas");
MARKISA -= JumlahGelasNutrisari;
THNutrisari = Nutrisari * JumlahGelasNutrisari;
Console.WriteLine ($"Jadi Total Harga = {THNutrisari}");
if (PembayaranNutrisariatauKembali())
{
PembayaranNutrisari(ref THNutrisari);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya.");
}
}
else
{
Console.WriteLine ("Persediaan Nutrisari rasa Markisa Telah Habis");
}
break;

default:
Console.WriteLine ("Pilihan Anda Tidak Valid"); 
break;

bool PembayaranNutrisariatauKembali()
{
Console.WriteLine("\nApakah Anda ingin melanjutkan ke pembayaran atau kembali?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke Menu Sebelumnya");
Console.Write("Pilihan Anda (1/2): ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input tidak valid. Kembali ke menu sebelumnya.");
return false;
}
break;


static void PembayaranNutrisari (ref int THNutrisari)
{
Console.WriteLine($"\nTotal Tagihan Anda: {THNutrisari}");
Console.WriteLine("Pilih Metode Pembayaran");
Console.WriteLine("1. Tunai");
Console.WriteLine("2. E-Wallet (Dana, OVO, Gopay)");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda = ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang: ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THNutrisari)
{
int Kembalian = Uang - THNutrisari;
Console.WriteLine($"Pembayaran Berhasil!!!, Kembalian Anda: {Kembalian}");
THNutrisari = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup. Silakan Coba Lagi.");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 087700556867.");
Console.Write("Ketik 'DONE' Jika Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!!!");
THNutrisari = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal, Silahkan Coba Lagi.");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;
}
}
break;

}
break;


int THGoodDay = 0;
// GOOD DAY
case 4:
Console.WriteLine ("\nAnda Memesan Good Day");
Console.WriteLine ("\nPilih Varian Good Day:");
Console.WriteLine ("1. Mocacinno");
Console.WriteLine ("2. Carrebian Nut");
Console.WriteLine ("3. Chococinno");
Console.WriteLine ("4. Freeze HazelNut Macchiato");
Console.WriteLine ("5. Freeze Choc'O'Range");
Console.WriteLine ("6. Vanilla Latte");
Console.WriteLine ("7. Original");
Console.WriteLine ("Pilih Varian Good Day Yang Anda Inginkan (1-7)");
Console.Write ("Pilihan Anda = ");
int PGoodDay = Convert.ToInt32(Console.ReadLine());

Console.Write ("Berapa Gelas Yang Ingin Anda Pesan = ");
int JumlahGelasGoodDay = Convert.ToInt32(Console.ReadLine());

Console.WriteLine ("1. Hangat");
Console.WriteLine ("2. Dingin");
Console.WriteLine ("Pilih Penyajian Yang Anda Inginkan (1/2)");
Console.Write ("Pilihan Anda = ");
int PPenyajian = Convert.ToInt32(Console.ReadLine());
string Penyajian = PPenyajian == 1 ? "Hangat" : "Dingin";

switch (PGoodDay)
{
case 1:
if (MOCACINNO >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Mocacinno Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
MOCACINNO -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Mocacinno Telah Habis");
}
break;

case 2:
if (CNUT >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Carrebian Nut Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
CNUT -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Carrebian Nut Telah Habis");
}
break;

case 3:
if (CHOCOCINNO >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Chococinno Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
CHOCOCINNO -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Chococinno Telah Habis");
}
break;       


case 4:
if (FHM >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Freeze HazelNut Macchiato Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
MOCACINNO -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Freeze HazelNut Macchiato Telah Habis");
}
break;     

case 5:
if (FCR >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Freeze Choc'O'Range Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
FCR -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Freeze Choc'O'Range Telah Habis");
}
break;

case 6:
if (VLATTE >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Vanilla Latte Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
VLATTE -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Vanilla Latte Telah Habis");
}
break;                                               

case 7:
if (ORIGINAL >= JumlahGelasGoodDay)
{
Console.WriteLine ($"Anda memesan Good Day rasa Original Sebanyak {JumlahGelasGoodDay} Gelas ({Penyajian})");
ORIGINAL -= JumlahGelasGoodDay;
THGoodDay = Good_Day * JumlahGelasGoodDay;
Console.WriteLine ($"Jadi Total Harga = {THGoodDay}");
if (PembayaranGoodDayatauKembali())
{
PembayaranGoodDay(ref THGoodDay);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Good Day Original Telah Habis");
}
break;

default: 
Console.WriteLine ("Pilihan Anda Tidak Valid");
break;

bool PembayaranGoodDayatauKembali()
{
Console.WriteLine("\nApakah Anda ingin melanjutkan ke pembayaran atau kembali?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke Menu Sebelumnya");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda = ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input tidak valid, Kembali ke menu sebelumnya");
return false;
}
break;

static void PembayaranGoodDay(ref int THGoodDay)
{
Console.WriteLine($"\nTotal Tagihan Anda: {THGoodDay}");
Console.WriteLine("Pilih Metode Pembayaran");
Console.WriteLine("1. Tunai");
Console.WriteLine("2. E-Wallet (Dana, OVO, Gopay)");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda: ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang: ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THGoodDay)
{
int Kembalian = Uang - THGoodDay;
Console.WriteLine($"Pembayaran Berhasil!!! Kembalian Anda =  {Kembalian}");
THGoodDay = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup. Silakan Coba Lagi.");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 087700556867.");
Console.Write("Ketik 'DONE' Jika Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!!!");
THGoodDay = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal, Silahkan Coba Lagi");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;
}
}
break;

}
break;

int THAirMineral = 0;
// AIR MINERAL
case 5:
Console.WriteLine ("\nAnda Memesan Air Mineral");
Console.Write ("Berapa Botol Yang Ingin Anda Pesan = ");
int JumlahBotolAirMineral = Convert.ToInt32(Console.ReadLine());

if (AM >= JumlahBotolAirMineral)
{
Console.WriteLine ($"Anda Memesan Air Mineral Sebanyak {JumlahBotolAirMineral} Botol");

AM -= JumlahBotolAirMineral;
int THAMineral = Air_Mineral * JumlahBotolAirMineral;
Console.WriteLine ($"Jadi Total Harga = {THAMineral}");
if (PembayaranAirMineralatauKembali())
{
PembayaranAirMineral(ref THAMineral);
}
else
{
Console.WriteLine("Kembali ke menu sebelumnya");
}
}
else
{
Console.WriteLine ("Persediaan Air Mineral Telah Habis");
}
break;

bool PembayaranAirMineralatauKembali()
{
Console.WriteLine("\nApakah Anda ingin melanjutkan ke pembayaran atau kembali?");
Console.WriteLine("1. Lanjut ke Pembayaran");
Console.WriteLine("2. Kembali ke menu sebelumnya");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write("Pilihan Anda = ");

if (int.TryParse(Console.ReadLine(), out int pilihan))
{
return pilihan == 1;
}
Console.WriteLine("Input tidak valid, Kembali ke menu sebelumnya");
return false;
}
break;

static void PembayaranAirMineral(ref int THAMineral)
{
Console.WriteLine ($"\nTotal Tagihan Anda: {THAMineral}");
Console.WriteLine ("Pilih Metode Pembayaran");
Console.WriteLine ("1. Tunai");
Console.WriteLine ("2. E-Wallet (Dana, OVO, Gopay)");
Console.WriteLine("Pilih Opsi Yang Anda Inginkan (1/2)");
Console.Write ("Pilihan Anda =  ");
int Metode = Convert.ToInt32(Console.ReadLine());

switch (Metode)
{
case 1:
Console.Write("Masukkan Jumlah Uang: ");
int Uang = Convert.ToInt32(Console.ReadLine());
if (Uang >= THAMineral)
{
int Kembalian = Uang - THAMineral;
Console.WriteLine($"Pembayaran Berhasil!!!, Kembalian Anda = {Kembalian}");
THAMineral = 0; // Reset tagihan
}
else
{
Console.WriteLine("Uang Anda Tidak Cukup, Silahkan Coba Lagi.");
}
break;

case 2:
Console.WriteLine("Transfer ke Nomor E-Wallet: 087700556867");
Console.Write("Ketik 'DONE' Jika Sudah Membayar: ");
string Konfirmasi = Console.ReadLine();
if (Konfirmasi.ToUpper() == "DONE")
{
Console.WriteLine("Pembayaran Berhasil!!!");
THAMineral = 0; // Reset tagihan
}
else
{
Console.WriteLine("Pembayaran Gagal, Silahkan Coba Lagi");
}
break;

default:
Console.WriteLine("Pilihan Anda Tidak Valid");
break;
}
}
break;

}
break;

case 6:
Console.WriteLine("Terimakasih Telah Menggunakan Layanan kami di RENTAL PLAYSTATION EXCLUSIVE ");
return;

default: Console.WriteLine("Pilihan Anda Tidak Valid"); 
break;

}
}
}
}