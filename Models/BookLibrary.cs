using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayInitializing.Models
{
    internal class BookLibrary
    {
        private string _name;

        public string Name
        {
            get
            { 
                return _name;
            }
            set 
            {
                _name = value;
            }
        }
        private Book[] books;


        public BookLibrary(string name)
        {
            _name = name;
            books = new Book[0];
        }


        public void Add(Book book)
        {
            Array.Resize(ref books, books.Length+1);
            books[books.Length-1] = book; 
        }
        public void Remove(Book book)
        {
            {
                int count = 0;
                foreach (Book booook in books)
                {
                    if (booook != book)
                        count++;
                }

                Book[] NewBook = new Book[count];
                int j = 0;
                foreach (Book booook in books)
                {
                    if (booook != book)
                    {
                        NewBook[j] = booook;
                        j++;
                    }
                }

                books = NewBook;
            }
        }

        public void ShowAll()
        {
            Console.WriteLine($"{_name}");
            foreach (Book book in books)
            {
                book.GetInfo();
            }
        }


        public void BorrowBook(string name)
        {
            foreach (Book book in books)
            {
                if (book.Name == name)
                {
                    book.IsAvailable = false;
                    Console.WriteLine("Kitab goturuldu");
                    return;
                }
            }
        }

        public void ReturnBook(string name)
        {
            foreach(Book books in books)
            {
                if (books.Name == name && books.IsAvailable)
                {
                    books.IsAvailable = true;
                    Console.WriteLine("Kitab artix kitabxanaya qaytarildi");
                    return;
                }
            }
        }

        public void SearchByAuthor(string name)
        {
            Console.WriteLine($"Muellif {name}");
            foreach (Book books in books)
            {
                if (books.Name == name)
                {
                    books.GetInfo();
                }
            }
        }
    }
}
