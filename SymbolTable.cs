using ASM;

public class SymbolTable
{

    //The current symbol table.
    //Initialize with a global symbol table
    public static SymbolTable current = new SymbolTable(null);

    //linked list
    private SymbolTable? prev;

    public Dictionary<string, VarInfo> decls = new();


    private static void declareBuiltin(string name, VarType rtype,
                                         List<VarType> argTypes)
    {
        var t = new Token("ID", -1, name);
        //FuncType wants a link to the FuncdefNode
        FuncdefNode FN = new FuncdefNode(t);
        FN.stmts = new StmtsNode(); //dummy, empty
        var FT = new FuncType(rtype, FN, true);
        var loc = new GlobalLocation(new Label(name));
        FN.info = new VarInfo(t,FT,loc);
        declare(t, FT, loc );
    }

    public static void populateBuiltins()
    {
        declareBuiltin("putc", VarType.Bool, [VarType.Int]);
        declareBuiltin("newline", VarType.Void, []);
        declareBuiltin("putv", VarType.Bool, [VarType.Int, VarType.Int]);
        declareBuiltin("getc", VarType.Int, []);
        declareBuiltin("print", VarType.Void, [VarType.String]);
    }

    //create new table and link to previous one
    private SymbolTable(SymbolTable? prev)
    {
        this.prev = prev;
    }
    public static void addScope()
    {
        throw new NotImplementedException();
    }
    public static void removeScope()
    {
        throw new NotImplementedException();
    }
    //These check all symbol tables for the given name

    //lookup a variable.
    //Raise error if variable does not exist.
    //'line' is for error reporting only.
    public static VarInfo lookup(string name, int line)
    {
        throw new NotImplementedException();
    }

    //lookup a variable; if it doesn't exist, return null
    public static VarInfo? lookupIfExists(string name)
    {
        throw new NotImplementedException();
    }

    public static void declare(Token id, VarType type, VarLocation location)
    {
        throw new NotImplementedException();
    }

}
