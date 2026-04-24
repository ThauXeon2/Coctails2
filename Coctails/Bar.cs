using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coctails
{
    public class Bar
    {
        public string BartenderName { get; set; }
        public string BarName { get; set; }
        public List<Coctail> Menu { get; set; }
        public string Address { get; set; }
        public Bar(string bartenderName, string barName, List<Coctail> menu, string address)
        {
            BartenderName = bartenderName;
            BarName = barName;
            Menu = menu;
            Address = address;
        }
        public Bar(string bartenderName,string barName, string address)
        {
            BartenderName = bartenderName;
            BarName = barName;
            Address = address;
            Menu = new();
        }
        public override string ToString() => $"| Bartender: {BartenderName} | {BarName} | The Menu: {String.Join("\n",Menu)} | {Address} |";
        public int Order()
        {
            int OPrice = 0;
            bool x = true;
            while (x)
            {
                Console.WriteLine($"\nWelcome! The Menu has: {String.Join("\n", Menu)}\nPlease choose one based on their name, or press enter to finish your order!");
                string Choice = Console.ReadLine().ToLower();
                if (Choice==null)
                {
                    x = false;
                    return OPrice;
                }
                var ChoicePrice = Menu.Where(x =>x.Name.ToLower() ==Choice); //?
                OPrice += 1;
            }
            Console.WriteLine($"\nError...");
            return 0;
        }
    }
}
