public class Variable : Term{
    VarInfo? info;

    public Variable(Token tok) : base(tok)
    {
        
    }

    void figureOutVarInfo()
    {
        if(this.info == null)
        {
            string varname = this.token.lexeme;
            this.info = SymbolTable.lookup(varname,-1); //fixme: use correct line number
        }
    }

}
