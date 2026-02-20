using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Robot
{
    class robot
    {
        public int kollife;
        public int getlife()
        {
            return kollife;
        }
        public void min(int a)
        {
            Random random = new Random();
            kollife = a;
            kollife = (int)kollife / random.Next(1, 4);
        }
        public void kol(int a, robot[] mas)
        {
            if (a <= 0) return;
            double min = a - this.kollife;
            double dif = (min / (double)a) * 100;
            if(dif >= 50)
            {
                foreach(var rob in mas)
                {
                    rob.kollife += 30;
                }
            }
            else if (dif >= 30)
            {
                foreach (var rob in mas)
                {
                    rob.kollife += 20;
                }
            }
        }
    }
}
