using Microsoft.VisualBasic.FileIO;
using Modular_design_opt.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml;

namespace Modular_design_opt.Activities
{
    public class ActivityOne
    {
        static Random rnd = new Random();
        const string ExitOpt = "0. Exit";

        //1.1
        static void ShowLine() // Shows 30 hyphens in a row
        {
            /*
            const string Line = "------------------------------";
            Console.WriteLine(Line);
            */

            ShowLine(30);
        }

        static void ShowLine(int length) //Overload that prints the - symbol depends on the length
        {
            const char Hyphen = '-';
            for (int i = 0; i < length; i++)
            {
                Console.Write(Hyphen);
            }
        }
        static void ShowHeader() // Calls ShowLine(), shows "WELCOME TO THE DUNGEON" and calls ShowLine() again
        {
            const string DungeonMsg = "WELCOME TO THE DUNGEON";

            ShowLine();
            Console.WriteLine(DungeonMsg);
            ShowLine();
        }
        static void ShowMenu() // Shows: 1. New game 2. Credits 0. Exit 
        {
            const string OptOne = "1. New game";
            const string OptTwo = "2. Credits";

            Console.WriteLine($"{OptOne}\n{OptTwo}\n{ExitOpt}");
        }

        public static void ActivityOneOne() //Procedure for the exercise 1.1
        {
            const string InputMsg = "Enter a number (2-0):";
            const string ExitMsg = "Exit...";
            const string NewGameMsg = "Entering the dungeon...";
            const string CreditsMsg = "Mmimimimimimi - Mimmimimi"; 

            int input;
            bool exit = false;

            while (!exit)
            {
                ShowHeader();
                ShowMenu();

                input = ErrorManager.ReadInt(InputMsg);

                if (input < 0)
                {
                    ErrorManager.PrintError(ErrorManager.ErrorRange);
                }

                switch (input)
                {
                    case 1: Console.WriteLine(NewGameMsg); Console.ReadKey(); break;
                    case 2: Console.WriteLine(CreditsMsg); Console.ReadKey(); break;
                    case 0: Console.WriteLine(ExitMsg); Console.ReadKey(); exit = true; break;
                }
            }
        }



        //1.2

        // Converts celcius to farenheit and returns it with a float
        static float CelsiusToFahrenheit(float celsius) { return (celsius * 1.8f) + 32; }

        // Converts farenheit to celcius  and returns it with a float
        static float FahrenheitToCelsius(float fahrenheit) { return (fahrenheit - 32) / 1.8f; }

        // Converts celcius to kelvin and returns it with a float
        static float CelsiusToKelvin(float celsius) { return celsius + 273.15f; }


        // Converts kelvin to celcius and returns it with a float
        static float KelvinToCelsius(float kelvin) { return kelvin - 273.15f; }
        
        //Prints the temperature menu
        static void ShowTemperatureMenu()
        {
            const string CelsiusToFarMsg = "1. Celsius → Fahrenheit";
            const string FarToCelsiusMsg = "2. Fahrenheit → Celsius";
            const string CelsiusToKelvMsg = "3. Celsius → Kelvin";
            const string KelvToCelsiusMsg = "4. Kelvin → Celsius";

            Console.WriteLine($"{CelsiusToFarMsg}\n{FarToCelsiusMsg}\n{CelsiusToKelvMsg}\n{KelvToCelsiusMsg}\n{ExitOpt}");

        }

        //Converts temperature and prints it
        static void ConvertTemperature(int opt)
        {
            const string OptOneMsg = "Enter a celsius temperature to convert it to fahrenheit";
            const string OptTwoMsg = "Enter a fahrenheit temperature to convert it to celsius";
            const string OptThreeMsg = "Enter a celsius temperature to convert it to kelvin";
            const string OptFourMsg = "Enter a kelvin temperature to convert it to celsius";
            const string ResultMsg = "The temperature {0} has been converted to {1}";

            string inputMsg = opt switch
            {
                1 => OptOneMsg,
                2 => OptTwoMsg,
                3 => OptThreeMsg,
                4 => OptFourMsg,
                _ => throw new ArgumentOutOfRangeException(nameof(opt))
            };

            float toConvert = ErrorManager.ReadFloat(inputMsg);

            float converted = opt switch
            {
                1 => CelsiusToFahrenheit(toConvert),
                2 => FahrenheitToCelsius(toConvert),
                3 => CelsiusToKelvin(toConvert),
                4 => KelvinToCelsius(toConvert),
                _ => throw new ArgumentOutOfRangeException(nameof(opt))
            };

            Console.WriteLine(ResultMsg, toConvert, converted);
            Console.ReadKey();
            
        }

        //Procedure for the exercise 1.2
        public static void ActivityOneTwo()
        {
            const string InputMsg = "Enter a number (4-0)";
            int input;
            float converted;
            bool exit = false;

            
            while (!exit)
            {
                ShowTemperatureMenu();
                input = ErrorManager.ReadInt(InputMsg);

                if(input < 0)
                {
                    ErrorManager.PrintError(ErrorManager.ErrorRange);
                }

                switch (input)
                {
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                        ConvertTemperature(input);
                        break;

                    case 0: 
                        Console.WriteLine(ExitOpt); 
                        Console.ReadKey(); 
                        exit = true; 
                        break;

                    default:
                        ErrorManager.PrintError(ErrorManager.ErrorRange);
                        Console.ReadKey();
                        break;
                }
            }
        }




        //1.3


        //Get random number in range of the two numbers given
        static int RandomNumber(int min, int max) { return rnd.Next(min, max+1); }

        public static void ActivityOneThree()
        {
            const string MinInputMsg = "Enter the minumum number for the random:";
            const string MaxInputMsg = "Enter the maximum number for the random:";

            int min, max, randomNum;
            bool isValid = false;

            while (!isValid)
            {
                min = ErrorManager.ReadInt(MinInputMsg);
                max = ErrorManager.ReadInt(MaxInputMsg);

                if (min < 0 || max < 0 )
                {
                    ErrorManager.PrintError(ErrorManager.ErrorRange);
                }
                else if(max < min)
                {
                    ErrorManager.PrintError(ErrorManager.ErrorIncongruentMsg);
                }

                randomNum = RandomNumber(min, max);
                Console.ReadKey();
                isValid = true;
            }
        }


        //1.4


        void CompareStrings(string first, string second)
        {
            const string EqualMsg = "They are equal";
            string first_, second_;
            bool areEqual;
            first = first.ToLower();
            second = second.ToLower();

            areEqual = Equals(first, second);

            if (areEqual)
            {
                Console.WriteLine(EqualMsg);
            }
            else
            {
                first_ = string.Compare(first, second) <= 0 ? first : second;
                second_ = first_ == first ? second : first;

                Console.WriteLine();
            }
        }

        public static void ActivityOneFour()
        {

        }


        //1.5
        public static void ActivityOneFive()
        {

        }
        

    }
}
