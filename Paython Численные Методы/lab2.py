import numpy as np
import matplotlib.pyplot as plt


# Список доступных функций для интегрирования
def sin_function(x):
    return np.sin(x)


def cos_function(x):
    return np.cos(x)


def exp_function(x):
    return np.exp(x)


def linear_function(x):
    return x


def quadratic_function(x):
    return x ** 2


# Функция для выбора интегрируемой функции
def choose_function():
    print("Выберите функцию для интегрирования:")
    print("1: sin(x)")
    print("2: cos(x)")
    print("3: exp(x)")
    print("4: x (линейная)")
    print("5: x^2 (квадратичная)")

    choice = input("Введите номер функции: ")
    if choice == "1":
        return sin_function, "sin(x)"
    elif choice == "2":
        return cos_function, "cos(x)"
    elif choice == "3":
        return exp_function, "exp(x)"
    elif choice == "4":
        return linear_function, "x"
    elif choice == "5":
        return quadratic_function, "x^2"
    else:
        print("Неверный ввод, выбрана функция sin(x) по умолчанию.")
        return sin_function, "sin(x)"


# Функция для интегрирования методом Гаусса 3-го порядка
def gauss_3rd_order(f, a, b):
    nodes = [-np.sqrt(3 / 5), 0, np.sqrt(3 / 5)]
    weights = [5 / 9, 8 / 9, 5 / 9]
    t = 0.5 * (b - a)
    x_mapped = [a + t * (1 + node) for node in nodes]
    return t * sum(w * f(x) for w, x in zip(weights, x_mapped))


# Функция для интегрирования методом Гаусса 4-го порядка
def gauss_4th_order(f, a, b):
    nodes = [-np.sqrt((3 - 2 * np.sqrt(6 / 5)) / 7), -np.sqrt((3 + 2 * np.sqrt(6 / 5)) / 7),
             np.sqrt((3 + 2 * np.sqrt(6 / 5)) / 7), np.sqrt((3 - 2 * np.sqrt(6 / 5)) / 7)]
    weights = [(18 + np.sqrt(30)) / 36, (18 - np.sqrt(30)) / 36,
               (18 - np.sqrt(30)) / 36, (18 + np.sqrt(30)) / 36]
    t = 0.5 * (b - a)
    x_mapped = [a + t * (1 + node) for node in nodes]
    return t * sum(w * f(x) for w, x in zip(weights, x_mapped))


# Адаптивное интегрирование с контролем точности
def adaptive_integration(f, a, b, eps, method):
    n = 1
    h = (b - a) / n
    integral_old = 0

    integrate = gauss_3rd_order if method == 'gauss_3rd' else gauss_4th_order

    while True:
        integral_new = sum(integrate(f, a + i * h, a + (i + 1) * h) for i in range(n))
        if n > 1 and abs(integral_new - integral_old) / 15 < eps:
            break
        integral_old = integral_new
        n *= 2
        h = (b - a) / n

    return integral_new, h, n


# Функция для отображения графика интегрирования
def plot_integration(f, func_name, a, b, eps, method):
    integral_value, step, divisions = adaptive_integration(f, a, b, eps, method)
    x = np.linspace(a, b, 1000)
    y = f(x)

    plt.plot(x, y, label=f"f(x) = {func_name}", color="blue")

    # Закрашивание области под кривой
    for i in range(divisions):
        x_segment = np.linspace(a + i * step, a + (i + 1) * step, 100)
        plt.fill_between(x_segment, f(x_segment), color="skyblue", alpha=0.3)

    plt.title(
        f'Метод Гаусса {3 if method == "gauss_3rd" else 4}-го порядка\nИнтеграл = {integral_value:.6f}, Шаг = {step:.6f}, Разбиений = {divisions}')
    plt.xlabel("x")
    plt.ylabel("f(x)")
    plt.legend()
    plt.grid(True)
    plt.show()


# Основная программа
def main():
    f, func_name = choose_function()
    a = float(input("Введите нижний предел интегрирования: "))
    b = float(input("Введите верхний предел интегрирования: "))
    eps = float(input("Введите точность eps: "))
    method = input("Введите метод ('gauss_3rd' или 'gauss_4th'): ")

    if method not in ['gauss_3rd', 'gauss_4th']:
        print("Неверный ввод метода, используется 'gauss_3rd' по умолчанию.")
        method = 'gauss_3rd'

    plot_integration(f, func_name, a, b, eps, method)


# Запуск программы
main()
