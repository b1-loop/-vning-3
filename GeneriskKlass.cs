using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace övning_3
{
    public class GeneriskKlass<Type>
    {
        List<Type> items = new List<Type>();

        internal void AddItem(Type item) 
        {
            items.Add(item);
            Console.WriteLine($"Item added: {item}");
        }

        internal void ShowItems() 
        {
            Console.WriteLine("Items in the list:");
            foreach (var item in items) 
            {
                Console.WriteLine(item);
            }
        }
    }
}
