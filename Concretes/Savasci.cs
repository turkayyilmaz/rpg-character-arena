using rpp_game.Abstracts;

namespace rpp_game.Concretes;

public class Savasci : Karakter
{
    public Savasci(string isim, int can) : base(isim, can)
    {
        
    }
    // Çok Biçimlilik (Polymorphism) burada devreye giriyor
    // karakter sınıfındaki bu ezilen metod farklı sınıflarda farklı işlevlerde kullanımlası
    // polymorphism'dir.
    public override void Saldir()
    {
        Console.WriteLine($"{Isim} kılıcını savurdu. Güncel can değeri: {Can}");
    }
}