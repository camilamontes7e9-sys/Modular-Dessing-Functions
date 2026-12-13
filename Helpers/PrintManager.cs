using System;
using System.Collections.Generic;
using System.Text;

namespace Modular_design_opt.Helpers
{
    public class PrintManager
    {
        //Aux Text 
        public const string Space = "----------------------------";
        public const string Menu = "\n------------MENU------------";

        //Prints a menu for the activities 
        public static void PrintMenu()
        {

            const string InitialMsg = "To access an activity enter wich one you want to access: ";
            const string MenuMsg = "Exercise {0} (Avtivity One): ";
            const string MenuMsgTwo = "Exercise {0} (Avtivity Two): ";
            const string ExitMsg = "Enter 0 to exit: ";
            const int AuxNum = 6, AuxNumTwo = 5;

            int InputNumber = 0;

            Console.WriteLine($"\n{Menu} \n{InitialMsg} \n{Space}");

            for (int i = 1; i < AuxNum; i++)
            {
                Console.Write($"{InputNumber + i}. ");
                Console.WriteLine(MenuMsg, i);
            }

            Console.WriteLine(Space);

            for (int i = 1; i < AuxNumTwo; i++)
            {
                InputNumber = 5;
                Console.Write($"{InputNumber + i}. ");
                Console.WriteLine(MenuMsgTwo, i);
            }
            Console.WriteLine($"\n{ExitMsg}");
        }

        
    }
}

