using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sarkany
{
    public class sarkanyok
    {
        public string color { get; set; }
        public string name { get; set; }
        public string species { get; set; }
        public string element { get; set; }
        public double wingSpan { get; set; }
        public int age { get; set; }
        public int HeadCount { get; set; }
        public double dailyFood { get; set; }

        public sarkanyok(string[] data)
        {
            this.color = color;
            this.name = name;
            this.species = species;
            this.element = element;
            this.wingSpan = wingSpan;
            this.age = age;
            this.HeadCount = HeadCount;
            this.dailyFood = dailyFood;
        }
        public sarkanyok(string color, string name, string species, string element, double wingSpan, int age, int HeadCount,double dailyFood)
        {
            this.color = color;
            this.name = name;
            this.species = species;
            this.element = element;
            this.wingSpan = wingSpan;
            this.age = age;
            this.HeadCount = HeadCount;
            this.dailyFood = dailyFood;
        }
        public double Feed(double weight)
        {
            Console.WriteLine($"Sikerült az etetés, ennyivel: {weight} kg");

            Console.WriteLine("Ennyi kaja marad etetés után:");
            return dailyFood -= weight;
        }

        public override string ToString()
        {
            return $"color: {color}, name: {name}, species: {species}, element: {element}, wingSpan: {wingSpan}, age: {age}, fejszam: {HeadCount}";
        }
    }
}
