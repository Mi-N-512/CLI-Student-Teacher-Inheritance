using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Revision_inheritence.Workfolder
{
    public class Person
    {
        private int age;
        public void Greet()
        {
            Console.WriteLine("Hello");
        }

        public void SetAge(int age)
        {
            Console.WriteLine("Your age is :" + age);
        }

    }

   

}
