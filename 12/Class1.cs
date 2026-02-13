using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp2
{
    class Car
    {
        private double TankVolume = 500;     
        private double Fuel = 0;            
        private double Consumption = 7.5;    // расход на 100 км 
        private double Mileage = 0;          // пробег

        private int lastThousand = 0;        // для отслеживания тысяч км


       

        // Информация о машине
        public string Info()
        {
            return $"Объем бака: {TankVolume} л\n" +
                   $"Бензин в баке: {Fuel:F2} л\n" +
                   $"Расход: {Consumption:F2} л/100км\n" +
                   $"Пробег: {Mileage:F2} км";
        }

        // Заправка
        public double Refuel(double amount)
        {
            double freeSpace = TankVolume - Fuel;

            if (amount <= freeSpace)
            {
                Fuel += amount;
                return 0;
            }
            else
            {
                Fuel = TankVolume;
                return amount - freeSpace;
            }
        }

        // Поездка
        public string Drive(double km)
        {
            double neededFuel = km * Consumption / 100;

            if (neededFuel <= Fuel)
            {
                Fuel -= neededFuel;
                Mileage += km;
            }
            else
            {
                double possibleKm = Fuel * 100 / Consumption;
                Mileage += possibleKm;
                Fuel = 0;

                double notDriven = km - possibleKm;
                return $"Не доехали {notDriven:F2} км — закончился бензин!";
            }

            
            if ((int)(Mileage / 1000) > lastThousand)
            {
                lastThousand = (int)(Mileage / 1000);
                Consumption += 0.1;
                return "Пройдено очередные 1000 км! Расход увеличен на 0.1";
            }

            return "Поездка завершена успешно.";
        }

        // Нужно ли заправляться?
        public bool NeedRefuel()
        {
            return Fuel < TankVolume * 0.1;
        }
    }
}
