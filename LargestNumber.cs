using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class LargestNumber
    {
        internal void Largest()
        {
            //Console.Write("Enter the Number : ");
            //int n = int.Parse(Console.ReadLine());
            int[] arr = { 4, 5, 5, 6, 3, 1, 9 };
            int largest = arr[0];
            for(int i=1; i<arr.Length; i++)
            {
                if (arr[i] < largest)
                {
                    largest = arr[i];
                }
            }
            Console.WriteLine("this number is Largest Numbar : = " + largest);
        }
    }
}
