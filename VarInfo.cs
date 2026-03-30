using System.Security.Cryptography.X509Certificates;

public class VarInfo
{
    public readonly Token token; //for debugging/error reporting
    public readonly VarType type;
    public readonly VarLocation location;

    public VarInfo(Token token, VarType type, VarLocation location)
    {
        this.token=token;
        this.type=type;
        this.location=location;
    }
}
