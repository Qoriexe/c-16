using System;
using System.Collections.Generic;

namespace c_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> students = new List<string>();
            Dictionary<string, int> scores = new Dictionary<string, int>();

            while (true)
            {
                Console.WriteLine("\n1. studentis damateba");
                Console.WriteLine("2. studentis dzebna");
                Console.WriteLine("3. qulis ganaxleba");
                Console.WriteLine("4. yvela studentis chveneba");
                Console.WriteLine("5. gamosvla");

                Console.Write("airchiet moqmedeba: ");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:

                        Console.Write("sheiyvanet studentis saxeli: ");
                        string name = Console.ReadLine();

                        Console.Write("sheiyvanet qula: ");
                        int score = int.Parse(Console.ReadLine());

                        students.Add(name);
                        scores.Add(name, score);

                        Console.WriteLine("studenti daemata!");
                        break;


                    case 2:

                        Console.Write("sheiyvanet studentis saxeli: ");
                        string searchName = Console.ReadLine();

                        if (scores.ContainsKey(searchName))
                        {
                            Console.WriteLine(
                                "qula: " + scores[searchName]
                            );
                        }
                        else
                        {
                            Console.WriteLine("studenti ver moidzebna");
                        }

                        break;


                    case 3:

                        Console.Write("sheiyvanet studentis saxeli: ");
                        string updateName = Console.ReadLine();

                        if (scores.ContainsKey(updateName))
                        {
                            Console.Write("sheiyvanet axali qula: ");
                            int newScore = int.Parse(Console.ReadLine());

                            scores[updateName] = newScore;

                            Console.WriteLine("qula ganaxlda!");
                        }
                        else
                        {
                            Console.WriteLine("studenti ver moidzebna");
                        }

                        break;


                    case 4:

                        Console.WriteLine("\nstudentebis sia:");

                        foreach (string student in students)
                        {
                            Console.WriteLine(
                                student + " - " + scores[student]
                            );
                        }

                        break;


                    case 5:
                        return;


                    default:
                        Console.WriteLine("araswori archevani");
                        break;
                }
            }
        }
    }
}