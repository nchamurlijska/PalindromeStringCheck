using System.Runtime.InteropServices;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using System.Linq;

namespace PalindromeStringCheck
{
    internal class PalindromeWordCheck
    {
        //8.Create a method that checks if a provided string is palindrome or not.
        //Example:
        //string a = "abba";
        //string b = "abva";
        //IsStringPalindrome(a);
        //IsStringPalindrome(b);
        // Console output: 
        //'abba' is palindrome
        //' abva’ is not a palindrome5

        static void Main(string[] args)
        {
            Console.WriteLine("Enter a word: ");
            WordPalindromeCheck();
        }
        static void WordPalindromeCheck()
        {
            string word1 = Console.ReadLine();

            string word2 = "";

            for (int i = word1.Length - 1; i >= 0; i--)
            {
                word2 += (word1[i]);
            }
            if (word1 == word2)
            {
                Console.WriteLine(word1 + " is palindrome");
            }
            else
            {
                Console.WriteLine(word1 + " is not a palindrome");
            }
        }
    }
}
