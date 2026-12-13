using System;
using System.Collections.Generic;
using System.Text;


namespace BrewAndBliss.Models
{
    public class Bakery : Product
    {
        public Bakery(string name, decimal price, string description)
            : base(name, price, description)
        {
        }

        public override string GetCategory()
        {
            return "Bakery";
        }
    }
}
