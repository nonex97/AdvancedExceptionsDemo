using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "";
            try
            {
                DifferentMethod();
                Console.Write("What is your name: ");
                name = Console.ReadLine();
                ComplexMethod(name);
                SimpleMethod();
            }
            catch (InvalidOperationException ex) // we can catch more than one exception, going from more specific to more general (hierachy matters)
            {
                Console.WriteLine("You should not be calling these methods.");
                Console.WriteLine(ex.Message);
            }
            catch (NotImplementedException)
            {
                Console.WriteLine("You forgot to finish your code!!!!");
            }
            catch (Exception) when (name.ToLower() == "tim") // exceptions can also be conditional (on any level)
            {
                Console.WriteLine("You used Tim's name, didn't you?");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                //Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("I always run");
            }
            Console.ReadLine();
        }

        private static void ComplexMethod(string name)
        {
            if (name.ToLower() == "tim")
            {
                throw new InsufficientMemoryException("Tim is too tall for this method.");
            }
            else
            {
                throw new InsufficientMemoryException("This person isn't Tim.");
            }
        }

        private static void SimpleMethod()
        {
            throw new InvalidOperationException("You should not be calling the SimpleMethod");
        }

        private static void DifferentMethod()
        {
            Console.WriteLine("This is the different method working properly.");
            //throw new NotImplementedException(); // helps if a method is created and notifies the user that it is not implemented, should only be deleted when it's done
        }
    }
}
