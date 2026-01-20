using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharp.Exercises;

public static class BracketExpression
{
    /**
     * Should return true when the bracket expression passed as a string is balanced.
     * Valid bracket pairs are (), {}, and [].
     *
     * For example:
     *   "()" should return true
     *   "(" should return false
     *   "({})" should return true
     *   "({}[])" should return true
     *   "(}" should return false
     *   "([)]" should return false
     */

     /**- A stack is a Last‑In‑First‑Out (LIFO) data structure.
- We use it to keep track of opening brackets (, {, [.
- Each time we see an opening bracket, we push it onto the stack.
- Each time we see a closing bracket, we pop from the stack and check if it matches.
*/
    public static bool IsBalanced(string expression)
    {

		Stack<char> stackElement = new Stack<char>();

        foreach (char ch in expression)
        {
            // Push opening brackets
            if (ch == '(' || ch == '{' || ch == '[')
            {
                stackElement.Push(ch);
            }
            else if (ch == ')' || ch == '}' || ch == ']')
            {
                // If stack is empty, no matching opening bracket
                if (stackElement.Count == 0)
                    return false;

                char top = stackElement.Pop();

                // Check matching pairs
                if ((ch == ')' && top != '(') ||
                    (ch == '}' && top != '{') ||
                    (ch == ']' && top != '['))
                {
                    return false;
                }
            }
        }

        // If stack is empty, all brackets matched
        return stackElement.Count == 0;
    }
    /// <summary>
    /// Alernative approaches using Dictionary
    /// </summary>
    /// <param name="expression"></param>
    /// <returns></returns>
	public static bool IsBalancedUsingDictionary(string expression)
	{
		var pairs = new Dictionary<char, char>
	{
		{ ')', '(' },
		{ '}', '{' },
		{ ']', '[' }
	};

		var stack = new Stack<char>();

		foreach (var ch in expression)
		{
			if (pairs.Values.Contains(ch)) // opening
			{
				stack.Push(ch);
			}
			else if (pairs.ContainsKey(ch)) // closing
			{
				if (stack.Count == 0 || stack.Pop() != pairs[ch])
					return false;
			}
		}

		return stack.Count == 0;
	}


}