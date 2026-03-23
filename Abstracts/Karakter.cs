namespace rpp_game.Abstracts;

// bu sınıf abstract buradan sadece somut-concrete classlar türer, arenaya karakter inmez
// savaşçı büyücü falan iner
public abstract class Karakter
{
    public string Isim { get; protected set; } 
    public int Can { get; protected set; }
    public Karakter(string isim, int can)
    {
        Isim = isim;
        Can = can;
    }
    // bodysi olmayan bir metod ekliyoruz, bu metot sadece override edilince somutlaşır
    public abstract void Saldir();
    public void Hasar(int hasar)
    {
        Can -= hasar;
        if (Can > 0)
        {
            Console.WriteLine($"{Isim} karakteri {hasar} hasar aldı. Kalan canı {Can}");
        }
        else
        {
            Can = 0; // can değeri eksi olarak gözükmesin diye sıfıra sabitle
            Console.WriteLine($"{Isim} karakteri vefat!");
        }
    }
}
