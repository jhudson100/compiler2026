public class Tokenizer{
    private string input;
    private int index;
    private int line;

    public Tokenizer()
    {
        throw new NotImplementedException();
    }

    public int getCurrentLine(){
        return line;
    }

    public void setInput(string input)
    {
        this.input = input;
        this.index = 0;
    }

    public Token next()
    {
        throw new NotImplementedException();
        // foreach( var t in Terminals.terminals){
        //     var M = t.rex.Match( input , index );
        //     if M is the best match we've had so far:
        //         remember that
        // } 

        // if we did not get any match:
        //     error
        // else{
        //     advance index
        //     if( token.sym == "WHITESPACE" )
        //         return this.next();
        //     return token
        // }

    }

    public Token expect(string sym)
    {
        throw new NotImplementedException();
    }

    public string peek(){
        throw new NotImplementedException();
    }

    public void rewind(){
        throw new NotImplementedException();
    }

    public List<Token> readUntil( params string[] terminatingSymbol){
        List<Token> L = new();
        while (true)
        {
            var t = this.next();
            foreach( var sym in terminatingSymbol)
            {
                if( sym == t.sym)
                {
                    this.rewind();
                    return L;
                }
            }
            L.Add(t);
        }
    }
}