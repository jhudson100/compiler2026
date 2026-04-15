typedef unsigned int uint32_t;
typedef unsigned long long uint64_t;
typedef signed long long int64_t;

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

__attribute__((ms_abi)) void* VirtualAlloc( void* addr, uint64_t size, uint32_t type, uint32_t perms);
#define MEM_COMMIT 0x1000
#define  MEM_RESERVE 0x2000
#define PAGE_READWRITE 0x4

typedef int BOOL;
BOOL VirtualFree(void* addr, uint64_t size, uint32_t flags);
#define MEM_RELEASE 0x8000

char* heap;
//runtime init
__attribute__((ms_abi)) void rtinit()
{
    stdin = GetStdHandle(0xfffffff6);
    stdout = GetStdHandle(0xfffffff5);
    stderr = GetStdHandle(0xfffffff4);
    //a 1MB heap
    heap = VirtualAlloc(0, 1<<20, MEM_COMMIT | MEM_RESERVE, PAGE_READWRITE );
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


__attribute__((ms_abi)) String* concatenateStrings(String* s1, String* s2) {
    #error fixme
}

__attribute__((ms_abi)) String* intToString(int64_t number, uint64_t* rsp, uint64_t* rbp) {
    char x[32];
    unsigned count = toDecimal(number,x);
    String* s = (String*) memory_alloc(rsp,rbp,count+8);
    if(!s){
        fatal();
    }
    s->length = count;
    for(unsigned i=0;i<count;i++){
        s->data[i] = x[i];
    }
    return s;
}

