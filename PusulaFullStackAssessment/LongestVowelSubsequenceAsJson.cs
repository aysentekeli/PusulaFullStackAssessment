using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Pusula.Assessment
{
    public static partial class Solutions
    {
        public static string LongestVowelSubsequenceAsJson(List<string> words)
        {
            if (words == null || words.Count == 0)
                return JsonSerializer.Serialize(new List<object>());

            bool IsVowel(char c)
            {
                return "aeiouAEIOU".IndexOf(c) >= 0;
            }

            var list = new List<object>();

            foreach (var word in words)
            {
                if (string.IsNullOrEmpty(word))
                {
                    list.Add(new { word = word ?? "", sequence = "", length = 0 });
                    continue;
                }

                int bestStart = -1, bestLen = 0;
                int currStart = -1, currLen = 0;

                for (int i = 0; i < word.Length; i++)
                {
                    if (IsVowel(word[i]))
                    {
                        if (currLen == 0) currStart = i;
                        currLen++;

                        if (currLen > bestLen)
                        {
                            bestLen = currLen;
                            bestStart = currStart;
                        }
                        // eşit uzunlukta daha erkeni korumak için ">= değil >" kullandık
                    }
                    else
                    {
                        currLen = 0;
                        currStart = -1;
                    }
                }

                string seq = (bestLen > 0 && bestStart >= 0) ? word.Substring(bestStart, bestLen) : "";
                list.Add(new { word, sequence = seq, length = bestLen });
            }

            return JsonSerializer.Serialize(list);
        }
    }
}
