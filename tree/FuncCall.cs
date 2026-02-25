public class FuncCall : BinaryOperator
{
    public FuncCall(Token tok, ExprNode left, ExprNode right): 
        base(tok,left,right,
        []
        ){}

    public override void setType()
    {
        var ftype =left.type as FuncType;
        if( ftype == null ){
            Utils.error("Trying to call non-function");
            // throw new Exception();//bogus
        }
        this.type = ftype.returnType ;
    }

    public override void typeCheck()
    {
        //gather up parameters (just their types)
        List<VarType> ptypes = new();

        if( this.right as NoArgs != null ){
            //this function call has no arguments
        } else if( this.right.token.sym != "COMMA" ){
            //one argument
            if( this.right.type == null ){
                //compiler logic error
                //internal compiler errors
                //ICE
                throw new Exception();
            }
            ptypes.Add(this.right.type);
        } else
        {
           gatherParameters(ptypes, this.right);
        }
        var ftype = left.type as FuncType;
        //use ftype.parameters and verify count matches
        //ptypes count and each thing matches
        //the thing in ptypes
    }
    private void gatherParameters(List<VarType> ptypes, ExprNode e)
    {
        var c = e as CommaNode ;
        if( c == null )
            throw new Exception();  //ICE

        
        var cl = c.left as CommaNode;
        if( cl == null )
            gatherParameters( ptypes, c.left);
        else{
            if( c.left.type == null )
                throw new Exception();  //ICE
            ptypes.Add(c.left.type);
        }

        if( c.right.type == null )
            throw new Exception();  //ICE

        ptypes.Add(c.right.type);

    }

}