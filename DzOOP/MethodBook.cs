using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzOOP
{
    class MethodBook
    {
        private string _name;
        private string _author;
        private int _year;
        private int _pages;
        private string _pub;

        public MethodBook(string name, string author, int year, int pages, string pub)
        {
            _name = name;
            _author = author;
            _year = year;
            _pages = pages;
            _pub = pub;
        }

        public string GetName() { return _name; }
        public void SetName(string val) { _name = val; }

        public string GetAuthor() { return _author; }

        public int GetYear() { return _year; }
        public void SetYear(int val) { _year = val; }

        public int GetPages() { return _pages; }
        public void SetPages(int val) { _pages = val; }

        public string GetPub() { return _pub; }

        public string GetInfo()
        {
            return $"Название: {_name}, Автор: {_author}, Год: {_year}, Листов: {_pages}, Издательство: {_pub}";
        }
    }
}
