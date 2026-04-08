
public static class StringPool
{
    public static Dictionary<string, ASM.Label> pewl = new();

    public static ASM.Label add(string s)
    {
        if( !pewl.ContainsKey(s))
            pewl[s] = new ASM.Label();
        return pewl[s];
    }

}