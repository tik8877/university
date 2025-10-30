n = int(input())
a = list(map(int, input().split()))
count = 0

for l in range(n):
    for r in range(l + 2, n):
        found = False
        # Проверяем все возможные тройки в подотрезке от l до r
        for i in range(l, r + 1):
            for j in range(i + 1, r + 1):
                for k in range(j + 1, r + 1):
                    if 2 * a[j] == a[i] + a[k]:
                        found = True
                        break
                if found:
                    break
            if found:
                break
        if found:
            count += 1

print(count)