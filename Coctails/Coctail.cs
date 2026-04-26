using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Coctails
{
    public class Coctail
    {
        public string Name { get; set; }
        public int Percent {  get; set; }
        public bool ContainsAlcohol { get; set; }
        public int DL {  get; set; }
        public string AlcoholTypes { get; set; }
        public int Price { get; set; }
        public Coctail(string name, int percent, bool containsAlcohol, int dL, string alcoholTypes, int price)
        {
            Name = name;
            Percent = percent;
            ContainsAlcohol = containsAlcohol;
            DL = dL;
            AlcoholTypes = alcoholTypes;
            Price = price;
        }
        public Coctail(string[] data)
        {
            Name=data[0];
            Percent = int.Parse(data[1]);
            ContainsAlcohol = bool.Parse(data[2]);
            DL = int.Parse(data[3]);
            AlcoholTypes = data[4];
            Price = int.Parse(data[5]);
        }

        public override string ToString()
        {
            string Alc = ContainsAlcohol ? "Yes" : "No";
            return $"\n| {Name} | Alcohol %: {Percent} | Contains Alcohol?: {Alc} | Size: {DL}dl | Alcohol types:{AlcoholTypes} | Price: ${Price} |";
        }
    }
}
