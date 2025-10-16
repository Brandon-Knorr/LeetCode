namespace LeetCodeSolutions.Problems.Easy;

/*
 1. Two Sum
 - Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.
 - You may assume that each input would have exactly one solution, and you may not use the same element twice.
 - You can return the answer in any order.
 - Link: https://leetcode.com/problems/two-sum/
 */
public class _0001_TwoSum
{

    /// <summary>
    /// Solves the Two Sum problem using a hashSet
    /// </summary>
    /// <param name="nums">The array of numbers.</param>
    /// <param name="target">The target sum.</param>
    /// <returns>An array containing the indices of the two numbers.</returns>
    public int[] TwoSum(int[] nums, int target)
    {
        // Dictionary to store the number and its index.
        var numMap = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];

            // If the complement exists in our map, we have found our solution.
            if (numMap.ContainsKey(complement))
            {
                return new int[] { numMap[complement], i };
            }

            // Otherwise, add the current number and its index to the map.
            // We use TryAdd to handle cases where numbers are not unique,
            // though the problem statement implies this isn't strictly necessary.
            numMap.TryAdd(nums[i], i);
        }

        // According to the problem, a solution always exists,
        // but the compiler requires a return path.
        throw new ArgumentException("No two sum solution found");
    }
}