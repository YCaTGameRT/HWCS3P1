using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS3 {
    class User {
        string _lastName, _firstName, _patronymic;

        public User() { }
        public User(string lastName, string firstName, string patronymic) {
            _lastName = lastName;
            _firstName = firstName;
            _patronymic = patronymic;
        }

        public void FullName() {
            Console.Write(_lastName + " " + _firstName + " " + _patronymic + "\n");
        }
    }
}
