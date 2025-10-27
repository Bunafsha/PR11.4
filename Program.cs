using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    class Program
    {
        static void Main()
        {
            var player = new Player("Alex", 5, 70);
            player.TakeDamage(30);
            player.TakeDamage(30);
            player.TakeDamage(10);

            player.Level = 0;

            Console.ReadLine();
        }
    }
}
