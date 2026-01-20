using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharp.Exercises;

public static class Sequences
{
    /**
     * Generate the sequence 0 to 9.
     */
    public static IEnumerable<int> GetNumberSequence()
{
    for (int count = 0; count < 10; count++)
    {
        yield return count; /** In a sequence allows to produce values 
        one at a time, without building the entire collection */
    }
}
	///Other way through linq
	//public static IEnumerable<int> GetNumberSequence()
	//{
	//	return Enumerable.Range(0, 10);
	//}


	/**
     * Generate the sequence A to F.
     */
	public static IEnumerable<char> GetCharSequence()
    {
        for (char c = 'A'; c <= 'F'; c++)
        {
        yield return c;
         }

    }

    /**
     * Create a sequence of all combinations of the above two sequences,
     * i.e. A0, A1, A2, ..., A9, B0, B1, ..., F8, F9'.
     */
    public static IEnumerable<string> GetCombinedSequence1()
    {
        var numberSequence = GetNumberSequence();
        var charSequence = GetCharSequence();

        foreach (var ch in charSequence)
       {
        foreach (var num in numberSequence)
        {
            yield return $"{ch}{num}"; /** - concatenates them 
            into strings like "A0", "A1", etc. by using outer and inner loop*/

        }
        }

       /** through linq also we can do this 
return charSequence
        .SelectMany(ch => numberSequence, (ch, num) => $"{ch}{num}");

       */
    }

    /**
     * Combine the first two sequences to produce the new sequence A0, B1, C2, D3, E4, F5
     */
    public static IEnumerable<string> GetCombinedSequence2()
    {
        var numberSequence = GetNumberSequence();
        var charSequence = GetCharSequence();

        // Pair each character with the number at the same index as 
        // Zip takes two sequences and pair them element by element.
        return charSequence.Zip(numberSequence, (ch, num) => $"{ch}{num}");
    }

	public static IEnumerable<string> GetCombinedSequence2usingLinq()
	{
		var numberSequence = GetNumberSequence().ToList();
		var charSequence = GetCharSequence().ToList();

		return charSequence.Select((ch, i) => $"{ch}{numberSequence[i]}");
	}

}