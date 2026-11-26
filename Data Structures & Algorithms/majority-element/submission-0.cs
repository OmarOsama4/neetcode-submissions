public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int, int> majority = new Dictionary<int, int>();
        int m = nums.Length / 2; 
        foreach (var i in nums)
        {
            if (!majority.ContainsKey(i))
                majority[i] = 1;
            else 
                majority[i] ++;
        }

        foreach (var item in majority)
        {
            if (item.Value >= m)
                return item.Key;
        }
        return 0;
    }
}