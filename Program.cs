//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography.X509Certificates;
//using System.Text;
//using System.Threading.Tasks;

//namespace INTERVIEW_PRAC

//{

//    //    public class genric
//    //    {
//    //        //public static bool add<T>(T val1,T val2)
//    //        //{
//    //        //   return val1.Equals(val2);
//    //        //}
//    //        //public class genric
//    //        //{
//    //        //    public static bool str<T>(T val1, T val2)
//    //        //    {
//    //        //        return val1.Equals(val2);
//    //        //    }
//    //        //}

//    //    }
//    public class Program
//    {
//        static void Main()
//        {
//            //string str = "  thia is venky venky.  ";

//            //string str2 = str.Replace("is venky", "is sai ");

//            //string str3=str.Trim();
//            //Console.WriteLine(str3);

//            //string str4 = null ;
//            //int i = null;  
//            //Console.WriteLine(str2);


//            //if (str.Replace("is venky"," is sai"))
//            //{
//            //    Console.WriteLine("true");
//            //}
//            //else

//            //{
//            //    Console.WriteLine("false");
//            //}
//            //int?i =null;
//            //company value = company.amazon;

//            //foreach(string s in Enum.GetNames(typeof(company) ))
//            //    {
//            //    Console.WriteLine(s);
//            //    }

//            //foreach (int s in Enum.GetValues(typeof(company)))
//            //{ Console.WriteLine(s+":"+(company)s); }

//            //company company = new company();

//            //Console.WriteLine(typeof(company));
//            //int? i = null;

//            //genric g=new genric();
//            //g.values(1,2);

//            //bool con = genric.add(1, 2);
//            //Console.WriteLine(con);

//            //bool con1 = genric.add("hii", "venky");
//            //Console.WriteLine(con1);

//            //int i, j;
//            //for (i = 1; i <= 5; i++)
//            //{
//            //    for (j = 1; j <= 5; j++)
//            //    {
//            //        Console.WriteLine("* ");
//            //    }
//            //    Console.WriteLine();

//            //}

//            //int i, j;
//            //for (i=1;i<=5;i++)
//            //{
//            //    for (j=1;j<=i;j++)
//            //    {
//            //        Console.Write("*");

//            //    }
//            //    Console.WriteLine();
//            //}

//            //decrement operators

//            //int x, y;
//            //for(x=5;x>=1;x--)
//            //{
//            //    for (y=5;y<=x;y++)
//            //    {   
//            //        Console.Write("*");
//            //    }
//            //    Console.WriteLine();
//            //}

//            //int i, j,k,l;

//            //for ( i = 1; i <= 5; i++)
//            //{
//            //    //for (j = i; j <= 5; j++)
//            //    //{
//            //    //    Console.Write("  ");
//            //    //}

//            //    for (k = 1; k <= i; k++)
//            //    {
//            //        Console.Write(" ");
//            //    }
//            //    for (j = i; j <= 5; j++)
//            //    {
//            //        Console.Write(" + ");
//            //    }
//            //    for (l=1;l<=i;l++)
//            //    {
//            //        Console.Write(" ");
//            //    }
//            //    Console.WriteLine();
//            //}


//            //int i,j;
//            //for(i=1;i<=5;i++)
//            //{
//            //    for(j=1;j<=i;j++)
//            //    {
//            //        Console.Write("*");
//            //    }
//            //    Console.WriteLine();
//            //}

//            //int i, j;
//            //int n = 4;
//            //for(i=0;i<=4;i++)
//            //{
//            //    for(j=i;j<=n;j++)
//            //    {
//            //        Console.Write("*");
//            //    }
//            //    Console.WriteLine();
//            //}

//            //int i, j, n = 5;
//            //for (i = 0; i <= n; i++)
//            //{
//            //    for (j = i; j <= n; j++)
//            //    {
//            //        Console.Write(" ");
//            //    }
//            //    for (j = 0; j <= i; j++)
//            //    {
//            //        Console.Write("*");
//            //    }
//            //    for (j = 0; j < i; j++)
//            //    {
//            //        Console.Write("*");
//            //    }
//            //    Console.WriteLine();
//            //}
//            //    for (i = 0; i <= n; i++)
//            //    {
//            //        for (j = 0; j <= i; j++)
//            //        {
//            //            Console.Write(' ');
//            //        }
//            //        for (j = i; j <= n; j++)
//            //        {
//            //            Console.Write("*");
//            //        }
//            //        for (j = i; j < n; j++)
//            //        {
//            //            Console.Write("*");
//            //        }
//            //        Console.WriteLine();
//            //    }


//            //int n = 123;
//            //int rev = 0;
//            //while(n>0)
//            //{
//            //    int rem = n % 10;
//            //    rev = rev * 10 + rem;
//            //    n = n / 10;

//            //}
//            //Console.WriteLine(rev);

//            //string str = "venky";
//            //string temp = "";
//            //for(int i=str.Length-1;i>=0;i--)
//            //{
//            //    //Console.Write(str[i]);
//            //    temp += str[i];

//            //}




//            //if (str.Equals(temp))
//            //{
//            //    Console.WriteLine("is a palindrome");

//            //}
//            //else
//            //{
//            //    Console.WriteLine(temp+"its not a palindrome");
//            //}
//            //    Console.WriteLine(str.Length);

//            //string str = "venky";
//            ////string reverse = "";

//            //for (int i = str.Length - 1; i >= 0; i--)
//            //{
//            //    Console.Write(str[i]);
//            //}

//            //Console.WriteLine("Reversed: " + reverse);

//            //if (str.Equals(reverse))
//            //{
//            //    Console.WriteLine("is a palindrome");
//            //}
//            //else
//            //{
//            //    Console.WriteLine("its not a palindrome");
//            //}

//            //Console.WriteLine(str.Length);

//            //int i, j;
//            //for (i=0;i<=5;i++)
//            //{
//            //    for(j=0;j<=i;j++)
//            //    {
//            //        Console.Write(" ");
//            //    }
//            //    for(j=i;j<=5;j++)
//            //    {
//            //        Console.Write("+");
//            //    }
//            //    for (j = i; j < 5; j++)
//            //    {
//            //        Console.Write("+");
//            //    }
//            //    Console.WriteLine();
//            //}
//            //for (i = 0; i <= 5; i++)
//            //{
//            //    for (j = i; j <= 5; j++)
//            //    {
//            //        Console.Write(" ");
//            //    }
//            //    for (j = 0; j <= i; j++)
//            //    {
//            //        Console.Write("+");
//            //    }
//            //    for (j = 0; j < i; j++)
//            //    {
//            //        Console.Write("+");
//            //    }
//            //    Console.WriteLine();
//            //}

//            //    string stri = "tomato";
//            //    int i;
//            //    string temp="";
//            //    for( i=stri.Length-1;i>=0;i--)
//            //    {
//            //        //    Console.Write(stri[i]);
//            //        //    Console.WriteLine();
//            //        temp +=stri[i];
//            //    }
//            //    if (stri.Equals(temp))
//            //    {
//            //        Console.WriteLine(stri + "  it is a palindrome");
//            //    }
//            //    else
//            //    {
//            //        Console.WriteLine(stri + "  it's not  a palindrome");
//            //    }
//            //}

//            //int n = 123;
//            //int rev = 0;
//            //while (n > 0)
//            //{
//            //    int rem = n % 10;
//            //    rev = rev * 10 + rem;
//            //    n = n / 10;

//            //}
//            //Console.WriteLine(rev);







//            //int number = 1919;
//            //int temp = number;
//            //int reverse = 0;

//            //while(number>0)
//            //{
//            //    int reminder = number % 10;

//            //    reverse = reverse * 10 + reminder;
//            //    number = number / 10;

//            //}
//            //Console.WriteLine(reverse+ "    this is the reverse number of   "+ temp);


//            //int i, j;

//            //for(i=1;i<=5;i++)
//            //{
//            //    for(j=1;j<=5;j++)
//            //    {
//            //        if (i==1 ||  j==1 || i==4 || j==4)
//            //        {
//            //            Console.Write("*");
//            //        }
//            //        else
//            //        {
//            //            Console.Write(" ");
//            //        }
//            //    }
//            //    Console.WriteLine();
//            //}

//            //  for (int i = 1; i <= 5; i++)
//            //  {
//            //      for (int j = 1; j <= 5; j++)
//            //      {
//            //          if (i == 1 || i == 5 || j == 1 || j == 5)
//            //          {
//            //              Console.Write("*");
//            //          }
//            //          else
//            //          {
//            //              Console.Write(" ");
//            //          }
//            //      }
//            //      Console.WriteLine();
//            //  }

//            //Console.ReadLine();















































//        }
//    }
//}
   

    

