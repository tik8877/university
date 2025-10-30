import numpy as np
import matplotlib.pyplot as plt
from scipy.interpolate import CubicSpline

# Функции для исследования
def f1(x):
    return 1 / (1 + 25 * x ** 2)

def f2(x, k=5):
    return np.exp(-k * x ** 2)

def f3(x):
    return np.abs(x)


def cubic_spline(x, y, x_interp):
    n = len(x)
    h = np.diff(x)
    A = np.zeros((n, n))
    A[0, 0] = 1  # S''(x_0) = 0
    A[-1, -1] = 1  # S''(x_n) = 0
    for i in range(1, n - 1):
        A[i, i - 1] = h[i - 1]
        A[i, i] = 2 * (h[i - 1] + h[i])
        A[i, i + 1] = h[i]
    b = np.zeros(n)
    for i in range(1, n - 1):
        b[i] = 3 * ((y[i + 1] - y[i]) / h[i] - (y[i] - y[i - 1]) / h[i - 1])
    c = np.linalg.solve(A, b)
    a = y[:-1]
    b = (y[1:] - y[:-1]) / h - h * (2 * c[:-1] + c[1:]) / 3
    d = (c[1:] - c[:-1]) / (3 * h)

    spline_values = np.zeros_like(x_interp)
    for i in range(n - 1):
        idx = np.where((x_interp >= x[i]) & (x_interp <= x[i + 1]))[0]
        dx = x_interp[idx] - x[i]
        spline_values[idx] = a[i] + b[i] * dx + c[i] * dx ** 2 + d[i] * dx ** 3

    return spline_valuesа
def lagrange_interpolation_custom(x_nodes, y_nodes, x_values):
    def lagrange_basis(j, x):
        term = 1
        for m in range(len(x_nodes)):
            if m != j:
                term *= (x - x_nodes[m]) / (x_nodes[j] - x_nodes[m])
        return term

    interpolated_values = []
    for x in x_values:
        y = sum(y_nodes[j] * lagrange_basis(j, x) for j in range(len(x_nodes)))
        interpolated_values.append(y)
    return np.array(interpolated_values)

# Кубический сплайн
def cubic_spline_interpolation(f, x_nodes, x_values):
    x_nodes = np.sort(x_nodes)  # Сортируем узлы по возрастанию
    cs = CubicSpline(x_nodes, f(x_nodes))
    return cs(x_values)

# Равномерные узлы
def uniform_nodes(n, a=-1, b=1):
    return np.linspace(a, b, n)

# Чебышевские узлы
def chebyshev_nodes(n, a=-1, b=1):
    return np.cos((2 * np.arange(1, n + 1) - 1) / (2 * n) * np.pi) * (b - a) / 2 + (b + a) / 2

# Построение графиков
def plot_interpolation(f, f_label, n_list, a=-1, b=1, nodes_type='uniform', interp_type='lagrange'):
    x_values = np.linspace(a, b, 500)
    plt.plot(x_values, f(x_values), label=f'Оригинал {f_label}', color='black', linewidth=2)

    for n in n_list:
        if nodes_type == 'uniform':
            nodes = uniform_nodes(n, a, b)
        elif nodes_type == 'chebyshev':
            nodes = chebyshev_nodes(n, a, b)

        if interp_type == 'lagrange':
            interpol_values = lagrange_interpolation_custom(nodes, f(nodes), x_values)
        elif interp_type == 'cubic':
            interpol_values = cubic_spline_interpolation(f, nodes, x_values)

        plt.plot(x_values, interpol_values, label=f'{interp_type.capitalize()} n={n}', linestyle='--')

    plt.legend()
    plt.title(f'{interp_type.capitalize()} интерполяция с {nodes_type} узлами для {f_label}')
    plt.grid(True)
    plt.xlabel("x")
    plt.ylabel("y")
    plt.show()

# Основные параметры
n_values = [5, 10, 15, 20]

while True:
    try:
        q = int(input("Введите Q (0 для выхода): "))
        if q == 0:
            break

        # Графики для разных функций (Лагранж)
        if q == 1:
            plot_interpolation(f1, "f(x) = 1 / (1 + 25x^2)", n_values, nodes_type='uniform', interp_type='lagrange')
        elif q == 2:
            plot_interpolation(f1, "f(x) = 1 / (1 + 25x^2)", n_values, nodes_type='chebyshev', interp_type='lagrange')
        elif q == 3:
            plot_interpolation(lambda x: f2(x, k=5), "f(x) = e^(-5x^2)", n_values, nodes_type='uniform', interp_type='lagrange')
        elif q == 4:
            plot_interpolation(lambda x: f2(x, k=5), "f(x) = e^(-5x^2)", n_values, nodes_type='chebyshev', interp_type='lagrange')
        elif q == 5:
            plot_interpolation(f3, "f(x) = |x|", n_values, nodes_type='uniform', interp_type='lagrange')
        elif q == 6:
            plot_interpolation(f3, "f(x) = |x|", n_values, nodes_type='chebyshev', interp_type='lagrange')

        # Графики для разных функций (Кубический сплайн)
        elif q == 7:
            plot_interpolation(f1, "f(x) = 1 / (1 + 25x^2)", n_values, nodes_type='uniform', interp_type='cubic')
        elif q == 8:
            plot_interpolation(f1, "f(x) = 1 / (1 + 25x^2)", n_values, nodes_type='chebyshev', interp_type='cubic')
        elif q == 9:
            plot_interpolation(lambda x: f2(x, k=5), "f(x) = e^(-5x^2)", n_values, nodes_type='uniform', interp_type='cubic')
        elif q == 10:
            plot_interpolation(lambda x: f2(x, k=5), "f(x) = e^(-5x^2)", n_values, nodes_type='chebyshev', interp_type='cubic')
        elif q == 11:
            plot_interpolation(f3, "f(x) = |x|", n_values, nodes_type='uniform', interp_type='cubic')
        elif q == 12:
            plot_interpolation(f3, "f(x) = |x|", n_values, nodes_type='chebyshev', interp_type='cubic')

    except ValueError:
        print("Некорректный ввод! Пожалуйста введите число.")
