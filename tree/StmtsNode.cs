public class StmtsNode : TreeNode
{
    public List<StmtNode> stmts = new();
    public static StmtsNode parse(Tokenizer T)
    {
        T.expect("LBRACE");

        var s = new StmtsNode();

        while(true){
            if( T.peek() == "RBRACE" )
                break;
            s.stmts.Add(StmtNode.parse(T));
        }

        T.expect("RBRACE");

        return s;
    }

    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }

    public override void setupCFG()
    {
        if( stmts.Count == 0)
        {
            this.entry.addNext(this.exit);
        } else
        {
            this.entry.addNext( this.stmts[0].entry);
            for(int i = 1; i < this.stmts.Count; i++)
            {
                this.stmts[i-1].exit.addNext(this.stmts[i].entry);
            }
            this.stmts[^1].exit.addNext(this.exit);
        }
    }
}