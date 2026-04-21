using System;
using System.Collections.Generic;


public class DataProcessor
{
    public dynamic func1(List<object> items)
    {
        string tempString;
        var output = new List<dynamic>();
        foreach (var item in items)
        {
            if (item.GetType() == typeof(string))
            {
                tempString = item.ToString();
                output.Add(
                    tempString.ToUpper());
            }
        }
        return output;
    }

}
// תיקנו את הקוד לבד אבל מה שיש פה למטה ביקשנו מג'מני כדי שזה ירוץ
class Program
{
    static void Main(string[] args)
    {
        var processor = new DataProcessor();
        var list = new List<object> { "hello", 5, "world" };

        var result = processor.func1(list);

        foreach (var item in result)
        {
            Console.WriteLine(item);
        }
    }
}