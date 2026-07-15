using System;
using System.Collections.Generic;
using System.Linq;

List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

var evenNumbers = from n in numbers
                  where n % 2 == 0
                  select n;

Console.Write("Even Numbers: ");
foreach (var num in evenNumbers)
{
    Console.Write(num + " ");
}
Console.WriteLine();

var oddNumbers = from n in numbers
                 where n % 2 != 0
                 select n;

Console.Write("Odd Numbers: ");
foreach (var num in oddNumbers)
{
    Console.Write(num + " ");
}  
Console.WriteLine();

var greaterThanFive = from n in numbers
                      where n > 5
                      select n;

Console.Write("Numbers greater than 5: ");
foreach (var num in greaterThanFive)
{
    Console.Write(num + " ");
}
Console.WriteLine();
