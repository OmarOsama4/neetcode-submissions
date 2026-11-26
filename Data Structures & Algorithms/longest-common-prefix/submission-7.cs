public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string res = "";

        for (int i = 0; i < strs[0].Length; i++)
        {
            char c = strs[0][i];

            foreach (string str in strs)
            {
                if (str.Length <= i || str[i] != c)
                    return res;
            }
            res += c;
        }
        return res;
    }
}