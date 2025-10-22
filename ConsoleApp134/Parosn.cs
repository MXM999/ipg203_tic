using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp134
{
    public  class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }


        public static int count_id = 1;
        public  void Person_ADD( string firstName, string lastName)
        {
            Id = count_id;
            FirstName = firstName;
            LastName = lastName;
            count_id++;
        }

        
    }

    
}
