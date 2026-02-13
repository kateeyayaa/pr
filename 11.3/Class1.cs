using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1

{
    class Robot
    {
        private int kollife; 

      
        public Robot(int life)
        {
            kollife = life;
        }

       
        public int GetLife()
        {
            return kollife;
        }

        
        public void Min()
        {
            Random rn = new Random();
            int percent = rn.Next(30, 51); 
            kollife = kollife - (kollife * percent / 100);
        }

      
        public void Kol(int before, int after)
        {
            int lost = before - after;
            int percentLost = lost * 100 / before;

            if (percentLost >= 50)
                kollife += 30;
            else if (percentLost >= 30)
                kollife += 20;
        }

        
        public void SetLife(int life)
        {
            kollife = life;
        }

    }
}
