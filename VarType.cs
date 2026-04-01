public class VarType{
    public static VarType fromToken(Token t){
        switch(t.lexeme){
            case "int": return new IntType();
            case "float": return new FloatType();
            case "string": return new StringType();
            default:
                Utils.error($"Expected variable type, but got {t}");
                throw new Exception();  //dummy
        }
    }

    public override bool Equals(Object? other){
        if( Object.ReferenceEquals(other,null))
            return false;
        return this.GetType() == other.GetType();
    }
    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
    public static bool operator==(VarType? v1, VarType? v2){
        if( Object.ReferenceEquals(v1,v2) )
            return true;
        if( Object.ReferenceEquals(v1,null))
            return false;
        return v1.Equals(v2);
    }
    public static bool operator!=(VarType? v1, VarType? v2){
        return !(v1==v2);
    }

    public static readonly IntType Int = new();
    public static readonly FloatType Float = new();
    public static readonly BoolType Bool = new();
    public static readonly StringType String = new();
    public static readonly VoidType Void = new();
    
}

public class IntType: VarType{
}
public class FloatType: VarType{
}
public class StringType: VarType{
}
public class BoolType: VarType{
}
public class VoidType: VarType{
}

public class ParamInfo{
    public string name;
    public VarType type;
    public ParamInfo(string name, VarType type)
    {
        this.name=name;
        this.type=type;
    }
}
public class FuncType: VarType
{
    public FuncdefNode declarer;
    public VarType returnType;
    public List<ParamInfo> parameters = new();
    public bool builtin;
    public FuncType(VarType returnType, FuncdefNode declarer, bool builtin)
    {
        this.returnType = returnType;
        this.declarer = declarer;
        this.builtin = builtin;
    }
}

public class NeverMatchesAnyType: VarType
{
    public override bool Equals(Object? o)
    {
        return false;
    }
    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }
}