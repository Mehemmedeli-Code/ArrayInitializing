using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ArrayInitializing.Models;

namespace ArrayInitializing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book a1 = new Book("Seker portakali", "Lev tolstoy");
            Book b2 = new Book("Ag zambaqlar olkesi", "Ataturk");
            Book c3 = new Book("The Superman", "Marvel");

            BookLibrary library = new BookLibrary("Baki Beynelxalq Kitabxanasi");

            library.Add(a1);
            library.Add(b2);
            library.Add(c3);

            library.ShowAll();

            library.BorrowBook("Ag zambaqlar olkesi");
            library.ShowAll();

            library.ReturnBook("Ag zambaqlar olkesi");
            library.ShowAll();

            library.SearchByAuthor("Ataturk");
        }
    }
}
