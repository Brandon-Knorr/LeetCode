namespace LeetCodeSolutions.Problems.Easy;

/*
 217. Contains Duplicate

 - Given an integer array nums, return true if any value appears at least twice in the array, and return false if every element is distinct.

 - Link: https://leetcode.com/problems/contains-duplicate/
 */
public class _0217_ContainsDuplicate
{
    /// <summary>
    /// Solves the Two Sum problem using a hashSet
    /// </summary>
    /// <param name="nums">The array of numbers.</param>
    /// <returns>A boolean value for if the array had any duplicate numbers.</returns>
    public bool ContainsDuplicate(int[] nums)
    {
        HashSet<int> seen = new HashSet<int>();

        foreach (int num in nums)
        {
            if (seen.Contains(num))
            {
                return true;
            }
            seen.Add(num);
        }
        return false;
    }

}