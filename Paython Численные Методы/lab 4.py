import numpy as np
import matplotlib.pyplot as plt


def jacobi_method(A, b, x0, tol, max_iter):
    n = len(A)
    x = x0.copy()
    residuals = []
    for k in range(max_iter):
        x_new = np.zeros_like(x)
        for i in range(n):
            s = sum(A[i, j] * x[j] for j in range(n) if j != i)
            x_new[i] = (b[i] - s) / A[i, i]
        residual = np.linalg.norm(A @ x_new - b)
        residuals.append(residual)
        if residual < tol:
            return x_new, residuals, k + 1
        x = x_new
    return x, residuals, max_iter


def gauss_seidel_method(A, b, x0, tol, max_iter):
    n = len(A)
    x = x0.copy()
    residuals = []
    for k in range(max_iter):
        x_new = x.copy()
        for i in range(n):
            s1 = sum(A[i, j] * x_new[j] for j in range(i))
            s2 = sum(A[i, j] * x[j] for j in range(i + 1, n))
            x_new[i] = (b[i] - s1 - s2) / A[i, i]
        residual = np.linalg.norm(A @ x_new - b)
        residuals.append(residual)
        if residual < tol:
            return x_new, residuals, k + 1
        x = x_new
    return x, residuals, max_iter


# Ввод данных пользователем
def user_input():
    print("Введите размерность матрицы A:")
    n = int(input())
    print(f"Введите элементы матрицы A ({n}x{n}):")
    A = np.array([list(map(float, input(f"Строка {i + 1}: ").split())) for i in range(n)])

    print("Введите элементы вектора b:")
    b = np.array(list(map(float, input().split())))

    print("Введите начальное приближение x0:")
    x0 = np.array(list(map(float, input().split())))

    print("Введите точность (например, 1e-6):")
    tol = float(input())

    print("Введите максимальное число итераций:")
    max_iter = int(input())

    return A, b, x0, tol, max_iter


# Пример ввода
"""

Размерность матрицы: 3
Матрица A:
 4 1 2
 3 5 1
 1 1 3
Вектор b: 4 7 3
Начальное приближение x0: 0 0 0
Точность: 1e-6
Максимальное число итераций: 100
"""

# Основной блок
A, b, x0, tol, max_iter = user_input()

# Метод Якоби
x_jacobi, residuals_jacobi, iter_jacobi = jacobi_method(A, b, x0, tol, max_iter)

# Метод Зейделя
x_seidel, residuals_seidel, iter_seidel = gauss_seidel_method(A, b, x0, tol, max_iter)

# Вывод результатов
print("\nМетод Якоби:")
print("Решение:", x_jacobi)
print("Число итераций:", iter_jacobi)

print("\nМетод Зейделя:")
print("Решение:", x_seidel)
print("Число итераций:", iter_seidel)

# Построение графиков
plt.figure(figsize=(10, 6))
plt.plot(residuals_jacobi, label='Метод Якоби', marker='o')
plt.plot(residuals_seidel, label='Метод Зейделя', marker='s')
plt.yscale('log')
plt.xlabel('Номер итерации')
plt.ylabel('Норма невязки')
plt.title('Сравнение методов: Якоби и Зейделя')
plt.legend()
plt.grid(True)
plt.show()
