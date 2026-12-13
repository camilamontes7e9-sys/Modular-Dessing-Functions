using Modular_design_opt.Helpers;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace Modular_design_opt.Activities
{
    public class ActivityTwo
    {
        //2.1

        // true if number is a multiple of 3
        static bool IsMultipleOfThree(int number) => number % 3 == 0 ? true : false;

        // next even number strictly greater than number
        static int NextEven(int number) => number % 2 == 0 ? number + 2 : number + 1;


        //Activity method 
        public static void ActivityTwoOne()
        {
            const string InputMsg = "Enter a number to see if it is a multiple of 3 (-1 to exit): ";
            const string NotMultipleMsg = "Not a multiple of 3";
            const string NextEvenMsg = "Next even: {0}";
            const string ExitMsg = "Exiting...";

            int input;
            bool isValid = false;

            do
            {
                input = ErrorManager.ReadInt(InputMsg);

                if (input == -1)
                {
                    Console.WriteLine(ExitMsg);
                    Console.ReadKey();
                    isValid = true;
                }
                else if (IsMultipleOfThree(input))
                {
                    int nextEven = NextEven(input);
                    Console.WriteLine(NextEvenMsg, nextEven);
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine(NotMultipleMsg);
                    Console.ReadKey();
                }
            } while (!isValid);
        }

        //2.2

        // consultation + medication + extra costs + (days * price per day)
        static float TotalCost(int days, float consultationCost, float medicationCost, float extraCosts, float pricePerDay)
        {
            ErrorManager.ThrowIfNegativeValue(days, nameof(days));
            ErrorManager.ThrowIfNegativeValue(consultationCost, nameof(consultationCost));
            ErrorManager.ThrowIfNegativeValue(medicationCost, nameof(medicationCost));
            ErrorManager.ThrowIfNegativeValue(extraCosts, nameof(extraCosts));
            ErrorManager.ThrowIfNegativeValue(pricePerDay, nameof(pricePerDay));

            float total = consultationCost + medicationCost + extraCosts + (days * pricePerDay);
            return ErrorManager.NonNegative(total);
        }

        // total cost - insurance deduction
        static float CostWithInsurance(int days, float consultationCost, float medicationCost, float extraCosts, float pricePerDay, float insuranceDeduction)
        {
            ErrorManager.ThrowIfNegativeValue(insuranceDeduction, nameof(insuranceDeduction));

            float total = TotalCost(days, consultationCost, medicationCost, extraCosts, pricePerDay) - insuranceDeduction;
            return ErrorManager.NonNegative(total);
        }

        // total cost - medication cost - insurance deduction
        static float ReducedCost(int days, float consultationCost, float medicationCost, float extraCosts, float pricePerDay, float insuranceDeduction)
        {
            ErrorManager.ThrowIfNegativeValue(insuranceDeduction, nameof(insuranceDeduction));

            float total = TotalCost(days, consultationCost, medicationCost, extraCosts, pricePerDay) - medicationCost - insuranceDeduction;
            return ErrorManager.NonNegative(total);
        }

        // Activity method
        public static void ActivityTwoTwo()
        {
            const string DaysMsg = "Enter days of stay:";
            const string ConsultationMsg = "Enter consultation cost:";
            const string MedicationMsg = "Enter medication cost:";
            const string ExtraMsg = "Enter extra costs:";
            const string PricePerDayMsg = "Enter price per day:";
            const string InsuranceMsg = "Enter insurance deduction:";
            const string TotalCostMsg = "Total cost: {0}";
            const string InsuranceCostMsg = "Cost with insurance: {0}";
            const string ReducedCostMsg = "Reduced cost: {0}";

            int days;
            float consultationCost, medicationCost, extraCosts, pricePerDay, insuranceDeduction, totalCost, insuranceCost, reducedCost;

            try
            {
                days = ErrorManager.ReadInt(DaysMsg);
                consultationCost = ErrorManager.ReadFloat(ConsultationMsg);
                medicationCost = ErrorManager.ReadFloat(MedicationMsg);
                extraCosts = ErrorManager.ReadFloat(ExtraMsg);
                pricePerDay = ErrorManager.ReadFloat(PricePerDayMsg);
                insuranceDeduction = ErrorManager.ReadFloat(InsuranceMsg);

                totalCost = TotalCost(days, consultationCost, medicationCost, extraCosts, pricePerDay);
                insuranceCost = CostWithInsurance(days, consultationCost, medicationCost, extraCosts, pricePerDay, insuranceDeduction);
                reducedCost = ReducedCost(days, consultationCost, medicationCost, extraCosts, pricePerDay, insuranceDeduction);

                Console.WriteLine(TotalCostMsg, totalCost);
                Console.WriteLine(InsuranceCostMsg, insuranceCost);
                Console.WriteLine(ReducedCostMsg, reducedCost);
                Console.ReadKey();
            }
            catch (ArgumentOutOfRangeException)
            {
                ErrorManager.PrintError(ErrorManager.ErrorRange);
                Console.ReadKey();
            }
        }

        //2.3

        //Returns how many vowels or consonants has a word, returns -1 if the type is invalid
        static int CountLetters(string word, char type_)
        {
            const string Vowels = "aeiouàèìòùáéíóúäëïöü";
            int count = 0;

            char type = char.ToLower(type_);
            if (type != 'v' && type != 'c')
            {
                return -1;
            }

            foreach (char ch in word)
            {
                if (char.IsLetter(ch))
                {
                    bool isVowel = Vowels.Contains(char.ToLower(ch));

                    if (type == 'v' && isVowel)
                    {
                        count++;
                    }
                    else if (type == 'c' && !isVowel)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        //Avtivity method
        public static void ActivityTwoThree()
        {
            const string InputNameMsg = "Enter the given name for the character:";
            const string InputTypeMsg = "Enter the type (v) for vowels, (c) for consonants to count them:";
            const string VowelsResultMsg = "Vowels count: {0}";
            const string ConsonantsResultMsg = "Consonants count: {0}";

            string name;
            int numVowels, numCons;
            bool isValid = false;

            while (!isValid)
            {
                Console.WriteLine(InputNameMsg);
                name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    ErrorManager.PrintError(ErrorManager.ArgumentNullErrorMsg);
                    Console.ReadKey();
                }
                else
                {
                    numVowels = CountLetters(name, 'v');
                    numCons = CountLetters(name, 'c');

                    Console.WriteLine(VowelsResultMsg, numVowels);
                    Console.WriteLine(ConsonantsResultMsg, numCons);
                    Console.ReadKey();

                    isValid = true;
                }

            }            
        }



        //2.4

        // true if there is a real solution
        static bool HasSolution(int a, int b, int c) 
        {
            if (a == 0)
            {
                return false;
            }

            double discriminant = ((double)b * b) - (4.0 * a * c);
            return discriminant >= 0;
        }

        // calculates AND shows both roots
        static void PrintRoots(int a, int b, int c) 
        {
            const string RootsMsg = "Roots: x1 = {0:F2}, x2 = {1:F2}";

            float x1 = GetRoot(a, b, c, '+');
            float x2 = GetRoot(a, b, c, '-');

            Console.WriteLine(RootsMsg, x1, x2);
        }

        // returns ONE root ('+' or '-')
        static float GetRoot(int a, int b, int c, char sign) 
        {
            double discriminant = ((double)b * b) - (4.0 * a * c);
            double sqrtDiscriminant = Math.Sqrt(discriminant);

            if (sign == '+')
            {
                return (float)((-b + sqrtDiscriminant) / (2.0 * a));
            }

            return (float)((-b - sqrtDiscriminant) / (2.0 * a));
        }


        //Activity method
        public static void ActivityTwoFour()
        {
            const string InputAMsg = "Enter coefficient a:";
            const string InputBMsg = "Enter coefficient b:";
            const string InputCMsg = "Enter coefficient c:";
            const string NoSolutionMsg = "Error, no real solution (a must not be 0 or discriminant is negative).";

            int a, b, c;

            a = ErrorManager.ReadInt(InputAMsg);
            b = ErrorManager.ReadInt(InputBMsg);
            c = ErrorManager.ReadInt(InputCMsg);

            if (!HasSolution(a, b, c))
            {
                ErrorManager.PrintError(NoSolutionMsg);
            }
            else
            {
                PrintRoots(a, b, c);
            }
        }
    }
}
