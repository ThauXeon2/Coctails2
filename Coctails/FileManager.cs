using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coctails
{
    public class FileManager
    {
        public static List<Coctail> FileLoad(string path)
        {
            try
            {
                var coctails = new List<Coctail>();
                foreach(var x in File.ReadLines(path,Encoding.UTF8).Skip(1))
                {
                    var data=x.Split(';');
                    if (data.Length == 6)
                    {
                        coctails.Add(new(data));   
                    }
                }
                return coctails;
            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occured: {ex.Message}");
                return null;
            }
        }
        public static Bar BarCreator(string bartenderName, string barName, List<Coctail> menu, string address)
        {
            return new Bar(bartenderName, barName, menu, address);
        }
    }
}
