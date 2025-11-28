using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INTERVIEW_PRAC
{
    public class Class1
    {

        //            //Console.WriteLine("enetr the number");
        //            //int i=int.Parse(Console.ReadLine());

        //            //if (i%2==0)
        //            //{
        //            //    Console.WriteLine("its a even number");


        //            //}
        //            //else
        //            //{
        //            //    Console.WriteLine("its a odd number");
        //            //}

        //            //Console.WriteLine("Enter the Number");
        //            //int i = int.Parse(Console.ReadLine());

        //            //Console.WriteLine("Enter the Range");
        //            //int j = int.Parse(Console.ReadLine());
        //            //int x;
        //            //for (x = 1; x <= j; x++)
        //            //{

        //            //    Console.WriteLine(i + "*" + x + "=" + x * i);
        //            //}

        //            Console.WriteLine("Enter the Number");
        //            int i = int.Parse(Console.ReadLine());

        //            Console.WriteLine("Enter the Range");
        //            int j = int.Parse(Console.ReadLine());
        //            int res;
        //            int k = 1;



        //            while (k<= j)


        //            {
        //                res = i* k;
        //                Console.WriteLine(i+"*"+k+"="+res);
        //                k++;


        //            }

        


        static void Main()
        {
            int[] marks = new int[5];
            Console.WriteLine("Enter marks of 5 subjects:");

            // Taking marks input
            for (int i = 0; i < 5; i++)
            {
                Console.Write("Subject " + (i + 1) + ": ");
                marks[i] = Convert.ToInt32(Console.ReadLine());
            }

            // Count failed subjects
            int failedCount = 0;
            for (int i = 0; i < 5; i++)
            {
                if (marks[i] < 35)
                {
                    failedCount++;
                }
            }
            // Show pass or fail
            if (failedCount > 0)
            {
                Console.WriteLine($"\nResult: FAIL ({failedCount} subject(s) failed)");
            }
            else
            {
                Console.WriteLine("\nResult: PASS");
            }

            // Calculate average
            int total = 0;
            for (int i = 0; i < 5; i++)
            {
                total += marks[i];
            }

            double average = total / 5.0;
            Console.WriteLine("Average Marks: " + average);

            // Award class BASED ONLY ON AVERAGE
            Console.Write("Class Awarded: ");
            if (average >= 75)
                Console.WriteLine("DISTINCTION");
            else if (average >= 60)
                Console.WriteLine("FIRST CLASS");
            else if (average >= 50)
                Console.WriteLine("SECOND CLASS");
            else if (average >= 35)
                Console.WriteLine("THIRD CLASS");
            else
                Console.WriteLine("NO CLASS");
        }
    }

}

