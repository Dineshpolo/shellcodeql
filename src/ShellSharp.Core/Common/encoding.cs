using System;
using System.Web;

class Program
{
    static void Main()
    {
        string userInput = "<script>alert('XSS')</script>";
        string sanitizedInput = HttpUtility.HtmlEncode(userInput);
        Console.WriteLine(sanitizedInput); // Outputs &lt;script&gt;alert('XSS')&lt;/script&gt;
    }
}
