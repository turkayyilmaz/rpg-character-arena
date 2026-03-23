using rpp_game.Abstracts;

namespace rpp_game.Concretes;

public class Buyucu : Karakter
{
    public Buyucu(string isim, int can) : base(isim, can)
    {
        
    }
    public override void Saldir()
    {
        Console.WriteLine($"{Isim} Mavi ateş topunu fırlattı. Güncel can değeri: {Can}");
    }
}