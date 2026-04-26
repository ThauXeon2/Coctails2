namespace Coctails
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"\nGive the name of the bartender: \n");
            string BTName = Console.ReadLine();
            Console.WriteLine($"\nGive the name of the bar: \n");
            string BName = Console.ReadLine();
            Console.WriteLine($"\nGive the name of the address: \n");
            string AName = Console.ReadLine();
            Bar Bar = FileManager.BarCreator(BTName, BName, FileManager.FileLoad("Coctails.csv"), AName);

            //1. Print out the bar details and the coctails:
            Console.WriteLine(Bar);
            //2. put down an order
            Bar.Order();
            int bill = Bar.OPrice;
            bool x = true;
            while (x)
            {
                Console.WriteLine($"\nHow would you like to pay?: \n1. Cash, \n2. Card, \n3. Tab ($100 max limit)\n");
                int choice = int.Parse(Console.ReadLine());
                if (choice > 0 && choice < 4)
                {
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine($"\nHow much cash would you like to give?:");
                            int pay = int.Parse(Console.ReadLine());
                            while (pay < bill)
                            {
                                Console.WriteLine($"\nNot enough money, please make sure it covers your bill of: ${bill}!");
                                pay = int.Parse(Console.ReadLine());
                            }
                            if (pay > bill)
                            {
                                Console.WriteLine($"\nWould you like to leave a tip? If yes, how much?");
                                int tip = int.Parse(Console.ReadLine());
                                if (tip < 0 || tip > pay - bill)
                                {
                                    Console.WriteLine($"\nIncorrect amount! Using $0 tip.");
                                    tip = 0;
                                }
                                Console.WriteLine($"\nYour change is: {pay - (bill + tip)}");
                            }
                            x = false;
                            break;
                        case 2:
                            Console.WriteLine($"\nPlease, tap your card to pay the ${bill} for the bill. Would you like to also add a tip? (y/n)");
                            string ans = Console.ReadLine().ToLower();
                            if (ans == "y")
                            {
                                Console.WriteLine($"\nHow much would you like to add?:");
                                int tip = int.Parse(Console.ReadLine());
                                if (tip >= 0)
                                {
                                    Console.WriteLine($"\nIncorrect tip amount, thanks for wasting our time!");
                                    tip = 0;
                                }
                                Console.WriteLine($"\nYour amount to pay is: ${tip + bill}");
                                x = false;
                            }
                            if (ans == "n")
                            {
                                Console.WriteLine($"\nYour amount to pay is: ${bill}");
                                x = false;
                            }
                            else
                            {
                                Console.WriteLine($"\nError, try again.");
                            }
                            break;
                        case 3:
                            if (bill <= 100)
                            {
                                Console.WriteLine($"\nPayment added to tab.");
                                x = false;
                            }
                            else
                            {
                                Console.WriteLine($"\nSpent more than $100, you'll have to pay here.");
                            }
                            break;
                    }
                }
            }
            //3. The most expensive coctail:
            var MExpensive = Bar.Menu.MaxBy(x => x.Price);
            Console.WriteLine($"\nMost Expensive Cocktail: {MExpensive.Name}, Price: ${MExpensive.Price}");
            //4. All the drinks containing alcohol:
            var Alcohol = Bar.Menu.Select(x => x).Where(x => x.ContainsAlcohol == true);
            foreach (var y in Alcohol)
            {
                Console.WriteLine($"\nName: {y.Name}, Contains Alcohol: {y.ContainsAlcohol}");
            }
            //5. The biggest drink:
            var BigDrink = Bar.Menu.MaxBy(x => x.DL);
            Console.WriteLine($"\nTheBiggest Drink: {BigDrink.Name}, Size: {BigDrink.DL} DL");
            //6. Every unique alcohol type combination:
            var AlcoholTypes = Bar.Menu.Select(x => x.AlcoholTypes).Distinct();
            foreach (var y in AlcoholTypes)
            {
                Console.WriteLine($"\nAlcohol Type: {y}");
            }
            //7. The highest alcohol %:
            var HighestAlcPerc = Bar.Menu.MaxBy(x => x.Percent);
            Console.WriteLine($"\nHighest Alcohol %: {HighestAlcPerc.Name}, Percentage: {HighestAlcPerc.Percent}");
            //8. Print the drinks with over 20% alcohol:
            var TwentyPercent = Bar.Menu.Select(x => x).Where(x => x.Percent > 20);
            foreach (var y in TwentyPercent)
            {
                Console.WriteLine($"\nName: {y.Name}, Alcohol %: {y.Percent}");
            }
            //9. Change the Bartender's name:
            Bar.BartenderName = "Feri";
            Console.WriteLine(Bar.BartenderName);
            //10. Raise the prices by 5%:
            foreach (var y in Bar.Menu)
            {
                y.Price += (int)(y.Price * 0.2);
                Console.WriteLine($"\nName: {y.Name}, New Price: {y.Price}");
            }
        }
    }
}
