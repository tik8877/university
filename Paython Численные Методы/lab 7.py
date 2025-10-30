import numpy as np
import matplotlib.pyplot as plt

# Функция, корень которой нужно найти
def f(x):
    return x**3 - 6*x**2 + 4*x + 12

# Метод деления отрезка пополам (бисекции)
def bisection_method(f, a, b, tol=1e-6, max_iter=100):
    if f(a) * f(b) >= 0:
        raise ValueError("Функция должна иметь разные знаки на концах отрезка [a, b]")

    iterations = []
    for _ in range(max_iter):
        c = (a + b) / 2
        iterations.append(c)
        if abs(f(c)) < tol or (b - a) / 2 < tol:
            return c, iterations

        if f(c) * f(a) < 0:
            b = c
        else:
            a = c

    raise RuntimeError("Метод не сошелся за указанное число итераций")

# Метод секущих
def secant_method(f, x0, x1, tol=1e-6, max_iter=100):
    iterations = [x0, x1]
    for _ in range(max_iter):
        if abs(f(x1) - f(x0)) < 1e-12:  # Защита от деления на ноль
            raise ValueError("Деление на ноль в методе секущих")

        x2 = x1 - f(x1) * (x1 - x0) / (f(x1) - f(x0))
        iterations.append(x2)

        if abs(x2 - x1) < tol:
            return x2, iterations

        x0, x1 = x1, x2

    raise RuntimeError("Метод не сошелся за указанное число итераций")

# График функции
def plot_function(f, a, b):
    x = np.linspace(a, b, 500)
    y = f(x)
    plt.figure(figsize=(10, 6))
    plt.plot(x, y, label="f(x)")
    plt.axhline(0, color='black', linewidth=0.8, linestyle='--')
    plt.xlabel("x")
    plt.ylabel("f(x)")
    plt.title("График функции")
    plt.grid()
    plt.legend()
    plt.show()

# Основной код
if __name__ == "__main__":
    a, b = 0, 5  # Границы отрезка для метода бисекции
    x0, x1 = 2, 4  # Начальные приближения для метода секущих

    plot_function(f, a - 1, b + 1)

    # Метод бисекции
    try:
        root_bisection, iter_bisection = bisection_method(f, a, b)
        print(f"Метод бисекции: Корень = {root_bisection:.6f}, Итерации = {len(iter_bisection)}")
    except Exception as e:
        print(f"Метод бисекции: {e}")

    # Метод секущих
    try:
        root_secant, iter_secant = secant_method(f, x0, x1)
        print(f"Метод секущих: Корень = {root_secant:.6f}, Итерации = {len(iter_secant)}")
    except Exception as e:
        print(f"Метод секущих: {e}")

    # Визуализация методов
    plt.figure(figsize=(12, 6))

    # Метод бисекции
    plt.subplot(1, 2, 1)
    x = np.linspace(a, b, 500)
    y = f(x)
    plt.plot(x, y, label="f(x)")
    plt.scatter(iter_bisection, [f(c) for c in iter_bisection], color='red', label="Итерации")
    plt.axhline(0, color='black', linewidth=0.8, linestyle='--')
    plt.title("Метод бисекции")
    plt.xlabel("x")
    plt.ylabel("f(x)")
    plt.grid()
    plt.legend()

    # Метод секущих
    plt.subplot(1, 2, 2)
    plt.plot(x, y, label="f(x)")
    plt.scatter(iter_secant, [f(c) for c in iter_secant], color='blue', label="Итерации")
    plt.axhline(0, color='black', linewidth=0.8, linestyle='--')
    plt.title("Метод секущих")
    plt.xlabel("x")
    plt.ylabel("f(x)")
    plt.grid()
    plt.legend()

    plt.tight_layout()
    plt.show()
