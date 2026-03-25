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

call {mainLabel.lbl}

//main's return value comes back in rax
//Call ExitProcess(rax)
movq %rax, %rcx
subq $32, %rsp     //shadow space
call ExitProcess
");
            foreach (var op in opcodes)
            {
                outputfile.WriteLine(op);
            }

            outputfile.WriteLine(".section .bss");
            throw new NotImplementedException();
        }
    }
}