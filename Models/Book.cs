using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayInitializing.Models
{
    internal class Book
    {
        private string _name;
        public string Name 
        {
            get
            { return _name; }
            set
            { value = _name; } 
        }

        private string _author;
        public string Author
        {
            get
            {
                return _author;
            }
            set
            {
                _author = value;
            }
        }

        private bool _isAvailable;

        public bool IsAvailable
        {
            get
            {
                return _isAvailable;
            }
            set
            {
                if(_isAvailable)
                {
                    _isAvailable = value;
                }
            }
        }

        public Book(string name, string author)
        {
            _name = name;
            _author = author;
            _isAvailable = true;
        }

        public void GetInfo()
        {
            Console.WriteLine($"{Name} {Author} {IsAvailable}");
        }
    }
}
