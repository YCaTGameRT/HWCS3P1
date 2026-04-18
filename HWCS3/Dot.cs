using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HWCS3 {
    class Dot {
        int _X, _Y, _Z;

        public Dot() { }
        public Dot(int X, int Y, int Z) {
            _X = X;
            _Y = Y;
            _Z = Z;
        }

        public void MoveBy(int dx, int dy, int dz) {
            _X = dx;
            _Y = dy;
            _Z = dz;
            Console.Write("Точка перемещенна на: " + dx + " " + dy + " " + dz + "\n");
        }
    }
}
