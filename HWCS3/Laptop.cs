using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS3 {
    class Laptop {
        string _model;
        double _processorFrequency, _RAMValue, _HDDValue, _weight;

        public Laptop() { }
        public Laptop(string model, double processorFrequency, double RAMValue, double HDDValue, double weight) {
            _model = model;
            _processorFrequency = processorFrequency;
            _RAMValue = RAMValue;
            _HDDValue = HDDValue;
            _weight = weight;
        }

        public void Info() {
            Console.Write("Сведения о ноутбуке: модель - " + _model + "; частота процессора - " + _processorFrequency + "; объём оперативной памяти - " + _RAMValue + "; объём жесткого диска - " + _HDDValue + "; вес - " + _weight + "г.\n");
        }
    }
}
