using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzOOP
{
    class FeaturesBook
    {
        private string _name;
        private string _author;
        private int _year;
        private int _pages;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Author
        {
            get { return _author; }
        }

        public int Year
        {
            get { return _year; }
            set { _year = value; }
        }

        public int Pages
        {
            get { return _pages; }
            set { _pages = value; }
        }

        public string Pub { get; }

        public FeaturesBook(string name, string author, int year, int pages, string pub)
        {
            _name = name;
            _author = author;
            _year = year;
            _pages = pages;
            Pub = pub;
        }

        public string Info
        {
            get
            {
                return $"Название: {_name}, Автор: {_author}, Год: {_year}, Листов: {_pages}, Издательство: {Pub}";
            }
        }
    }
}
