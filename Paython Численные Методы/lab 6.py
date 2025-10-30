import numpy as np
import matplotlib.pyplot as plt

# Задаем задачу Коши: y' = f(t, y), y(0) = y0
# Пример: y' = -2 * t * y^2, y(0) = 1

def f(t, y):
    return -2 * t * y**2

def exact_solution(t):
    return 1 / (1 + t**2)

# Реализация метода Рунге-Кутты 2-го порядка
def runge_kutta_2(f, t0, y0, h, n):
    t = t0
    y = y0
    ts = [t0]
    ys = [y0]
    for _ in range(n):
        k1 = f(t, y)
        k2 = f(t + h, y + h * k1)
        y += h * (k1 + k2) / 2
        t += h
        ts.append(t)
        ys.append(y)
    return np.array(ts), np.array(ys)

# Реализация метода Рунге-Кутты 4-го порядка
def runge_kutta_4(f, t0, y0, h, n):
    t = t0
    y = y0
    ts = [t0]
    ys = [y0]
    for _ in range(n):
        k1 = f(t, y)
        k2 = f(t + h / 2, y + h * k1 / 2)
        k3 = f(t + h / 2, y + h * k2 / 2)
        k4 = f(t + h, y + h * k3)
        y += h * (k1 + 2 * k2 + 2 * k3 + k4) / 6
        t += h
        ts.append(t)
        ys.append(y)
    return np.array(ts), np.array(ys)

# Основные параметры задачи
t0 = 0
y0 = 1
T = 1

# Исследуем влияние шага на приближенное решение
steps = [0.1, 0.05, 0.01]

for h in steps:
    n = int((T - t0) / h)

    # Метод Рунге-Кутта 2-го порядка
    t_rk2, y_rk2 = runge_kutta_2(f, t0, y0, h, n)

    # Метод Рунге-Кутта 4-го порядка
    t_rk4, y_rk4 = runge_kutta_4(f, t0, y0, h, n)

    # Точное решение
    t_exact = np.linspace(t0, T, 1000)
    y_exact = exact_solution(t_exact)

    # Вывод результатов в консоль
    print(f"\nШаг h = {h}")
    print("Метод Рунге-Кутта 2-го порядка:")
    for i, (t_val, y_val) in enumerate(zip(t_rk2, y_rk2)):
        print(f"t = {t_val:.2f}, y = {y_val:.6f}")

    print("\nМетод Рунге-Кутта 4-го порядка:")
    for i, (t_val, y_val) in enumerate(zip(t_rk4, y_rk4)):
        print(f"t = {t_val:.2f}, y = {y_val:.6f}")

    # Построение графиков
    plt.figure(figsize=(10, 6))
    plt.plot(t_exact, y_exact, 'k-', label='Точное решение')
    plt.plot(t_rk2, y_rk2, 'b--o', label='Рунге-Кутта 2-го порядка')
    plt.plot(t_rk4, y_rk4, 'r--x', label='Рунге-Кутта 4-го порядка')
    plt.title(f'Шаг h = {h}')
    plt.xlabel('t')
    plt.ylabel('y')
    plt.legend()
    plt.grid()

    # Сохранение графика
    plt.savefig(f"solution_h_{h}.png")
    plt.show()
