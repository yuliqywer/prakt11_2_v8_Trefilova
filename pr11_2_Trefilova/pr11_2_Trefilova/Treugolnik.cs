using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11_2_Trefilova
{
    class Treugolnik
    {
        //стороны треугольника
        private double sideA, sideB, sideC;
        public Treugolnik(double a, double b, double c)
        {
            sideA = a;
            sideB = b;
            sideC = c;
        }

        //методы для доступа к полям
        public double GetSideA() { return sideA; }
        public double GetSideB() { return sideB; }
        public double GetSideC() { return sideC; }
        //площадь
        public double GetArea()
        {
            double p = GetPerimetr() / 2; //полупериметр
            return Math.Sqrt(p * (p - sideA) * (p - sideB) * (p - sideC));
        }
        //периметр
        public double GetPerimetr()
        {
            return sideA + sideB + sideC;
        }

        //точки пересечения медиан
        public void GetMedian(out double cx, out double cy)
        {
            //Вершина А в (0, 0)
            double ax = 0;
            double ay = 0;
            //Вершина В (sideС, 0)
            double bx = sideC;
            double by = 0;
            //Вычисляем вершину С
            double cosA = (sideB * sideB + sideC * sideC - sideA * sideA) / (2 * sideB * sideC);
            double sinA = Math.Sqrt(1 - cosA * cosA);
            //Вершина С
            double cx1 = sideB * cosA;
            double cy1 = sideB * sinA;
            //Центроид
            cx = (ax + bx + cx1) / 3;
            cy = (ay + by + cy1) / 3;
        }
      
        //проверка существования треугольника
        public bool IsValid()
        {
            return sideA + sideB > sideC &&
                    sideA + sideC > sideB &&
                    sideB + sideC > sideA;
        }
    }
}
