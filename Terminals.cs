using System.Text.RegularExpressions;

public static class Terminals{

    public static string terminalspec = @"

        NUM :: 1|2|3    
        IF :: if
        ID :: a|b|c
        STRINGCONSTANT :: ""(\\""|[^""])*""
        EQNEQOP :: ==|!=
        GLOP :: >=|>|<=|<
        BREAK :: break 
        CONTINUE :: continue
    ";

    public class Terminal{
        public string sym;
        public Regex rex;
        public Terminal(string sym, Regex rex)
        {
            this.sym=sym;
            this.rex=rex;
        }
    }

    public static List<Terminal> terminals = new();

    public static void init()
    {
        foreach( var line_ in terminalspec.Split('\n'))
        {
            var line = line_.Trim();
            if( line.Length == 0 )
                continue;
            var tmp = line.Split("::");
            string sym = tmp[0].Trim();
            string regex = tmp[1].Trim();
            terminals.Add( new Terminal( sym, new Regex( "\\G("+regex+")" ) ) );
        }
    }
}