public class CFGNode{
    //nodes which have edges leading into this one
    public List<CFGNode> prev = new();
    //outgoing edges to other nodes
    public List<CFGNode> next = new();
    //TreeNode that is associated with this graph node
    public TreeNode owner;
    //for debugging
    public string name;
    //make CFG node with outgoing edges to each thing in next_
    public CFGNode(string name, TreeNode owner, params CFGNode[] next_){
        this.name=name;
        this.owner=owner;
        foreach(var n in next_){
            addNext(n);
        }
    }
    //add outgoing edge
    public void addNext(CFGNode n){
        this.next.Add(n);
        n.prev.Add(this);
    }
    //convenience function
    public void addNext(TreeNode n){
        this.next.Add(n.entry);
        n.entry.prev.Add(this);
    }
}