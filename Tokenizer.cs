public class Tokenizer{
    private string input;
    private int index;

    public Tokenizer()
    {
    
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
}