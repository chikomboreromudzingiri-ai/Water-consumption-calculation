using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        //Declare variables
        const double dCONST_MLInLitres = 0.25;
        const int iCONST_LitresPerDay = 2;
        static string sMsg;
        static int iNumOfGlasses;
        static double dLitres;
        static bool isEnough;
        
        static void Main(string[] args)
        {
            Console.WriteLine("Water is Life");
            Console.WriteLine("==============");

            Console.Write("\nNumber of glasses of water: ");
            iNumOfGlasses = int.Parse(Console.ReadLine());


            dLitres = CovertToLiters(iNumOfGlasses);
            isEnough = IsEnoughWater(dLitres);
            DisplayMessage(dLitres,isEnough);
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();
        }

        private static void DisplayMessage(double dLitres, bool isEnough)
        {
            switch (isEnough)
            {
                case true:
                    sMsg = "\nCongradulations! " + dLitres.ToString() + " L " 
                        + " of water is enough for a day: ";
                    break;

                case false:
                    sMsg = "\nYou are currently drinking " + dLitres.ToString() + " L "
                        + " of water \nYou nees to add " + GlassShort(dLitres).ToString()
                        + "more grlasses";
                    break;
                    
            }
            Console.WriteLine(sMsg);

        }

        private static double GlassShort(double dLitres)
        {
            return (iCONST_LitresPerDay - dLitres) / dCONST_MLInLitres;
        }

        private static bool IsEnoughWater(double _dLitres)
        {
            if(_dLitres>= iCONST_LitresPerDay)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private static double CovertToLiters(int _iNumOfGlasses)
        {
            double Liters = (int)_iNumOfGlasses * dCONST_MLInLitres;
            return Liters;

        }
    }
}
