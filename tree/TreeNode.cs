public abstract class TreeNode
{
    public TreeNode? parent=null;
    
    public abstract List<TreeNode> getChildren();
    public abstract void typeCheck();
}