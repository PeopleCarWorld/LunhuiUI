using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunHuiUIDemo.Entities
{
    public class Person
    {
        public Person()
        {

        }

        public string Name { get; set; }
        public int Age { get; set; }
        public override string ToString()
        {
            return Name;
        }
    }
}
