using NUnit.Framework;

namespace CSharp.Exercises.Tests;

[TestFixture]
public class NextBiggestNumberWithSameDigitsTests
{
    [Test]
    public void ShouldReturnNextBiggestNumber()
    {
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(12), Is.EqualTo(21));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(513), Is.EqualTo(531));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(2017), Is.EqualTo(2071));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(414), Is.EqualTo(441));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(144), Is.EqualTo(414));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(441), Is.EqualTo(-1));
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(0), Is.EqualTo(-1));
    }
	//[Test]
	//public void ShouldReturnNextBiggestNumberUsingLinq()
	//{
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(12), Is.EqualTo(21));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(513), Is.EqualTo(531));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(2017), Is.EqualTo(2071));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(414), Is.EqualTo(441));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(144), Is.EqualTo(414));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(441), Is.EqualTo(-1));
	//	Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumberWithLinq(0), Is.EqualTo(-1));
	//}

	[Test]
    public void ShouldHandleAdditionalCases()
    {
        // Example from the exercise description
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(315), Is.EqualTo(351));

        // Single digit and zero should return -1 (no bigger permutation)
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(7), Is.EqualTo(-1));

        // Repeated digits
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(115), Is.EqualTo(151));

        // Increasing sequence
        Assert.That(NextBiggestNumberWithSameDigits.NextBiggestNumber(12345), Is.EqualTo(12354));
    }
}