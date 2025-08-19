namespace ConsoleApp21
{
    internal class Program
    {

            static void Main()
            {
                List<int> numbers = new List<int>();
                bool quit = false;

                while (!quit)
                {
                    Console.WriteLine("Menu:");
                    Console.WriteLine("P - Print numbers");
                    Console.WriteLine("A - Add a number");
                    Console.WriteLine("M - Display mean of the numbers");
                    Console.WriteLine("S - Display the smallest number");
                    Console.WriteLine("L - Display the largest number");
                    Console.WriteLine("F - Find a number in the list");
                    Console.WriteLine("C - Clear the list");
                    Console.WriteLine("O - Sort ascending");
                    Console.WriteLine("D - Sort descending");
                    Console.WriteLine("R - Reverse the list");
                    Console.WriteLine("Q - Quit");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine();
                    if (choice == null) choice = "";
                    choice = choice.ToLower();

                    if (choice == "p")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ ");
                            foreach (int n in numbers)
                            {
                                Console.Write(n + " ");
                            }
                            Console.WriteLine("]");
                        }
                    }
                    else if (choice == "a")
                    {
                        Console.Write("Enter an integer to add: ");
                        string input = Console.ReadLine();
                        int num;
                        if (int.TryParse(input, out num))
                        {
                            if (numbers.Contains(num))
                            {
                                Console.WriteLine(num + " is already in the list - duplicates not allowed");
                            }
                            else
                            {
                                numbers.Add(num);
                                Console.WriteLine(num + " added");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input - please enter an integer");
                        }
                    }
                    else if (choice == "m")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            int sum = 0;
                            foreach (int n in numbers)
                            {
                                sum += n;
                            }
                            double mean = (double)sum / numbers.Count;
                            Console.WriteLine("The mean is " + mean);
                        }
                    }
                    else if (choice == "s")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];
                            foreach (int n in numbers)
                            {
                                if (n < smallest)
                                {
                                    smallest = n;
                                }
                            }
                            Console.WriteLine("The smallest number is " + smallest);
                        }
                    }
                    else if (choice == "l")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];
                            foreach (int n in numbers)
                            {
                                if (n > largest)
                                {
                                    largest = n;
                                }
                            }
                            Console.WriteLine("The largest number is " + largest);
                        }
                    }
                    else if (choice == "f")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("The list is empty - nothing to search");
                        }
                        else
                        {
                            Console.Write("Enter number to search: ");
                            string input = Console.ReadLine();
                            int num;
                            if (int.TryParse(input, out num))
                            {
                                if (numbers.Contains(num))
                                {
                                    int index = numbers.IndexOf(num);
                                    Console.WriteLine(num + " found at index " + index);
                                }
                                else
                                {
                                    Console.WriteLine(num + " not found");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid input - please enter an integer");
                            }
                        }
                    }
                    else if (choice == "c")
                    {
                        numbers.Clear();
                        Console.WriteLine("List cleared");
                    }
                    else if (choice == "o") // sort ascending
                    {
                        numbers.Sort();
                        Console.WriteLine("List sorted ascending");
                    }
                    else if (choice == "d") // sort descending
                    {
                        numbers.Sort();
                        numbers.Reverse();
                        Console.WriteLine("List sorted descending");
                    }
                    else if (choice == "r")
                    {
                        numbers.Reverse();
                        Console.WriteLine("List reversed");
                    }
                    else if (choice == "q")
                    {
                        Console.WriteLine("Goodbye");
                        quit = true;
                    }
                    else
                    {
                        Console.WriteLine("Unknown selection, please try again");
                    }
                }
            }
        }

    }

