using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mini Project Student Utility Management System

            // Student Profile Data
            string name = "";
            string lastName = "";
            int age = 0;
            string city = "";
            char groupLetter = ' ';
            bool fullTime = false;
            bool hasProfile = false;

            // Main Menu
            int userChoose;

            do
            {
                Console.WriteLine("============================");
                Console.WriteLine("STUDENT UTILITY MANAGEMENT");
                Console.WriteLine("============================\n");

                Console.WriteLine("1. Student Profile");
                Console.WriteLine("2. Grade Management");
                Console.WriteLine("3. Budget Calculator");
                Console.WriteLine("4. Math Toolkit");
                Console.WriteLine("5. Text Analyzer");
                Console.WriteLine("6. Exit\n");

                Console.Write("Choose an option: ");
                userChoose = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine();

                switch (userChoose)
                {
                    // MODULE 1 - STUDENT PROFILE
                    case 1:
                        {
                            Console.Write("Enter your first name: ");
                            name = Console.ReadLine();

                            Console.Write("Enter your last name: ");
                            lastName = Console.ReadLine();

                            Console.Write("Enter your age: ");
                            age = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Enter your city: ");
                            city = Console.ReadLine();

                            Console.Write("Enter your group letter: ");
                            groupLetter = Convert.ToChar(Console.ReadLine());

                            Console.Write("Are you a full-time student? (true/false): ");
                            fullTime = Convert.ToBoolean(Console.ReadLine());

                            hasProfile = true;

                            int ageNextYear = age + 1;

                            Console.WriteLine("\n===== STUDENT PROFILE =====");

                            Console.WriteLine($"Name: {name}");
                            Console.WriteLine($"Last Name: {lastName}");
                            Console.WriteLine($"Name in uppercase: {name.ToUpper()}");
                            Console.WriteLine($"Age: {age}");
                            Console.WriteLine($"Age in months: {12 * age}");
                            Console.WriteLine($"Age next year: {ageNextYear}");
                            Console.WriteLine($"City: {city}");
                            Console.WriteLine($"Group Letter: {groupLetter}");
                            Console.WriteLine($"Full-time student: {fullTime}");

                            break;
                        }

                    // MODULE 2 - GRADE MANAGEMENT
                    case 2:
                        {
                            Console.WriteLine("===== GRADE MANAGEMENT =====");

                            Console.Write("Enter your first grade: ");
                            double grade1 = Convert.ToDouble(Console.ReadLine());

                            while (grade1 < 2 || grade1 > 6)
                            {
                                Console.WriteLine("Invalid grade! Enter a grade between 2 and 6:");
                                grade1 = Convert.ToDouble(Console.ReadLine());
                            }

                            Console.Write("Enter your second grade: ");
                            double grade2 = Convert.ToDouble(Console.ReadLine());

                            while (grade2 < 2 || grade2 > 6)
                            {
                                Console.WriteLine("Invalid grade! Enter a grade between 2 and 6:");
                                grade2 = Convert.ToDouble(Console.ReadLine());
                            }

                            Console.Write("Enter your third grade: ");
                            double grade3 = Convert.ToDouble(Console.ReadLine());

                            while (grade3 < 2 || grade3 > 6)
                            {
                                Console.WriteLine("Invalid grade! Enter a grade between 2 and 6:");
                                grade3 = Convert.ToDouble(Console.ReadLine());
                            }

                            double average = (grade1 + grade2 + grade3) / 3;

                            Console.WriteLine("\n===== RESULTS =====");
                            Console.WriteLine($"First grade: {grade1}");
                            Console.WriteLine($"Second grade: {grade2}");
                            Console.WriteLine($"Third grade: {grade3}");
                            Console.WriteLine($"Average grade: {average:F2}");

                            if (average < 3.00)
                            {
                                Console.WriteLine("Student failed.");
                            }
                            else if (average <= 3.49)
                            {
                                Console.WriteLine("Satisfactory.");
                            }
                            else if (average <= 4.49)
                            {
                                Console.WriteLine("Good.");
                            }
                            else if (average <= 5.49)
                            {
                                Console.WriteLine("Very Good.");
                            }
                            else
                            {
                                Console.WriteLine("Excellent.");
                            }

                            if (hasProfile)
                            {
                                if (average >= 5.50 && fullTime)
                                {
                                    Console.WriteLine("Congratulations! You qualify for a scholarship.");
                                }
                                else
                                {
                                    Console.WriteLine("You do not qualify for a scholarship.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Create a student profile to check scholarship eligibility.");
                            }

                            break;
                        }

                    // MODULE 3 - BUDGET CALCULATOR
                    case 3:
                        {
                            Console.WriteLine("===== BUDGET CALCULATOR =====");

                            Console.Write("Enter your monthly budget: ");
                            double monthlyBudget = Convert.ToDouble(Console.ReadLine());

                            if (monthlyBudget < 0)
                            {
                                Console.WriteLine("Invalid budget! Budget cannot be negative.");
                                break;
                            }

                            Console.Write("Enter food expenses: ");
                            double foodExpenses = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter transport expenses: ");
                            double transportExpenses = Convert.ToDouble(Console.ReadLine());

                            Console.Write("Enter other expenses: ");
                            double otherExpenses = Convert.ToDouble(Console.ReadLine());

                            double totalExpenses = foodExpenses + transportExpenses + otherExpenses;

                            double remainingBudget = monthlyBudget - totalExpenses;

                            double savingPercentage = 0;

                            if (monthlyBudget > 0)
                            {
                                savingPercentage = (remainingBudget / monthlyBudget) * 100;
                            }

                            if (totalExpenses > monthlyBudget)
                            {
                                Console.WriteLine("\nWARNING: Your expenses exceed your budget!");
                            }

                            Console.WriteLine("\n===== BUDGET RESULTS =====");

                            Console.WriteLine($"Monthly budget: {monthlyBudget:F2}");
                            Console.WriteLine($"Food expenses: {foodExpenses:F2}");
                            Console.WriteLine($"Transport expenses: {transportExpenses:F2}");
                            Console.WriteLine($"Other expenses: {otherExpenses:F2}");
                            Console.WriteLine($"Total expenses: {totalExpenses:F2}");
                            Console.WriteLine($"Remaining budget: {remainingBudget:F2}");
                            Console.WriteLine($"Savings percentage: {savingPercentage:F2}%");

                            break;
                        }

                    // MODULE 4 - MATH TOOLKIT
                    case 4:
                        {
                            bool inMathMenu = true;

                            while (inMathMenu)
                            {
                                Console.WriteLine("\n===== MATH TOOLKIT =====");

                                Console.WriteLine("1. Square Root");
                                Console.WriteLine("2. Power Calculator");
                                Console.WriteLine("3. Absolute Value");
                                Console.WriteLine("4. Maximum Number");
                                Console.WriteLine("5. Minimum Number");
                                Console.WriteLine("6. Return to Main Menu");

                                Console.Write("\nChoose an option: ");
                                int mathChoice = Convert.ToInt32(Console.ReadLine());

                                switch (mathChoice)
                                {
                                    case 1:
                                        {
                                            Console.Write("Enter a number: ");
                                            double sqrtNum = Convert.ToDouble(Console.ReadLine());

                                            if (sqrtNum >= 0)
                                            {
                                                Console.WriteLine($"Square Root: {Math.Sqrt(sqrtNum)}");
                                            }
                                            else
                                            {
                                                Console.WriteLine("Cannot calculate square root of a negative number.");
                                            }

                                            break;
                                        }

                                    case 2:
                                        {
                                            Console.Write("Enter base number: ");
                                            double baseNum = Convert.ToDouble(Console.ReadLine());

                                            Console.Write("Enter exponent: ");
                                            double exponent = Convert.ToDouble(Console.ReadLine());

                                            Console.WriteLine($"Result: {Math.Pow(baseNum, exponent)}");

                                            break;
                                        }

                                    case 3:
                                        {
                                            Console.Write("Enter a number: ");
                                            double absNum = Convert.ToDouble(Console.ReadLine());

                                            Console.WriteLine($"Absolute Value: {Math.Abs(absNum)}");

                                            break;
                                        }

                                    case 4:
                                        {
                                            Console.Write("Enter first number: ");
                                            double maxA = Convert.ToDouble(Console.ReadLine());

                                            Console.Write("Enter second number: ");
                                            double maxB = Convert.ToDouble(Console.ReadLine());

                                            Console.WriteLine($"Maximum: {Math.Max(maxA, maxB)}");

                                            break;
                                        }

                                    case 5:
                                        {
                                            Console.Write("Enter first number: ");
                                            double minA = Convert.ToDouble(Console.ReadLine());

                                            Console.Write("Enter second number: ");
                                            double minB = Convert.ToDouble(Console.ReadLine());

                                            Console.WriteLine($"Minimum: {Math.Min(minA, minB)}");

                                            break;
                                        }

                                    case 6:
                                        {
                                            Console.WriteLine("Returning to Main Menu...");
                                            inMathMenu = false;

                                            break;
                                        }

                                    default:
                                        {
                                            Console.WriteLine("Invalid choice! Enter a number from 1 to 6.");
                                            break;
                                        }
                                }
                            }

                            break;
                        }

                    // MODULE 5 - TEXT ANALYZER
                    case 5:
                        {
                            Console.WriteLine("===== TEXT ANALYZER =====");

                            Console.Write("Enter a sentence: ");
                            string sentence = Console.ReadLine();

                            Console.WriteLine("\n===== TEXT INFORMATION =====");

                            Console.WriteLine($"Length: {sentence.Length}");
                            Console.WriteLine($"Uppercase: {sentence.ToUpper()}");
                            Console.WriteLine($"Lowercase: {sentence.ToLower()}");

                            Console.Write("Enter a search word: ");
                            string searchWord = Console.ReadLine();

                            bool containsWord = sentence.Contains(searchWord);

                            if (containsWord)
                            {
                                Console.WriteLine("The sentence contains the word.");
                            }
                            else
                            {
                                Console.WriteLine("The sentence does not contain the word.");
                            }

                            Console.Write("Enter a replacement word: ");
                            string replacementWord = Console.ReadLine();

                            string updatedSentence = sentence.Replace(searchWord, replacementWord);

                            Console.WriteLine($"Updated sentence: {updatedSentence}");

                            if (sentence.Length >= 5)
                            {
                                string firstFive = sentence.Substring(0, 5);
                                Console.WriteLine($"First five characters: {firstFive}");
                            }
                            else
                            {
                                Console.WriteLine("The sentence is too short for Substring(0, 5).");
                            }

                            break;
                        }

                    // EXIT
                    case 6:
                        {
                            Console.WriteLine("Exiting Student Utility Management System...");
                            break;
                        }

                    default:
                        {
                            Console.WriteLine("Invalid option! Please choose from 1 to 6.");
                            break;
                        }
                }

                Console.WriteLine();

            } while (userChoose != 6);

            Console.WriteLine("Thank you for using the system!");

        }
    }
}
