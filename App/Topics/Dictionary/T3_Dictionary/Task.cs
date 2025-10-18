using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace App.Topics.Dictionary.T3_Dictionary
{
    public static class DictionaryTasks
    {
        public static List<KeyValuePair<string, int>> TopNWords(string text, int n)
        {
            if (string.IsNullOrWhiteSpace(text) || n <= 0)
            {
                return new List<KeyValuePair<string, int>>();
            }

            var wordCounts = new Dictionary<string, int>();

            var matches = Regex.Matches(text, @"[\p{L}\p{N}]+");

            foreach (Match match in matches)
            {
                string word = match.Value.ToLower();

                if (wordCounts.ContainsKey(word))
                {
                    wordCounts[word]++;
                }
                else
                {
                    wordCounts[word] = 1;
                }
            }

            return wordCounts
                .OrderByDescending(pair => pair.Value)
                .ThenBy(pair => pair.Key)
                .Take(n)
                .ToList();
        }
    }
}
