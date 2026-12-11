public class Solution
{
    List<List<int>> result = new();

    public List<List<int>> CombinationSum(int[] nums, int target)
    {
        Combine(nums, target, 0, new List<int>());

        return result;
    }

    private void Combine(int[] nums, int target, int i, List<int> list)
    {
        if (i == nums.Length || target < 0) return;
        
        if (target == 0) 
        {
            result.Add(list);
            return;
        }
        
        Combine(nums, target, i + 1, new List<int>(list));

        list.Add(nums[i]);
        Combine(nums, target - nums[i], i, new List<int>(list));
    }
}
