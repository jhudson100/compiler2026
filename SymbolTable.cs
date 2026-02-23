public class SymbolTable
{

    //The current symbol table.
    //Initialize with a global symbol table
    private static SymbolTable current = new SymbolTable(null);

    //linked list
    private SymbolTable? prev;

    private Dictionary<string, VarInfo> decls = new();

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
