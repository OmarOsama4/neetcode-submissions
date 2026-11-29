public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> frequency = new Dictionary<int, int>();
        int[] res = new int[k];

        foreach (var num in nums)
        {
            if (!frequency.ContainsKey(num))
                frequency[num] = 1; 
            frequency[num] ++;
        }
        var sorted = frequency.OrderByDescending(dic => dic.Value).Take(k);

        for (int i = 0; i < k; i++)
        {
            res[i] = sorted.ElementAt(i).Key;
        }

        return res;
    }
}
