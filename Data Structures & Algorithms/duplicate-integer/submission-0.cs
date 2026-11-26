public class Solution {
    public bool hasDuplicate(int[] nums) {
        int temp; 
        for (int i = 0; i< nums.Length; i++)
        {
            temp = nums[i];
            for (int j = 0; j< nums.Length; j++)
            {
                if (i == j)
                    continue;
                if (temp == nums[j])
                    return true;
            }
        }
        return false;
    }
}