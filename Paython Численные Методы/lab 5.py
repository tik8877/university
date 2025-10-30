import numpy as np
import matplotlib.pyplot as plt

# Задаем матрицу A
A = np.array([
    [4, 1, 1],
    [1, 3, 1],
    [1, 1, 2]
], dtype=float)

epsilon = 1e-6  # Точность
x0 = np.array([1, 1, 1], dtype=float)  # Начальный вектор

# Метод прямой итерации с отслеживанием
def power_iteration_with_tracking(A, x0, epsilon):
    x = x0 / np.linalg.norm(x0)
    lambda_old = 0
    iterations = 0
    lambdas = []  # Для хранения собственных чисел на каждой итерации

    while True:
        iterations += 1
        x_next = np.dot(A, x)
        x_next = x_next / np.linalg.norm(x_next)
        lambda_new = np.dot(x_next.T, np.dot(A, x_next))
        lambdas.append(lambda_new)

        if abs(lambda_new - lambda_old) < epsilon:
            break
        lambda_old = lambda_new
        x = x_next

    return lambda_new, x, iterations, lambdas

# Метод вращений Якоби с отслеживанием
def jacobi_method_with_tracking(A, epsilon):
    n = A.shape[0]
    V = np.eye(n)
    iterations = 0
    off_diagonal_norms = []

    while True:
        iterations += 1
        max_val = 0
        p, q = 0, 1

        # Находим максимальный внедиагональный элемент
        for i in range(n):
            for j in range(i + 1, n):
                if abs(A[i, j]) > abs(max_val):
                    max_val = A[i, j]
                    p, q = i, j

        off_diagonal_norm = np.sqrt(np.sum(A**2) - np.sum(np.diag(A)**2))
        off_diagonal_norms.append(off_diagonal_norm)

        if abs(max_val) < epsilon:
            break

        # Считаем угол поворота
        if A[p, p] == A[q, q]:
            theta = np.pi / 4
        else:
            theta = 0.5 * np.arctan(2 * A[p, q] / (A[p, p] - A[q, q]))

        # Построение матрицы вращения
        P = np.eye(n)
        P[p, p] = P[q, q] = np.cos(theta)
        P[p, q] = -np.sin(theta)
        P[q, p] = np.sin(theta)

        # Применяем вращение
        A = P.T @ A @ P
        V = V @ P

    eigenvalues = np.diag(A)
    return eigenvalues, V, iterations, off_diagonal_norms

# Вычисления
lambda_dominant, eigenvector_dominant, iter_power, lambdas_power = power_iteration_with_tracking(A, x0, epsilon)
eigenvalues_jacobi, eigenvectors_jacobi, iter_jacobi, norms_jacobi = jacobi_method_with_tracking(A, epsilon)

# Вывод в консоль
print("\nМетод прямой итерации")
print(f"Доминирующее собственное число: {lambda_dominant:.6f}")
print(f"Соответствующий собственный вектор: {eigenvector_dominant}")
print(f"Количество итераций: {iter_power}")

print("\nМетод вращений Якоби")
print("Собственные числа:", eigenvalues_jacobi)
print("Собственные векторы (столбцы):")
print(eigenvectors_jacobi)
print(f"Количество итераций: {iter_jacobi}")

# Визуализация
fig, axs = plt.subplots(2, 1, figsize=(10, 8))
fig.suptitle("Сходимость методов", fontsize=16)

# Сходимость метода прямой итерации
axs[0].plot(range(1, len(lambdas_power) + 1), lambdas_power, marker='o', label='Доминирующее собственное число')
axs[0].axhline(y=lambda_dominant, color='r', linestyle='--', label='Итоговое значение')
axs[0].set_title("Метод прямой итерации")
axs[0].set_xlabel("Итерация")
axs[0].set_ylabel("Собственное число")
axs[0].legend()
axs[0].grid(True)

# Сходимость метода Якоби
axs[1].plot(range(1, len(norms_jacobi) + 1), norms_jacobi, marker='o', label='Норма внедиагональных элементов')
axs[1].set_title("Метод вращений (Якоби)")
axs[1].set_xlabel("Итерация")
axs[1].set_ylabel("Норма внедиагональных элементов")
axs[1].legend()
axs[1].grid(True)

plt.tight_layout()
plt.savefig("convergence_plot.png")
plt.show()  # Отображение графиков

print("\nГрафики сходимости сохранены в файл 'convergence_plot.png'")
