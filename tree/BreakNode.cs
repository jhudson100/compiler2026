

using System.Formats.Asn1;
using ASM;

public class BreakNode : StmtNode
{
    Token token;
    private BreakNode(Token token){
        this.token=token;
    }
    public static new BreakNode parse(Tokenizer T)
    {
        var token = T.expect("BREAK");
        return new BreakNode(token);
    }
    public override List<TreeNode> getChildren()
    {
        return new();
    }
    public override void typeCheck()
    {
        //nothing to do
    }
    public static bool canParse(Tokenizer T)
    {
        return T.peek() == "BREAK";
    }
    public override void genCode()
    {
        var p = this.parent;
        while (p != null)
        {
            var L = p as WhileNode ;
            if( L != null)
            {
                Asm.emit(new Comment($"Break at {this.token}"));
                Asm.emit( new OpJmp(L.endLoop) );
            } else
            {
                p = p.parent;
            }
        }
        if( p == null)
        {
            Utils.error($"Break outside of loop: {this.token}");
        }
    }

    public override void setupCFG()
    {
        WhileNode L; //set it equal to nearest LoopNode parent (either while or repeat loop) 
        throw new NotImplementedException("this.entry to L.exit");
    }
    
}