using Modular_design_opt.Activities;
using Modular_design_opt.Helpers;
using System;
using System.Text;

namespace Modular_desing
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string input = "";
            int convertedInput;
            bool exit = false;

            while (!exit)
            {
                try
                {
                    PrintManager.PrintMenu();

                    input = Console.ReadLine();
                    convertedInput = int.Parse(input);
                    Console.WriteLine("");

                    switch (convertedInput)
                    {
                        case 0: exit = true; break;
                        case 1: ActivityOne.ActivityOneOne(); break;
                        case 2: ActivityOne.ActivityOneTwo(); break;
                        case 3: ActivityOne.ActivityOneThree(); break;
                        case 4: ActivityOne.ActivityOneFour(); break;
                        case 5: ActivityOne.ActivityOneFive(); break;
                        case 6: ActivityTwo.ActivityTwoOne(); break;
                        case 7: ActivityTwo.ActivityTwoTwo(); break;
                        case 8: ActivityTwo.ExerciseTwoThree(); break;
                        case 9: ActivityTwo.ActivityTwoFour(); break;
                       
                        default:
                            ErrorManager.PrintError(ErrorManager.NotValidMsg);
                            break;
                    }
                    if (!exit)
                    {
                        Console.ReadKey();
                    }
                }
                catch (IOException)
                {
                    ErrorManager.PrintError(ErrorManager.IOErrorMsg);
                    Console.ReadKey();
                }
                catch (ArgumentNullException)
                {
                    ErrorManager.PrintError(ErrorManager.ArgumentNullErrorMsg);
                    Console.ReadKey();
                }
                catch (OverflowException)
                {
                    ErrorManager.PrintError(ErrorManager.OverFlowErrorMsg);
                    Console.ReadKey();
                }
                catch (FormatException)
                {
                    ErrorManager.PrintError(ErrorManager.FormatExceptionErrorMsg);
                    Console.ReadKey();
                }
                catch (IndexOutOfRangeException)
                {
                    ErrorManager.PrintError(ErrorManager.IndexOutOfRangeMsg);
                    Console.ReadKey();
                }
                catch (Exception)
                {
                    ErrorManager.PrintError(ErrorManager.UnknownError);
                    Console.ReadKey();
                }
            }
        }

    }
}
}