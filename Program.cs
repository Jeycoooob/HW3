using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter string: ");
            string input = Console.ReadLine();

            string[] phrases = input.Split(',');

            foreach (string phrase in phrases)
            {
                string trimmedPhrase = phrase.Trim();
                Dictionary<char, int> charFrequency = CountCharacterFrequency(trimmedPhrase);

                List<string> outputParts = new List<string>();
                foreach (var pair in charFrequency)
                {
                    outputParts.Add($"{pair.Key}={pair.Value}");
                }

                Console.WriteLine(string.Join(", ", outputParts));
            }

            Console.ReadKey();
        }

        static Dictionary<char, int> CountCharacterFrequency(string text)
        {
            Dictionary<char, int> frequencyMap = new Dictionary<char, int>();

            foreach (char letter in text)
            {
                if (letter == ' ' || letter == ',')
                    continue;

                if (frequencyMap.ContainsKey(letter))
                    frequencyMap[letter]++;
                else
                    frequencyMap[letter] = 1;
            }

            return frequencyMap;
        }
    }
}

