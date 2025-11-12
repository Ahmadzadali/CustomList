using Custom;
using Custom.Exceptions;


CustomList<int> list = new CustomList<int>();
while (true)
{
    Console.WriteLine("Enter your choice :");
    Console.WriteLine("1-Add method ");
    Console.WriteLine("2-AddRange method ");
    Console.WriteLine("3-Insert method ");
    Console.WriteLine("4-InsertRange method");
    Console.WriteLine("5-Find method ");
    Console.WriteLine("6-Remove method");
    Console.WriteLine("7-RemoveAt method ");
    Console.WriteLine("8-Clear method ");
    Console.WriteLine("9-Exit");
    int choice = int.Parse(Console.ReadLine());
    if (choice == 0)
        break;
    try
    {
        switch (choice)
        {
            case 1:
                Console.WriteLine("Enter number to add list");
                int num = int.Parse(Console.ReadLine());
                list.Add(num);
                break;
            case 2:
                Console.Write("Enter collection for adding list: ");
                string input = Console.ReadLine();
                string[] parts = input.Split(' '); 
                int count = 0;
                for (int i = 0; i < parts.Length; i++)
                {
                    if (!string.IsNullOrWhiteSpace(parts[i])) count++;
                }

                int[] numbers = new int[count];
                int index = 0;

                for (int i = 0; i < parts.Length; i++)
                {
                    string part = parts[i].Trim();
                    if (part == "") continue;
                    if (int.TryParse(part, out int number))
                    {
                        numbers[index++] = number;
                    }
                    else
                    {
                        throw new InvalidConvertException($"'{parts[i]}' is not a valid integer.");
                    }
                }

                list.AddRange(numbers);

                break;
            case 3:
                Console.WriteLine("Enter index to Insert");
                int index2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter number to Insert");
                int num1 = int.Parse(Console.ReadLine());
                list.Insert(index2, num1);
                break;
            case 4:
                //Sirf bu case 4 u searchingnen yazmisam cunku heccure alinmrdi
                Console.Write("Enter index to InsertRange at: ");
                int idx = int.Parse(Console.ReadLine());

                Console.Write("Enter numbers to InsertRange : ");
                string arrInput = Console.ReadLine();

                string[] arrParts = arrInput.Split(',');

                int countt = 0;
                for (int i = 0; i < arrParts.Length; i++)
                {
                    string[] arrPartsSpacace = arrParts[i].Split(' ');
                    for (int j = 0; j < arrPartsSpacace.Length; j++)
                    {
                        if (!string.IsNullOrWhiteSpace(arrPartsSpacace[j]))
                            countt++;
                    }
                }

                int[] arrNumbers = new int[countt];
                int indexx = 0;

                for (int i = 0; i < arrParts.Length; i++)
                {
                    string[] arrPartsSpace = arrParts[i].Split(' ');
                    for (int j = 0; j < arrPartsSpace.Length; j++)
                    {
                        string part = arrPartsSpace[j].Trim();
                        if (part == "") continue;

                        if (int.TryParse(part, out int number))
                        {
                            arrNumbers[indexx++] = number;
                        }
                        else
                        {
                            throw new InvalidConvertException($"'{part}' is not a valid integer.");
                        }
                    }
                }

                list.InsertRange(idx, arrNumbers);
                break;

            case 5:
                Console.WriteLine("Enter number to find");
                int find = int.Parse(Console.ReadLine());
                list.Find(find);
                break;
            case 6:
                Console.WriteLine("Enter number to remove");
                int rem = int.Parse(Console.ReadLine());
                if (!list.Remove(rem))
                    Console.WriteLine("Not found in the list");
                break;
            case 7:
                Console.WriteLine("Enter index to RemoveAt");
                int ind = int.Parse(Console.ReadLine());
                list.RemoveAt(ind);
                break;
            case 8:
                list.Clear();
                Console.WriteLine("List is cleared");
                break;
            case 9:
                return;
            default:
                Console.WriteLine("Invalid choice");
                break;
        }

        Console.WriteLine("Your list is " + list);


    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}








