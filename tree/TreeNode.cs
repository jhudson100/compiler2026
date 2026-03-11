public abstract class TreeNode
{
    public TreeNode? parent = null;

    public abstract List<TreeNode> getChildren();
    public abstract void typeCheck();
    public virtual void genCode()
    {
        foreach (var n in this.getChildren())
        {
            n.genCode();
        }
    }
}