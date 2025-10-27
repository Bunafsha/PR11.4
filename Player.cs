using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{

    class Player
    {
        private int level;
        private int health;
        public string Name { get; set; }

        public int Level
        {
            get => level;
            set
            {
                if (value < 1 || value > 100)
                {
                    Console.WriteLine("Уровень должен быть от 1 до 100!");
                    return;
                }
                level = value;
            }
        }

        public int Health
        {
            get => health;
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Здоровье должно быть от 0 до 100!");
                    return;
                }
                health = value;
            }
        }

        public bool IsAlive => Health > 0;

        public Player(string name, int level, int health)
        {
            Name = name;
            Level = level;
            Health = health;
        }

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
            Console.WriteLine($"Игрок: {Name}, уровень: {Level}, здоровье: {Health}, жив: {(IsAlive ? "да" : "нет")}");
        }
    }
}
