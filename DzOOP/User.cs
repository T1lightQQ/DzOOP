using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzOOP
{
    class User
    {
        private string _last;
        private string _name;
        private string _mid;
        private int _age;

        public User(string last, string name, string mid, int age)
        {
            _last = last;
            _name = name;
            _mid = mid;
            _age = age;
        }

        public string Fio()
        {
            return $"{_last} {_name} {_mid}";
        }
    }
}
