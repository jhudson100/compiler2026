using System.Diagnostics.CodeAnalysis;

public class Utils{

    [DoesNotReturn]
    public static void error(string msg){
        Console.Error.WriteLine(msg);
        Environment.Exit(1);
    }
}
