using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode
{
    public class No1768
    {
        public static string MergeAlternately(string word1, string word2)
        {
            string tempWord = string.Empty;
            int tempIndex = 0;
            if (word1.Length < word2.Length)
            {
                for (int i = 0; i < word1.Length; i++)
                {
                    tempWord += word1[i];
                    tempWord += word2[i];
                    tempIndex = i;
                }
                tempIndex++;
                for (int j = tempIndex; j < word2.Length; j++)
                {
                    tempWord += word2[j];
                }
                return tempWord;
            }
            else if (word1.Length == word2.Length)
            {
                for (int i = 0; i < word1.Length; i++)
                {
                    tempWord += word1[i];
                    tempWord += word2[i];
                }
                return tempWord;
            }
            else
            {
                for (int i = 0; i < word2.Length; i++)
                {
                    tempWord += word1[i];
                    tempWord += word2[i];
                    tempIndex = i;
                }
                tempIndex++;
                for (int j = tempIndex; j < word1.Length; j++)
                {
                    tempWord += word1[j];
                }
                return tempWord;
            }
        }
    }
}
