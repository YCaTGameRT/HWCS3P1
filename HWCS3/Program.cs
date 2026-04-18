using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS3 {
    class Program {
        static void Main(string[] args) {
            int dx, dy, dz;
            Console.Write("Введите X\n>>: ");
            dx = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите Y\n>>: ");
            dy = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите Z\n>>: ");
            dz = Convert.ToInt32(Console.ReadLine());
            Dot userDot = new Dot(dx, dy, dz);
            Dot dot = new Dot(1, 1, 3);
            userDot.MoveBy(dx, dy, dz);
            Console.Write("\n");

            string lastName, firstName, patronymic;
            Console.Write("Введите фамилию\n>>: ");
            lastName = Console.ReadLine();
            Console.Write("Введите имя\n>>: ");
            firstName = Console.ReadLine();
            Console.Write("Введите отчество\n>>: ");
            patronymic = Console.ReadLine();
            User userUser = new User(lastName, firstName, patronymic);
            User user = new User("Who", "Am", "I");
            userUser.FullName();
            Console.Write("\n");

            string model;
            double processorFrequency, RAMValue, HDDValue;
            Console.Write("Введите модель\n>>: ");
            model = Console.ReadLine();
            Console.Write("Введите частоту процессора\n>>: ");
            processorFrequency = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите кол-во оперативной памяти\n>>: ");
            RAMValue = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите кол-во постоянной памяти\n>>: ");
            HDDValue = Convert.ToDouble(Console.ReadLine());
            PersonalComputer userPC = new PersonalComputer(model, processorFrequency, RAMValue, HDDValue);
            PersonalComputer PC = new PersonalComputer("BestPC", 2.16, 2, 40);
            userPC.Info();
            Console.Write("\n");

            string lModel;
            double lProcessorFrequency, lRAMValue, lHDDValue, weight;
            Console.Write("Введите модель\n>>: ");
            lModel = Console.ReadLine();
            Console.Write("Введите частоту процессора\n>>: ");
            lProcessorFrequency = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите кол-во оперативной памяти\n>>: ");
            lRAMValue = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите кол-во постоянной памяти\n>>: ");
            lHDDValue = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите вес в граммах\n>>: ");
            weight = Convert.ToDouble(Console.ReadLine());
            Laptop userL = new Laptop(model, processorFrequency, RAMValue, HDDValue, weight);
            Laptop laptop = new Laptop("BestLaptop", 2.16, 2, 40, 3800);
            userL.Info();
            Console.Write("\n");

            Console.ReadKey();
        }
    }
}
