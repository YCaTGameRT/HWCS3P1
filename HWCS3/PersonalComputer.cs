using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS3 {
    class PersonalComputer {
        string _model;
        double _processorFrequency, _RAMValue, _HDDValue;

        public PersonalComputer() { }
        public PersonalComputer(string model, double processorFrequency, double RAMValue, double HDDValue) {
            _model = model;
            _processorFrequency = processorFrequency;
            _RAMValue = RAMValue;
            _HDDValue = HDDValue;
        }

        public void Info() {
            Console.Write("Сведения о ПК: модель - " + _model + "; частота процессора - " + _processorFrequency + "; объём оперативной памяти - " + _RAMValue + "; объём жесткого диска - " + _HDDValue + "\n");
        }
    }
}
