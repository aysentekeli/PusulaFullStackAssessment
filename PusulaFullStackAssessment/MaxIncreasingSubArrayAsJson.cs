using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Pusula.Assessment
{
    public static partial class Solutions
    {
        // PDF'in "Çözüm Tasarımı" bölümündeki imzayı kullanıyorum.
        // Not: Dokümanda bir yerde "Subarray", bir yerde "SubArray" yazımı var.
        // Bu dosya adını PDF'e birebir uydurduk, metot imzası da tam bu şekilde.
        public static string MaxIncreasingSubArrayAsJson(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return JsonSerializer.Serialize(Array.Empty<int>());

            int bestSum = int.MinValue;
            int currSum = numbers[0];
            int start = 0, end = 0;
            int bestStart = 0, bestEnd = 0;

            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > numbers[i - 1])
                {
                    // diziyi büyüt
                    currSum += numbers[i];
                    end = i;
                }
                else
                {
                    // sekans bitti, en iyiyi güncelle
                    if (currSum > bestSum)
                    {
                        bestSum = currSum;
                        bestStart = start;
                        bestEnd = end;
                    }
                    // yeni sekans başlat
                    start = end = i;
                    currSum = numbers[i];
                }
            }

            // son sekansı da kontrol et
            if (currSum > bestSum)
            {
                bestSum = currSum;
                bestStart = start;
                bestEnd = end;
            }

            // "artan" olma şartı sağlanmadıysa (hep tekli), en büyük tek elemanı dönebiliriz.
            // Ancak örneklerde [ ] için [] dönüyor; burada zaten en iyi tek eleman da "artan alt dizi" kabul.
            var result = numbers.GetRange(bestStart, bestEnd - bestStart + 1);
            return JsonSerializer.Serialize(result);
        }
    }
}

