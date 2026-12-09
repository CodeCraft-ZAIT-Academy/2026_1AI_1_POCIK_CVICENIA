using System;
using System.Collections.Generic;
using System.Text;

namespace Cvicenie_Pizza
{
    public class pizza
    {

        public pizzaItem Olive { get; set; } = new pizzaItem { ItemName = "Olive", ItemCount = 0 };
        public pizzaItem Mushroom { get; set; } = new pizzaItem { ItemName = "Mushroom", ItemCount = 0 };
        public pizzaItem Ham {  get; set; } = new pizzaItem {ItemName = "Ham", ItemCount = 0 };

    }
}
