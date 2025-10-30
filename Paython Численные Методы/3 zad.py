def solve():
    n = int(input())
    a = list(map(int, input().split()))

    s = set()
    for x in a:
        while x > 0 and x in s:
            x //= 2
        if x > 0:
            s.add(x)

    print(len(s))

solve()