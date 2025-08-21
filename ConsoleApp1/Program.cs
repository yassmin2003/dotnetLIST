using System.Text;

List<int> num = new List<int> { 1, 2, 29, 3, 30, 4, 5, 50 };

string[] arr = ["pls select letter from the following list: ",
                "P - Print numbers",
                "A - Add a number",
                "M - Display mean of the numbers",
                "S - Display the smallest number",
                "L - Display the largest number",
                "C - Clear List",
                "I - Index of a number",
                "U - Ascend List",
                "D - Descend List",
                "R - Reverse List",
                "W - Swap two numbers in list",
                "Q - Quit",
                ];

while (true)
{
    for (int i = 0; i < arr.Length; i++)
    {
        Console.WriteLine(arr[i]);
    }
    string choice = Console.ReadLine();

    switch (choice)
    {
        case ("p"):
        case ("P"):
            Print(num);
            break;
        case ("a"):
        case ("A"):
            Add(num);
            break;
        case ("m"):
        case ("M"):
            Mean(num);
            break;
        case ("s"):
        case ("S"):
            Smallest(num);
            break;
        case ("l"):
        case ("L"):
            Largest(num);
            break;
        case ("q"):
        case ("Q"):
            Quit();
            break;
        case ("C"):
        case ("c"):
            Clear(num);
            break;
        case ("i"):
        case ("I"):
            Index(num);
            break;
        case ("U"):
        case ("u"):
            Ascending(num);
            break;
        case ("d"):
        case ("D"):
            Descending(num);
            break;
        case ("r"):
        case ("R"):
            Reverse(num);
            break;
        case ("W"):
        case ("w"):
            Swap(num);
            break;
        default:
            Console.WriteLine("Unknown selection, please try again");
            break;
    }


}

void Print(List<int> num)
{
    if (num.Count > 0)
    {
        Console.Write("[");
        for (int i = 0; i < num.Count; i++)
        {
            Console.Write($"{num[i]} ");
        }
        Console.WriteLine("]");

    }
    else
    {
        Console.WriteLine("Empty List");
    }


}

bool Add(List<int> num)
{
    Console.WriteLine("pls enter number to be added: ");
    int x = Convert.ToInt32(Console.ReadLine());

    for (int i = 0; i < num.Count; i++)
    {
        if (x == num[i])
        {
            Console.WriteLine("duplicate cannot add number");
            return false;

        }
    }
    num.Add(x);
    if (num[num.Count - 1] == x)
    {
        Console.WriteLine($"{x} is added");
        return true;
    }
    else
    {
        Console.WriteLine("error in adding");
        return false;
    }



}

void Mean(List<int> num)
{
    if (num.Count > 0)
    {

        int sum = 0;
        for (int i = 0; i < num.Count; i++)
        {
            sum += num[i];
        }
        Console.WriteLine($"Average = {sum / num.Count}");


    }
    else
    {
        Console.WriteLine("Empty List cant calc mean");
    }
}

void Smallest(List<int> num)
{
    if (num.Count > 0)
    {
        int smallest = num[0];
        for (int i = 0; i < num.Count; i++)
        {
            if (num[i] < smallest)
            {
                smallest = num[i];
            }
        }
        Console.WriteLine($"Smallest num is {smallest} ");


    }
    else
    {
        Console.WriteLine("Empty List cant find smallest");
    }
}

void Largest(List<int> num)
{
    if (num.Count > 0)
    {
        int largest = num[0];
        for (int i = 0; i < num.Count; i++)
        {
            if (num[i] > largest)
            {
                largest = num[i];
            }
        }
        Console.WriteLine($"largest num is {largest} ");


    }
    else
    {
        Console.WriteLine("Empty List cant find largest");
    }
}

void Quit()
{
    Console.WriteLine("Goodbye ");
    Environment.Exit(0);



}

void Clear(List<int> num)
{
    num.Clear();
    if (num.Count == 0)
    {
        Console.WriteLine("List Cleared ");
    }
    else
    {
        Console.WriteLine("failed to clear");
    }



}

void Index(List<int> num)
{
    Console.WriteLine("pls enter number to be searched for: ");
    int x = Convert.ToInt32(Console.ReadLine());

    for (int i = 0; i < num.Count; i++)
    {
        if (x == num[i])
        {
            Console.WriteLine($"Number {x} is found with index {i}");
            break;
        }

    }
    Console.WriteLine("Number entered not found");


}

void Ascending(List<int> num)
{


    if (num.Count > 0)
    {

        for (int i = 0; i < num.Count; i++)
        {
            for (int j = 0; j < num.Count; j++)
            {
                if (j < num.Count - 1)
                {
                    if (num[j] > num[j + 1])
                    {
                        int x = num[j];
                        num[j] = num[j + 1];
                        num[j + 1] = x;

                    }
                }
            }
        }

        Console.WriteLine("ascended");


    }
    else
    {
        Console.WriteLine("Empty List cant ascend");
    }



}

void Descending(List<int> num)
{


    if (num.Count > 0)
    {

        for (int i = 0; i < num.Count; i++)
        {
            for (int j = 0; j < num.Count; j++)
            {
                if (j < num.Count - 1)
                {
                    if (num[j] < num[j + 1])
                    {
                        int x = num[j];
                        num[j] = num[j + 1];
                        num[j + 1] = x;

                    }
                }
            }
        }

        Console.WriteLine("descended");
    }
    else
    {
        Console.WriteLine("Empty List cant descend");
    }



}

void Reverse(List<int> num)
{
    List<int> rev = new List<int>(num);

    if (num.Count > 0)
    {

        for (int i = 0; i < num.Count; i++)
        {
            rev[i] = num[num.Count - 1 - i];
        }

        for (int i = 0; i < num.Count; i++)
        {
            num[i] = rev[i];
        }

        Console.WriteLine("Reversed");
    }
    else
    {
        Console.WriteLine("Empty List cant reverse");
    }



}

void Swap(List<int> num)
{
    Console.WriteLine("pls enter first number for swapping: ");
    int x = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("pls enter second number for swapping: ");
    int y = Convert.ToInt32(Console.ReadLine());

    bool founded1 = false, founded2 = false;
    int ind1 = 0, ind2 = 0;
    if (num.Count > 0)
    {
        for (int i = 0; i < num.Count; i++)
        {
            if (num[i] == x)
            {
                ind1 = i;
                founded1 = true;

            }
            if (num[i] == y)
            {
                ind2 = i;
                founded2 = true;

            }
        }
        if (founded1 && founded2)
        {
            int temp = num[ind1];
            num[ind1] = num[ind2];
            num[ind2] = temp;
            Console.WriteLine("Swapped successfully");

        }
        else
        {
            Console.WriteLine("numbers not found");
        }



    }

    else
    {
        Console.WriteLine("Empty List cant swap");
    }

}