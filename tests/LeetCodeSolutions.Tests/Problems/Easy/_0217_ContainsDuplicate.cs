using LeetCodeSolutions.Problems.Easy;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LeetCodeSolutions.Tests.Problems.Easy;

[TestClass]
public class _0217_ContainsDuplicateTests
{
    [TestMethod]
    public void ContainsDuplicate_ShouldReturnCorrectBoolean()
    {
        var solver = new _0217_ContainsDuplicate();
        var nums = new int[] { 1, 3, 4, 4, 6, 7 };

        bool actualResult = solver.ContainsDuplicate(nums);

        Assert.IsTrue(actualResult, "The method should return a true value");


    }
}