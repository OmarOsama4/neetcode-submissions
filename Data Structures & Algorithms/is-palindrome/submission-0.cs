public class Solution {
    public bool IsPalindrome(string s) {
        s = s.ToLower();
        s = s.Replace(" ","");
        string filtered = new string (s.Where(c => char.IsLetterOrDigit(c)).ToArray());
        string reverse = new string(filtered.Reverse().ToArray());

        return reverse == filtered;
    }
}
