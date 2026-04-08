namespace ASM
{
    public static class Asm
    {
        public static List<Op> opcodes = new();
        public static void emit(List<Op> ops)
        {
            opcodes.AddRange(ops);
        }
        public static void emit(params Op[] ops)
        {
            opcodes.AddRange(ops);
        }
        public static void write(TextWriter outputfile, Label mainLabel)
        {
            outputfile.Write(@$"
.section .text
.global _start

_start:
andq $~0xf, %rsp   //align the stack

sub $32, %rsp
call rtinit
add $32, %rsp


call {mainLabel.lbl}

push %rax

sub $32, %rsp
call rtcleanup
add $32, %rsp

//main's return value comes back in rax
//Call ExitProcess(rax)
pop %rcx        //saved rax value from main
subq $32, %rsp     //shadow space
call ExitProcess
");
            foreach (var op in opcodes)
            {
                outputfile.WriteLine(op);
            }


            outputfile.WriteLine("emptyString:");
            outputfile.WriteLine("    .quad 0");

            foreach(var x in StringPool.pewl)
            {
                string s = x.Key ;
                Label lbl = x.Value;
                //write out label and then the string length
                //and then string data
                throw new NotImplementedException();
            }

            outputfile.WriteLine(".section .data");
            
            foreach(var tmp in SymbolTable.current.decls){
                var name = tmp.Key;
                var info = tmp.Value;
                if( info.type == VarType.String)
                {
                    outputfile.WriteLine(
                            (info.location as GlobalLocation)!.lbl
                    );
                    outputfile.WriteLine(".quad emptyString");
                    outputfile.WriteLine($".quad {(int)StorageClass.STATIC}");
                    
                }
            }

            outputfile.WriteLine(".section .bss");
            throw new NotImplementedException();
        }
    }
}