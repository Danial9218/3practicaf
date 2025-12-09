using System;
using _2practica.Core;

namespace _2practica.Items
{
    public abstract class Item
    {
        public Guid Id { get; protected set; }
        public string Name { get; protected set; }
        public double Weight { get; protected set; }
        public double InitialPrice { get; protected set; }

        protected Item(string name, double weight, double price)
        {
            Id = Guid.NewGuid();
            Name = name;
            Weight = weight;
            InitialPrice = price;
        }

        public abstract void Use(Player player);
    }
}