using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzOOP
{
    class Laptop
    {
        private string _model;
        private double _cpu;
        private int _ram;
        private int _hdd;
        private double _weight;

        public Laptop(string model, double cpu, int ram, int hdd, double weight)
        {
            _model = model;
            _cpu = cpu;
            _ram = ram;
            _hdd = hdd;
            _weight = weight;
        }

        public string Info()
        {
            return $"Модель: {_model}, CPU: {_cpu} ГГц, RAM: {_ram} ГБ, HDD: {_hdd} ГБ, Вес: {_weight} кг";
        }
    }
}
