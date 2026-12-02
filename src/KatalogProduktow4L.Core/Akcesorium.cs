using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow4L.Core
{
    public class Akcesorium : Produkt
    {
        private string kolor;
        public string Kolor
        {
            get { return kolor; }
            set
            {
                if (kolor != value)
                {
                    kolor = value;
                    Zmiana(nameof(Kolor));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }
        public override string ToString() => Opis();
        public override string Opis()
        {
            return $"Nazwa: {Nazwa}, Cena: {Cena}, Kolor: {Kolor}, Kategoria: {Kategoria}, " +
                $"Ilość: {Ilosc}, Wartość magazynu: {WartoscMagazynu}";
        }
    }
}
