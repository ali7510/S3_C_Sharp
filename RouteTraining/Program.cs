using Microsoft.VisualBasic;

namespace RouteTraining
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem1
            //int num = 0;
            //int.TryParse(Console.ReadLine(), out num);
            //Console.WriteLine(num);
            #endregion

            #region Problem2
            //string? s = Console.ReadLine();
            // this is the first way to convert the string to int, convert method handles null value very well
            // by returning the default value (0), but if we pass incompatible types it will throw a runtime exception
            //int? x = Convert.ToInt32(s);
            //Console.WriteLine(x);

            // the second way is parse function, it mainly convert string to numeric types but it doesn't handle null
            // values nor the incompatible types. so it will throw an exception in both cases
            //int? y = int.Parse(s);
            //Console.WriteLine(y);

            // the third way is TryParse function that convert string types to non string types. it takes two
            // parameters, the first one is the string we wanna convert and the second is the output value of converting
            // it returns a boolean value indicating the validation of conversion process 0 for failure, 1 for success
            // it handles null values very well and doesn't throw any exceptions in case of incompatible types it just returns
            // the default value
            //int.TryParse(s, out int z);
            //Console.WriteLine(z);
            #endregion

            #region Problem3
            //float num1 = 1.43f;
            //float num2 = 12.90f;
            //double result = num1 + num2;
            //Console.WriteLine(result);
            // two float numbers were added and the result is stored in double.
            // the result is in precision of 15 - 16 due to double data type
            #endregion

            #region Problem4
            //string? s = Console.ReadLine();
            //string? sub = s.Substring(0, s.Length-1);
            //Console.WriteLine(sub);
            #endregion

            #region Problem5
            //int x = 5;
            //int y = x;
            //Console.WriteLine(y);
            //x++;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            // the other variable will not be affected as they are value types 
            // so when assigning it takes a copy but still two separate variables
            #endregion

            #region Problem6
            //Employee e1 = new Employee();
            //e1.Id = 1;
            //e1.Name = "Ali";
            //Employee e2 = e1;
            //Console.WriteLine("before changing one's data");
            //Console.WriteLine($"e1 id is {e1.Id}, e1 name is {e1.Name}");
            //Console.WriteLine($"e2 id is {e2.Id}, e2 name is {e2.Name}");

            //e2.Id = 2;
            //e2.Name = "Mazen";
            //Console.WriteLine("after changing e2's data");
            //Console.WriteLine($"e1 id is {e1.Id}, e1 name is {e1.Name}");
            //Console.WriteLine($"e2 id is {e2.Id}, e2 name is {e2.Name}");
            // as these are reference types so when assigning two references (e1, e2) to each other
            // they will point to the same object in heap that holds the actual data
            // so when changing in anyone's data, the other will be affected by this change

            #endregion

            #region Problem7
            //string? s1 = Console.ReadLine();
            //string? s2 = Console.ReadLine();
            //// all possible concatination methods
            //Console.WriteLine($"{s1} {s2}");
            //Console.WriteLine(string.Format("{0} {1}", s1, s2));
            //Console.WriteLine("{0} {1}", s1, s2);
            //Console.WriteLine(s1+" "+s2);
            //Console.WriteLine(string.Concat(s1," ",s2));
            #endregion

            #region Problem8
            //int.TryParse(Console.ReadLine(), out int principal);
            //float.TryParse(Console.ReadLine(), out float rate);
            //int.TryParse(Console.ReadLine(), out int times);
            //float result = (principal * rate * times) / 100;
            //Console.WriteLine($"result = {result}");
            #endregion

            #region Problem9
            //double.TryParse(Console.ReadLine(), out double weight);
            //double.TryParse(Console.ReadLine(), out double height);
            //double BMI = weight / (height * height);
            //Console.WriteLine(BMI);
            #endregion

            #region Problem10
            //string? result;
            //float.TryParse(Console.ReadLine(), out float temp);
            //result = temp < 10 ? "just cold" : temp > 30 ? "just hot" : "just good";
            //Console.WriteLine(result);
            #endregion

            #region Problem11
            //Console.Write("write the date in this format dd/MM/yyyy: ");
            //string? date = Console.ReadLine();
            //string day = date.Substring(0, 2);
            //string month = date.Substring(3, 5);
            //string year = date.Substring(6);
            //Console.WriteLine($"today's date : {day} , {month} , {year}");
            //Console.WriteLine($"today's date : {day} / {month} / {year}");
            //Console.WriteLine($"today's date : {day} - {month} - {year}");
            #endregion

            #region Problem12
            // 12) C
            #endregion

            #region Problem13
            // 13) F
            #endregion

            #region Problem14
            // 14) A
            #endregion

            #region Problem15
            // 15) D
            #endregion
        }
    }
}
