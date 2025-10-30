import numpy as np

# Метод Гаусса
def gauss_method(A, f):
    n = len(f)
    for i in range(n):
        for j in range(i + 1, n):
            factor = A[j, i] / A[i, i]
            A[j, i:] -= factor * A[i, i:]
            f[j] -= factor * f[i]
    x = np.zeros_like(f)
    for i in range(n - 1, -1, -1):
        x[i] = (f[i] - np.dot(A[i, i + 1:], x[i + 1:])) / A[i, i]
    return x

# Метод Холецкого
def cholesky_method_custom(A, f):
    n = len(f)
    L = np.zeros_like(A)
    for i in range(n):
        for j in range(i + 1):
            if i == j:
                L[i, j] = np.sqrt(A[i, i] - np.sum(L[i, :j] ** 2))
            else:
                L[i, j] = (A[i, j] - np.sum(L[i, :j] * L[j, :j])) / L[j, j]
    y = np.zeros(n)
    for i in range(n):
        y[i] = (f[i] - np.dot(L[i, :i], y[:i])) / L[i, i]
    x = np.zeros(n)
    for i in range(n - 1, -1, -1):
        x[i] = (y[i] - np.dot(L[i + 1:, i], x[i + 1:])) / L[i, i]
    return x

# Метод прогонки
def tridiagonal_method(A, f):
    n = len(f)
    a = np.zeros(n - 1)
    b = np.zeros(n)
    c = np.zeros(n - 1)
    for i in range(n):
        b[i] = A[i, i]
        if i > 0:
            a[i - 1] = A[i, i - 1]
        if i < n - 1:
            c[i] = A[i, i + 1]
    alpha = np.zeros(n - 1)
    beta = np.zeros(n)
    beta[0] = f[0] / b[0]
    for i in range(1, n):
        denom = b[i] - a[i - 1] * alpha[i - 1]
        alpha[i - 1] = c[i - 1] / denom
        beta[i] = (f[i] - a[i - 1] * beta[i - 1]) / denom
    x = np.zeros(n)
    x[-1] = beta[-1]
    for i in range(n - 2, -1, -1):
        x[i] = beta[i] - alpha[i] * x[i + 1]
    return x

# Основная программа
n = 5  # Размер матрицы
A = np.random.rand(n, n) * 10
f = np.random.rand(n) * 10

print("Сгенерированная матрица A:")
print(A)
print("\nСгенерированный вектор f:")
print(f)

# Приведение к симметричной матрице для метода Холецкого
if not np.allclose(A, A.T):
    A = np.dot(A, A.T)

# Решение систем
x_gauss = gauss_method(A.copy(), f.copy())
x_cholesky = cholesky_method_custom(A.copy(), f.copy())
x_tridiagonal = None  # Проверим, подходит ли матрица для метода прогонки
if np.allclose(np.tril(A, -2), 0) and np.allclose(np.triu(A, 2), 0):
    x_tridiagonal = tridiagonal_method(A.copy(), f.copy())

# Вывод результатов
print("\nРезультаты:")
print("Решение методом Гаусса:")
print(x_gauss)

print("\nРешение методом Холецкого:")
print(x_cholesky)

if x_tridiagonal is not None:
    print("\nРешение методом прогонки:")
    print(x_tridiagonal)
else:
    print("\nМатрица не является трёхдиагональной, метод прогонки не применим.")