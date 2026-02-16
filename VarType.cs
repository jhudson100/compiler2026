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