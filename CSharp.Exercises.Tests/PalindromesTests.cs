using NUnit.Framework;

namespace CSharp.Exercises.Tests;

[TestFixture]
public class PalindromesTests
{
    [Test]
    public void ShouldReturnWhetherOrNotAStringIsAPalindrome()
    {
        Assert.That(Palindromes.IsPalindromic("a"), Is.True);
        Assert.That(Palindromes.IsPalindromic("abba"), Is.True);
        Assert.That(Palindromes.IsPalindromic("ab"), Is.False);
        Assert.That(Palindromes.IsPalindromic("aaabbaa"), Is.False);
        Assert.That(Palindromes.IsPalindromic("aba"), Is.True);
        Assert.That(Palindromes.IsPalindromic(""), Is.True);
    }
    [Test]
	public void ShouldReturnWhetherOrNotAStringIsAPalindromeusingLinq()
	{
		Assert.That(Palindromes.IsPalindromicusinglinq("a"), Is.True);
		Assert.That(Palindromes.IsPalindromicusinglinq("abba"), Is.True);
		Assert.That(Palindromes.IsPalindromicusinglinq("ab"), Is.False);
		Assert.That(Palindromes.IsPalindromicusinglinq("aaabbaa"), Is.False);
		Assert.That(Palindromes.IsPalindromicusinglinq("aba"), Is.True);
		Assert.That(Palindromes.IsPalindromicusinglinq(""), Is.True);
	}
}