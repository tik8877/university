import sys

def solve():
    n = int(input())
    num_queries = 0
    while (1 << num_queries) < n:
        num_queries += 1
    
    responses = []
    for j in range(num_queries):       
        pieces = []
        for i in range(1, n + 1):
            if ((i - 1) >> j) & 1:
                pieces.append(i)
        
        
        print("CHECK " + " ".join(map(str, pieces)))
        sys.stdout.flush()
        response = set(map(int, input().split()))
        responses.append(response)
    result = []
    for p in range(1, n + 1):
        sig = 0
        for j in range(num_queries):
            if p in responses[j]:
                sig |= (1 << j)
        # Часть с кодом sig — это часть номер sig + 1
        result.append(sig + 1)
    print("RESULT " + " ".join(map(str, result)))
    sys.stdout.flush()

solve()