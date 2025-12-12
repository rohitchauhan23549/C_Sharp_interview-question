using System;
using System.Collections.Generic;
using System.Text;

namespace Interview_Question
{
    internal class Fibonacci
    {
        internal void fibonicSeies()
        {
            Console.Write("Enter the Number of Fibonacci Series : ");
            int n = int.Parse(Console.ReadLine());
            int a=0, b=1, c;
            int i=1;
            while(i <= n){
                Console.WriteLine(" a =" + a);
                c = a + b;
                a = b;
                b= c;
                i++;
            }
            //Console.WriteLine("this Number of Fibonacci Series : "+)
        }
    }
}
