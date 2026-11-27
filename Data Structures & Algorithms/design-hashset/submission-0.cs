public class MyHashSet {
    public List<int> MyList { get; set; }

    public MyHashSet() {
        MyList = new List<int>();
    }
    
    public void Add(int key) {
        if (!MyList.Contains(key))
            MyList.Add(key);
    }
    
    public void Remove(int key) {
        if (MyList.Contains(key)) 
            MyList.Remove(key);
    }
    
    public bool Contains(int key) {
        return MyList.Contains(key);
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */