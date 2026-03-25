using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace sarkanyok
{
    public class Place
    {
        public string Country { get; set; }
        public string ClosestCity { get; set; }
        public int DragonCapacity { get; set; }
        public string Name { get; set; }
        public double FoodStorage { get; set; }
        public int Money { get; set; }
        public int LocationId { get; set; }
    }
    public Place(string[] data)
        {
            this.Country = Country;
            this.ClosestCity = ClosestCity;
            this.DragonCapacity = DragonCapacity;
            this.Name = Name;
            this.FoodStorage = FoodStorage;
            this.Money = Money;
            this.LocationId = LocationId;
        }
        public Place(string Country, string name, string species, string element, double wingSpan, int age, int HeadCount, double dailyFood)
        {
            this.Country = Country;
            this.name = name;
            this.species = species;
            this.element = element;
            this.wingSpan = wingSpan;
            this.age = age;
            this.HeadCount = HeadCount;
            this.dailyFood = dailyFood;
        }
    }
}
