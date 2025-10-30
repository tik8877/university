from math import gcd
from collections import defaultdict

MOD = 998244353
MAX_B = 100  # Уменьшаем диапазон для b, разумное значение

# Функция для проверки, является ли дробь a/b несократимой
def is_valid(a, b):
    return gcd(a * b, a * a + b * b) == 1

def solve(n, a):
    dp = defaultdict(int)
    dp[0] = 1  # начальное состояние

    for ai in a:
        ndp = defaultdict(int)
        # Перебираем все возможные b в пределах разумного диапазона
        for b in range(1, MAX_B + 1):
            if is_valid(ai, b):
                for g in dp:
                    new_gcd = b if g == 0 else gcd(g, b)
                    ndp[new_gcd] = (ndp[new_gcd] + dp[g] * b) % MOD
        dp = ndp

    return dp.get(1, 0)  # возвращаем 0, если dp[1] не существует

n = int(input())
a = list(map(int, input().split()))
print(solve(n, a))
