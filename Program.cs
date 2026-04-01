using System.Text.Encodings.Web;
using System.Text.Unicode;

public class StopIteration : Exception
{
}

public class Program
{

    public static void walkPreorder(TreeNode n, Action<TreeNode> callback)
    {
        try
        {
            walkPreorderHelper(n, callback);
        }
        catch (StopIteration)
        {
        }
    }

    static void walkPreorderHelper(TreeNode n, Action<TreeNode> callback)
    {
        callback(n);
        foreach (TreeNode c in n.getChildren())
        {
            walkPreorderHelper(c, callback);
        }
    }


    public static void walkPostorder(TreeNode n, Action<TreeNode> callback)
    {
        try
        {
            walkPostorderHelper(n, callback);
        }
        catch (StopIteration)
        {
        }
    }

    static void walkPostorderHelper(TreeNode n, Action<TreeNode> callback)
    {
        foreach (TreeNode c in n.getChildren())
        {
            walkPostorderHelper(c, callback);
        }
        callback(n);
    }



    public static void walkPreAndPost(TreeNode n,
                Action<TreeNode> precallback,
                Action<TreeNode> postcallback)
    {
        try
        {
            walkPreAndPostHelper(n, precallback, postcallback);
        }
        catch (StopIteration)
        {
        }
    }

    static void walkPreAndPostHelper(TreeNode n,
                    Action<TreeNode> precallback,
                    Action<TreeNode> postcallback)
    {
        precallback(n);
        foreach (TreeNode c in n.getChildren())
        {
            walkPreAndPostHelper(c, precallback, postcallback);
        }
        postcallback(n);
    }

    static void fallOffEndCheck(CFGNode n, CFGNode funcExit, HashSet<CFGNode> visited)
    {
        visited.Add(n);
        if( n == funcExit)
        {
            Utils.error("Did not use return in non-void function");
        }
        if( n.owner as ReturnNode != null)
        {
            return;
        }
        foreach(var nxt in n.next)
        {
            if( !visited.Contains(nxt))
                fallOffEndCheck(nxt,funcExit,visited);
        }
    }


    public static void Main(string[] args)
    {
        SymbolTable.populateBuiltins();
        
        var T = new Tokenizer();
        using (var r = new StreamReader(args[0]))
        {
            T.setInput(r.ReadToEnd());
        }

        var p = ProgramNode.parse(T);

        walkPreorder(p, (n) =>
        {
            foreach (var c in n.getChildren())
            {
                c.parent = n;
            }
        });
        walkPostorder(p, (n) =>
        {
            var e = n as ExprNode;
            if (e != null)
                e.setType();
        });

        walkPostorder(p, (n) =>
        {
            n.typeCheck();
        });

        ExprNode? topLevel = null;
        int numTemporaries = 0;
        FuncdefNode? currentFunction = null;
        walkPreAndPost(p,
            (n) =>
            {
                var F = n as FuncdefNode;
                if( F != null)
                {
                    currentFunction = F;
                }

                var e = n as ExprNode;
                if (e != null)
                {
                    var v = e as Variable;
                    if( v == null ){
                        if (topLevel == null)
                        {
                            topLevel = e;
                            numTemporaries = 0;
                        }
                        e.temporary = new Temporary(numTemporaries);
                        numTemporaries++;
                    }
                }

            },
            (n) =>
            {
                if (n == topLevel)
                {
                    currentFunction!.maxTemporaries = 
                        Math.Max(currentFunction!.maxTemporaries,
                                numTemporaries);
                    topLevel = null;
                }

            }
        );


        walkPostorder( p, (n) => {
            n.setupCFG();
        });

        walkPreorder(p, (n) =>
        {
            var F = n as FuncdefNode;
            if (F != null && (F.info!.type as FuncType)!.returnType != VarType.Void)
            {
                fallOffEndCheck(F.entry,F.exit,new());
            }
        });

        p.genCode();
        using (var w = new StreamWriter("out.asm"))
        {
            ASM.Asm.write(w, new ASM.Label()); //this is bogus
        }
        Run.compile("out.asm");




        // Treedump.textTree(p, Console.Out);

        // walk( p, (TreeNode n) => {
        //     var e = n as ExprNode;
        //     if( e == null )
        //         return;

        //     using(var w = new StreamWriter("tree.dot"))
        //     {
        //         w.WriteLine("graph foo {");
        //         walk( e, (c) =>
        //         {
        //             ExprNode ee = (ExprNode)c;
        //             w.WriteLine( $"{ee.unique} [label=\"{ee.token.lexeme}\"];");
        //         });

        //         walk( e, (c) => {
        //             ExprNode ee = (ExprNode)c;
        //             foreach(var x in ee.getChildren() ){
        //                 ExprNode xx = (ExprNode)x;
        //                 w.WriteLine( $"{ee.unique} -- {xx.unique}" );
        //             }
        //         });
        //             w.WriteLine("}");   
        //     }
        //     throw new StopIteration();
        // });


        // List<Token> tokens = new();
        // while (true)
        // {
        //     Token tok = T.next();
        //     if( tok.sym == "$")
        //         break;
        //     tokens.Add(tok);
        // }

        // var opts = new System.Text.Json.JsonSerializerOptions();
        // opts.IncludeFields=true;
        // opts.WriteIndented=true;
        // opts.MaxDepth=1000000;
        // //next line is optional; minimizes output escapes
        // opts.Encoder=JavaScriptEncoder.Create(UnicodeRanges.All);
        // string J = System.Text.Json.JsonSerializer.Serialize(tokens,opts);
        // Console.WriteLine(J);

        Environment.Exit(0);
    }

}
