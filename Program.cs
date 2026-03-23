using rpp_game.Concretes;

namespace rpp_game;

class Program
{
    static void Main(string[] args)
    {
        Savasci savasci = new Savasci("Barbar", 100);
        Buyucu buyucu = new Buyucu("Gandalf", 100);
        // oyun başlasın, ilk hamleler
        savasci.Saldir();
        buyucu.Saldir();
        // savaşçının kılıcı boşa gidiyor, ama büyücünün topu savaşçıya geliyor.
        savasci.Hasar(50);
        // savaşçı tekrar kılıç sallıyor ve büyücü ağır darbe alıyor
        savasci.Saldir();
        buyucu.Hasar(90);
        // bu sefer büyücü ağır hasar veriyor ve barbar ölüyor
        buyucu.Saldir();
        savasci.Hasar(100);
    }
}