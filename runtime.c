typedef unsigned int uint32_t;
typedef unsigned long long uint64_t;

Static_assert(sizeof(uint32_t) == 4, "Bad size for uint32" );
Static_assert(sizeof(uint64_t) == 8, "Bad size for uint64" );


typedef uint32_t DWORD;
typedef void* HANDLE;

#define NULL 0

static HANDLE stdin;
static HANDLE stdout;
static HANDLE stderr;

typedef struct StackArg_ {
    uint64_t value;
    uint64_t storageClass;
} StackArg;

typedef struct String_{
    uint64_t length;
    char data[1];       //length is bogus
} String;

__attribute__((ms_abi)) HANDLE GetStdHandle(DWORD d);
__attribute__((ms_abi)) void CloseHandle(HANDLE h);
__attribute__((ms_abi)) int WriteFile( HANDLE h, void* p, DWORD count, DWORD* numW, void* overlapped);

//runtime init
__attribute__((ms_abi)) void rtinit()
{
    stdin = GetStdHandle(0xfffffff6);
    stdout = GetStdHandle(0xfffffff5);
    stderr = GetStdHandle(0xfffffff4);
}

//runtime init
__attribute__((ms_abi)) void rtcleanup()
{
    CloseHandle(stdin);
    CloseHandle(stdout);
    CloseHandle(stderr);
}

/*  */
__attribute__((ms_abi)) uint64_t putc(StackArg* ptr)
{
    DWORD count;
    char c = ptr[0].value;
    WriteFile( stdout, &c, 1, &count, NULL );
    return 1;
}


__attribute__((ms_abi)) void print(StackArg* ptr)
{
    String* s = (String*) ptr[0].value;
    DWORD count;
    for(uint64_t i=0;i<s->length;++i){
        WriteFile( stdout, s->data+i, 1, &count, NULL );
    }
}
