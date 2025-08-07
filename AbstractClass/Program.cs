using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClass
{
    abstract class Bike
    {
        internal void start()
        {
            Console.WriteLine("bike is starting");
        }
        internal void stop()
        {
            Console.WriteLine("bike is stop");
        }
        internal abstract void Ride();
        internal abstract void Park();
    }
    class Honda : Bike
    {
        internal override void Ride()
        {
            Console.WriteLine("Honda is riding");
        }
        internal override void Park()
        {
            Console.WriteLine("Honda is parked");
        }
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            Bike bike = new Honda();
            bike.start();
            bike.Ride();
            bike.Park();
            bike.stop();
            Console.ReadLine();
        }
    }
}
