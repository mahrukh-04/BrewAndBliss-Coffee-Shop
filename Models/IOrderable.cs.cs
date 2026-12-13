using System;
using System.Collections.Generic;
using System.Text;

namespace BrewAndBliss.Models
{
    public interface IOrderable
    {
        decimal CalculatePrice(int quantity);
    }
}