namespace ContactBookApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello this is a ContactBookApp now you will move on to the program!");
            Thread.Sleep(3000);
            Console.Clear();

            int count = 0;

            bool a = true;
            while (a)
            {
                Console.WriteLine("Please select your proccess");
                Console.WriteLine("1-Add Contact");
                Console.WriteLine("2-View Contacts");
                Console.WriteLine("3-Search Contact");
                Console.WriteLine("4-Exit");
                Console.WriteLine("Please select your operation with defined numbers. (1-2-3-4)");
                String option = Console.ReadLine(); 
                            

                switch (option)
                {
                    case "1":
                        if (count >= 50)
                        {
                            Console.Clear();
                            Console.WriteLine("List is full sorry");
                            break;
                        }
                        else
                        {
                            Console.Clear();
                            operations.names[count] = operations.nameadder();
                            operations.Pnumbers[count] = operations.phoneAdder();
                            count++;
                            break;
                        }
                    
                    case "2":
                        operations.viewList();
                        break;
        
                    case "3":
                        operations.searchContact();
                        break;
                            
                    case "4":
                        operations.exit();
                        break;

                    default:
                        Console.WriteLine("Please select a number with in 1-2-3-4");
                        option = Console.ReadLine();
                        continue;

                }

            
            
            }


            Console.ReadKey();
        }
    }
}
