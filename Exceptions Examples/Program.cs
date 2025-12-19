/*using System;
class Program
{
    static void Main()
    {
        try
        {
            int result = 10 / 0; // Risky operation
            Console.WriteLine(result);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Division by zero detected.");
        }
    }
}
        try
        {
            int[] arr = { 1, 2, 3 };
            Console.WriteLine(arr[5]); // IndexOutOfRangeException
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("Array index is out of range.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Some other exception occurred.");
        }

        try
        {
            int result = 10 / 2;
            Console.WriteLine(result);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Division by zero.");
        }
        finally
        {
            Console.WriteLine("This always executes.");
        }

        int age = 15;

        if (age < 18)
        {
            throw new ArgumentException("Age must be 18 or older.");
        }
    }
}*/
 using System;

class Program
    {
        static void Main()
        {
        /*int a = 10, b = 0;
        try
        {
            int result = a / b; // May throw DivideByZeroException
            Console.WriteLine(result);
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
        }
        finally
        {
            Console.WriteLine("Execution of try-catch block finished.");
        }*/

        try
        {
            int[] arr = { 1, 2, 3 };
            Console.WriteLine(arr[5]); // Throws IndexOutOfRangeException
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Division by zero error.");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("Array index is out of range.");
        }
        catch (Exception)
        {
            Console.WriteLine("Some other exception occurred.");
        }
    }
    }
