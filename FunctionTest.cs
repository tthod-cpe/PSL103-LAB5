using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunctionTest
{
    class FunctionTest
    {
        static void Main(string[] args)
        {
            int id = 101;
            string name = "Miss Thailand";
            string address = "5 Thai Rd.";
            ShowData(id, name, address);

            ChangeID(ref id);
            ChangeName(ref name);
            ShowData(id, name, address);
        }

        static void ShowData(int id, string name, string address)
        {
            Console.WriteLine("\nCustomer ID is {0}", id);
            Console.WriteLine("Customer Name is {0}", name);
            Console.WriteLine("Customer Address is {0}", address);
            Console.ReadLine();
        }

        static void ChangeID(ref int id)
        {
            Console.Write("Please Enter new ID: ");
            id = int.Parse(Console.ReadLine());
        }

        static void ChangeName(ref string name)
        {
            Console.Write("Please Enter new Name: ");
            name = Console.ReadLine();
        }
    }
}
