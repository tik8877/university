import math
from itertools import product
from math import gcd
from functools import reduce

MOD = 998244353

def all_valid_b(a_i):
    res = []
    for b in range(1, 1001):  # разумный лимит
        if (a_i * b) != 0 and (a_i**2 + b**2) % (a_i * b) == 0:
            res.append(b)
    return res

def total_gcd(arr):
    return reduce(gcd, arr)

def solve(n, a):
    valid_b_lists = [all_valid_b(a_i) for a_i in a]
    result = 0

    for b in product(*valid_b_lists):
        if total_gcd(b) == 1:
            prod = 1
            for val in b:
                prod = (prod * val) % MOD
            result = (result + prod) % MOD

    return result

# ---- Ввод пользователя ----
n = int(input())
a = list(map(int, input().split()))
print(solve(n, a))
