using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_02
{
    internal struct Person
    {

        private string name;
        private int age;

        
        public string Name
        {
            get 

            {
                return name; 
            }
            set
            {
                
                name = value;
                
            }
        }


        public int Age
        {
            get 
            { 
                return age; 
            }
            set
            {
                
               age = value;
               
            }
        }
        public void Displaydata()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

}
