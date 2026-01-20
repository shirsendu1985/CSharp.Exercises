using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharp.Exercises;

public static class NextBiggestNumberWithSameDigits
{
	/**
     * Should return the next biggest number with the same digits if there is such a number.
     * Otherwise, it should return -1.
     * Note that the input can be considered to be a positive integer
     *
     * For example:
     *   12 should return 21
     *   21 should return -1
     *   315 should return 351
     */
	public static int NextBiggestNumber(int number)
	{
		// Convert number to array of digits
		var digits = number.ToString().ToCharArray();

		// Step 1: Find the pivot (first digit from right that is smaller than the next one)
		int count = digits.Length - 2;
		while (count >= 0 && digits[count] >= digits[count + 1])
		{
			count--;
		}

		// If no pivot found, digits are in descending order → no bigger number
		if (count < 0)
			return -1;

		// Step 2: Find the smallest digit on the right side of pivot that is bigger than digits[i]
		int j = digits.Length - 1;
		while (digits[j] <= digits[count])
		{
			j--;
		}

		// Step 3: Swap pivot with that digit
		char temp = digits[count];
		digits[count] = digits[j];
		digits[j] = temp;

		// Step 4: Reverse the digits after position i
		Array.Reverse(digits, count + 1, digits.Length - (count + 1));

		// Convert back to integer
		return int.Parse(new string(digits));
	}

	public static int NextBiggestNumberWithLinq(int n)
	{
		var digits = n.ToString().ToCharArray();

		// Generate all permutations of the digits
		var permutations = GetPermutations(digits, digits.Length)
			.Select(p => int.Parse(new string(p.ToArray())));

		// Find the smallest permutation greater than n
		var next = permutations
			.Where(x => x > n)
			.DefaultIfEmpty(-1)
			.Min();

		return next;
	}

	// Helper: generate permutations using LINQ
	private static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list, int length)
	{
		if (length == 1)
			return list.Select(t => new T[] { t });

		return GetPermutations(list, length - 1)
			.SelectMany(t => list.Where(e => !t.Contains(e)),
						(t1, t2) => t1.Concat(new T[] { t2 }));
	}
}