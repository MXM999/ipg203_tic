using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp134
{
    internal class ddd
    {
        public delegate void mxm();

        public event mxm test;
        public void print()
        {
            Console.WriteLine("hello");
        }
        public void go()
        {
            Console.WriteLine("asg");
        }

        public void f()
        {
            mxm some = go;
            some += print;
            some();
            test.Invoke();
        }
    }
}
