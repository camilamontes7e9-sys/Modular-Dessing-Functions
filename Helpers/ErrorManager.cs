using System;
using System.Collections.Generic;
using System.Text;

namespace Modular_design_opt.Helpers
{
    public class ErrorManager
    {
        
        //Error messages
        public const string IOErrorMsg = "\nError, Can not establish connection with the console";
        public const string UnknownError = "\nUnknown Error, please try again";
        public const string OverFlowErrorMsg = "\nError, input over  for an Integer32";
        public const string ArgumentNullErrorMsg = "\nError, can not accept a null argument";
        public const string FormatExceptionErrorMsg = "\nError, the input must be a valid number, enter an integer number";
        public const string IndexOutOfRangeMsg = "\nInvalid index, out of range of the array";
        public const string NotValidMsg = "\nNot a valid option, please try again.";
        public const string ErrorMessage = "Error, Enter a valid number";
        public const string ErrorRange = "Error, out of range, the input must be a positive integer.";
        public const string ErrorIncongruentMsg = "Error, the maximum number can not be lower than the minimum, it must be higher.";

        //Prints an error message in red
        public static void PrintError(string error)
        {
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(error);
            Console.ResetColor();
        }

        //Checks if a number is negative to return it 0 or not, returns the value
        public static float NonNegative(float value) => value < 0 ? 0f : value;

        //Thows an ArgumentOutOfRangeException if its negative
        public static void ThrowIfNegativeValue(float value, string paramName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(paramName, value, ErrorManager.ErrorRange);
            }
        }

        //Reads an integer and controls a correct lecture of it, returns it if it passes
        public static int ReadInt(string message)
        {
            int value;
            bool isValid;

            do
            {
                Console.WriteLine(message);
                isValid = int.TryParse(Console.ReadLine(),out value);

                if (!isValid)
                {
                    PrintError(ErrorMessage);
                }
            }
            while (!isValid);

            return value;
        }

        //Reads an double and controls a correct lecture of it, returns it if it passes
        public static double ReadDouble(string message)
        {

            double value;
            bool isValid;

            do
            {
                Console.WriteLine(message);
                isValid = double.TryParse(Console.ReadLine(), out value);

                if (!isValid)
                {
                    PrintError(ErrorMessage);
                }
            }
            while (!isValid);
            return value;
        }

        //Reads an float and controls a correct lecture of it, returns it if it passes
        public static float ReadFloat(string message)
        {
            float value;
            bool isValid;

            do
            {
                Console.WriteLine(message);
                isValid = float.TryParse(Console.ReadLine(), out value);

                if (!isValid)
                {
                    PrintError(ErrorMessage);
                }
            }
            while (!isValid);
            return value;
        }


        /*
        public static T ReadNum<T>(string message)
        {
            bool isValid;
            T value = default!;
            do
            {
                if(typeof(T) == typeof(int))
                {
                    isValid = int.TryParse(Console.ReadLine(), out int temp);

                    if (isValid)
                    {
                        value = (T)(object)temp;
                    }
                }
                else if (typeof(T) == typeof(float))
                {
                    isValid = float.TryParse(Console.ReadLine(), out float temp);

                    if (isValid)
                    {
                        value = (T)(object)temp;
                    }
                }
                else if (typeof(T) == typeof(double))
                {
                    isValid = double.TryParse(Console.ReadLine(), out double temp);

                    if (isValid)
                    {
                        value = (T)(object)temp;
                    }
                }
                else
                {
                    throw new NotSupportedException();
                }

                if (!isValid)
                {
                    PrintError(ErrorMessage);
                }
            }
            while (!isValid);

            return value;
        }*/

        

    }
}
