double hitungLuasLingkaran(double jari, double pi = 3.14)
{
    return pi * jari * jari;
}

double hitungLuasPersegi(double sisi)
{
    return sisi * sisi;
}

double hitungLuasPersegiPanjang(double panjang, double lebar)
{
    return panjang * lebar;
}

double hitungLuasSegitiga(double alas, double tinggi)
{
    return 0.5 * tinggi * alas;
}

Console.WriteLine(hitungLuasLingkaran(4));
Console.WriteLine(hitungLuasPersegi(6));
Console.WriteLine(hitungLuasPersegiPanjang(8, 2));
Console.WriteLine(hitungLuasPersegiPanjang(2, 4));
