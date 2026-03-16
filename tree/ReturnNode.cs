using ASM;

public abstract class ReturnNode : StmtNode
{
    public Token RETURN;    //for error reporting

    protected ReturnNode(Token t)
    {
        this.RETURN = t;
    }

    public new static ReturnNode parse(Tokenizer T)
    {
        var ret = T.expect("RETURN");
        if (T.peek() == "$$")
        {
            return new ReturnVoidNode(ret);
        }
        else
        {
            var expr = ExprNode.parse(T);
            return new ReturnExprNode(ret, expr);
        }
    }
    public static bool canParse(Tokenizer T)
    {
        return T.peek() == "RETURN";
    }
}

public class ReturnExprNode : ReturnNode
{
    public ExprNode expr;
    public ReturnExprNode(Token ret, ExprNode e) : base(ret)
    {
        this.expr = e;
    }

    public override List<TreeNode> getChildren()
    {
        return new() { expr };
    }
    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
    public override void genCode()
    {
        expr.genCode();
        expr.getResultLocation().moveToRegister(Register.rax);
        ASM.Asm.emit(
            new Comment($"return from {this.RETURN}"),
            new OpMovRegReg( src: Register.rbp, dst: Register.rsp),
            new OpPopReg(Register.rbp),
            new OpRet()
        );
    }

}
public class ReturnVoidNode : ReturnNode
{
    public ReturnVoidNode(Token ret) : base(ret) { }

    public override List<TreeNode> getChildren()
    {
        return new();
    }

    public override void typeCheck()
    {
        throw new NotImplementedException();
    }
    public override void genCode()
    {
        ASM.Asm.emit(
            new Comment($"return from {this.RETURN}"),
            new OpMovRegReg( src: Register.rbp, dst: Register.rsp),
            new OpPopReg(Register.rbp),
            new OpRet()
        );
    }
}
