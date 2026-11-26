public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();

        foreach (var str in strs)
        {
            char[] temp = str.ToCharArray();
            Array.Sort(temp); 
            string key = new string(temp);

            if (!groups.ContainsKey(key))
                groups.Add(key, new List<string>());
            
            groups[key].Add(str);
        }
        
        return groups.Values.ToList();
    }
}
