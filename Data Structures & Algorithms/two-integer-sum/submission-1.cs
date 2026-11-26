public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int sum = 0; 
        int num;
        for (int i = 0; i < nums.Length; i++)
        {
            num = nums[i];
            for (int j = 0; j < nums.Length; j++)
            {
                if (i == j)
                    continue;
                sum = num + nums[j]; 
                if (sum == target)
                    return new int[] { i, j };
                sum = 0;
            }  
        }
        return null;
    }
}
