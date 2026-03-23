public abstract class StmtNode : TreeNode
{
    public static StmtNode parse(Tokenizer T)
    {
        if( ReturnNode.canParse(T) ){
            return ReturnNode.parse(T);
        }
        // if( CondNode.canParse(T) ){
        //     return CondNode.parse(T);
        // }
        
        if( ExprNode.canParse(T) ){
            return ExprNode.parse(T);
        }
        
        if( BreakNode.canParse(T))
        {
            return BreakNode.parse(T);
        }

        Utils.error($"Expecting statement but did not get one at line"); //{T.getCurrentLine()}");
        throw new Exception(); //bogus
    }
}