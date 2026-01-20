using System;
using System.Linq;

namespace CSharp.Exercises;

public static class Palindromes
{
    /**
     * Should return true if a given string is a palindrome, and false otherwise. A string is a palindrome if it reads
     * the same forwards as it does backwards.
     *
     * For example:
     *   "a" should return true
     *   "abba" should return true
     *   "ab" should return false
     */
    public static bool IsPalindromic(string word)
    {
        if (string.IsNullOrEmpty(word))
        return true; // treat empty as not palindromic, adjust if needed,Right now returning true
					 // as per test case Assert.That(Palindromes.IsPalindromic(""), Is.True) else it should be false

		int left = 0;
    int right = word.Length - 1;

    while (left < right)
    {
        if (word[left] != word[right])
            return false;

        left++;
        right--;
    }

    return true;
    }

	public static bool IsPalindromicusinglinq(string word)
	{
		if (word == null)
			return true; // null is not palindromic

		// Empty string considered palindromic as per your test case
		if (word.Length == 0)
			return true;

		// Compare each character with its mirror using LINQ
		return word
			.Select((ch, i) => new { ch, i })
			.All(x => word[x.i] == word[word.Length - 1 - x.i]);
	}

}