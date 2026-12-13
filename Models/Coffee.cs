using System;
using System.Collections.Generic;
using System.Text;


namespace BrewAndBliss.Models
{
    public class Coffee : Product
    {
        public Coffee(string name, decimal price, string description)
            : base(name, price, description)
        {
        }

        public override string GetCategory()
        {
            return "Coffee";
        }
    }
}
