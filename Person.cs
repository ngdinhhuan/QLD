using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLD
{
    abstract class Person
    {
        public string Id { get; set; }
        public string Name { get; set; }

        // Phương thức trừu tượng
        public abstract void Display();
    }
}
