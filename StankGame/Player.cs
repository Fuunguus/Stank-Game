using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StankGame
{
    internal class Player
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public List<Item> Inventory { get; set; }
        public Weapon EquippedWeapon { get; set; }
        public int Damage { get; set; }
        public Player(string name, int health)
        {
            Name = name;
            Health = health;
            Inventory = new List<Item>();
            EquippedWeapon = null;
            Damage = 2;
        }
    }
}
