using ASM;

public class CondNode : StmtNode
{
    //first thing: The condition (null= this is the else branch)
    //second thing: statements for that branch
    List<Tuple< ExprNode?, StmtsNode> > alternatives = new();

    public override List<TreeNode> getChildren()
    {
        throw new NotImplementedException();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
    public override void genCode()
    {
        Label nextAlternative = new Label();
        foreach(var choices in this.alternatives)
        {
            ExprNode? expr = choices.Item1;
            StmtsNode stmts = choices.Item2;
            if( expr != null)
            {
                expr.genCode();
                //no need to copy storage class here
                expr.getResultLocation()!.copyToRegister(Register.rax,null);
                Asm.emit( 
                    new OpTest(Register.rax, Register.rax),
                    new OpJcc( "z", nextAlternative)  
                );
            }
            stmts.genCode();
            Asm.emit( nextAlternative );
            nextAlternative = new Label();
        }

        //This code is not quite right, but I'll let you find the problem.
        //The exception is here so you won't miss this comment.
        throw new NotSupportedException();

    }

    public override void setupCFG()
    {
        throw new NotImplementedException();
    }
}