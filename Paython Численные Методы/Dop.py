import numpy as np
import matplotlib.pyplot as plt

# Функция для построения интерполяционного полинома Ньютона
def newton_interpolation(x_points, y_points, x_eval):
    n = len(x_points)
    divided_differences = np.zeros((n, n))
    divided_differences[:, 0] = y_points

    for j in range(1, n):
        for i in range(n - j):
            divided_differences[i, j] = (
                divided_differences[i + 1, j - 1] - divided_differences[i, j - 1]
            ) / (x_points[i + j] - x_points[i])

    def newton_poly(x):
        result = divided_differences[0, 0]
        product = 1
        for j in range(1, n):
            product *= (x - x_points[j - 1])
            result += divided_differences[0, j] * product
        return result

    y_eval = np.array([newton_poly(x) for x in x_eval])
    return y_eval

# Функция для нахождения обратной матрицы методом Гаусса
def gauss_inverse(matrix):
    n = matrix.shape[0]
    augmented = np.hstack((matrix, np.eye(n)))

    for i in range(n):
        pivot = augmented[i, i]
        if pivot == 0:
            raise ValueError("Матрица вырожденная, обратной не существует.")

        augmented[i] = augmented[i] / pivot
        for j in range(n):
            if i != j:
                augmented[j] -= augmented[i] * augmented[j, i]

    inverse = augmented[:, n:]
    return inverse

# Пример использования
# 1. Интерполяционный полином Ньютона
x_points = np.array([0, 1, 2, 3])
y_points = np.array([1, 3, 2, 5])
x_eval = np.linspace(min(x_points), max(x_points), 100)

# Интерполяция и построение графика
y_eval = newton_interpolation(x_points, y_points, x_eval)
plt.figure(figsize=(10, 6))
plt.plot(x_eval, y_eval, label="Полином Ньютона")
plt.scatter(x_points, y_points, color="red", label="Узлы интерполяции")
plt.title("Интерполяционный полином Ньютона")
plt.xlabel("x")
plt.ylabel("y")
plt.legend()
plt.grid()
plt.show()

# Вывод узлов интерполяции
print("Узлы интерполяции:")
for xi, yi in zip(x_points, y_points):
    print(f"x = {xi}, y = {yi}")

# 2. Нахождение обратной матрицы методом Гаусса
matrix = np.array([[2, 1], [5, 3]], dtype=float)

# Обратная матрица
try:
    inverse = gauss_inverse(matrix)
    print("\nМатрица:")
    print(matrix)
    print("\nОбратная матрица:")
    print(inverse)
except ValueError as e:
    print(e)
