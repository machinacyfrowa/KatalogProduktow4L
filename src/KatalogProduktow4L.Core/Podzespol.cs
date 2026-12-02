using System;
using System.Collections.Generic;
using System.Text;

namespace KatalogProduktow4L.Core
{
    /// <summary>
    /// Klasa podzespol ma dziedziczyc z klasy Produkt i reprezentuje jaks fizyczna czesc na magazynie
    /// </summary>
    public class Podzespol : Produkt //Podzespol dziedziczy po klasie Produkt
    {
        private string producent;
        public string Producent
        {
            get { return producent; }
            set
            {
                if (producent != value)
                {
                    producent = value;
                    Zmiana(nameof(Producent));
                    Zmiana(nameof(OpisProduktu));
                }
            }
        }

        //ponownie nadpisujemy funkcje tostring aby wypisywala wszystkie pola z klasy Produkt oraz pole Producent
        //w ten sposób klasa dziedzicząca ma inną implementację dla tej samej funkcji niż klasa bazowa
        public override string ToString()
        {
            return $"Nazwa: {Nazwa}, Cena: {Cena}, Kategoria: {Kategoria}, Ilość: {Ilosc}, Wartość magazynu: {WartoscMagazynu}, Producent: {Producent}";
        }
        public override string Opis()
        {   //zwraca to samo co produkt ale jeszcze dodaje producenta
            return $"Producent: {Producent}, Nazwa: {Nazwa}, Cena: {Cena}, Kategoria: {Kategoria}, " +
                $"Ilość: {Ilosc}, Wartość magazynu: {WartoscMagazynu}";
        }
    }
}
