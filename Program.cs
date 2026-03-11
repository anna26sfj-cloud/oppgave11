
using System.Data;

int n = 7; 

for (int row = 0; row < n; row++)

{
    for (int col = 0; col < n; col++)
    {
        if (col == row || col == n - row - 1)
{ 
    Console.Write("*"); 
    }
else
        {
            Console.Write(" ");
        }
    }
    Console.WriteLine();
}




