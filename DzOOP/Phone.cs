using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzOOP
{
    class Phone
    {
        private string _model;
        private double _cpu;
        private int _ram;
        private string _os;
        private double _weight;

        public Phone(string model, double cpu, int ram, string os, double weight)
        {
            _model = model;
            _cpu = cpu;
            _ram = ram;
            _os = os;
            _weight = weight;
        }

        public string Info
        {
            get
            {
                return $"Модель: {_model}, CPU: {_cpu} ГГц, RAM: {_ram} ГБ, OS: {_os}, Вес: {_weight} г";
            }
        }
    }
}
