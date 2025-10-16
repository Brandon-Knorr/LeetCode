using LeetCodeSolutions.Problems.Easy; // Import your solution's namespace
using Microsoft.VisualStudio.TestTools.UnitTesting; // The testing framework

namespace LeetCodeSolutions.Tests.Problems.Easy;

[TestClass] // This attribute marks it as a test class
public class _0001_TwoSumTests
{
    [TestMethod] // This attribute marks it as a single test case
    public void TwoSum_ShouldReturnCorrectIndices()
    {
        // Arrange: Set up your test data
        var solver = new _0001_TwoSum();
        var nums = new int[] { 2, 7, 11, 15 };
        var target = 9;
        var expected = new int[] { 0, 1 };

        // Act: Call the method you want to test
        var result = solver.TwoSum(nums, target);

        // Assert: Verify that the result is what you expected
        CollectionAssert.AreEqual(expected, result);
    }
}