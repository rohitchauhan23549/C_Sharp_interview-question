using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class ArmstrongNumber
    {
        public void armstrong()
        {
            Console.Write("Enter the Number  : ");
            int n = int.Parse(Console.ReadLine());
            int orginal = n;
            int digits = n.ToString().Length;
            int sum = 0;
            while (n > 0){
                int r = n % 10;
                sum = sum +(int)Math.Pow(r,digits);
                n = n / 10;
            }
            if (sum == orginal)
            {
                Console.WriteLine("This number is Armstrong ");
            }
            else
            {
                Console.WriteLine("Not Armstrong Number ");
            }
        }
    }
}
