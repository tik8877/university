import numpy as np
import matplotlib.pyplot as plt

# Определяем функцию
def F(x):
    return x**2+x - 4

# Метод деления отрезка пополам
def bisection_method(f, a, b, tol=1e-5, max_iter=100):
    if f(a) * f(b) >= 0:
        print("Функция должна менять знак на интервале [a, b]")
        return None
    for i in range(max_iter):
        c = (a + b) / 2
        print(f"Итерация {i+1}: a = {a}, b = {b}, c = {c}, F(c) = {f(c)}")
        if abs(f(c)) < tol or (b - a) / 2 < tol:
            return c
        if f(c) * f(a) < 0:
            b = c
        else:
            a = c
    return c

# Метод секущих
def secant_method(f, x0, x1, tol=1e-5, max_iter=100):
    for i in range(max_iter):
        if abs(f(x1) - f(x0)) < tol:
            print("Деление на ноль")
            return None
        x_new = x1 - f(x1) * (x1 - x0) / (f(x1) - f(x0))
        print(f"Итерация {i+1}: x0 = {x0}, x1 = {x1}, x_new = {x_new}, F(x_new) = {f(x_new)}")
        if abs(f(x_new)) < tol:
            return x_new
        x0, x1 = x1, x_new
    return x_new

# Визуализация функции и корней
x = np.linspace(-4, 4, 400)
y = F(x)

plt.figure(figsize=(12, 6))
plt.plot(x, y, label='F(x) = x^2 - 4', color='blue')
plt.axhline(0, color='black', lw=0.5, ls='--')
plt.axvline(0, color='black', lw=0.5, ls='--')
plt.title('График функции F(x)')
plt.xlabel('x')
plt.ylabel('F(x)')
plt.grid()

# Применение метода деления отрезка пополам
root_bisection = bisection_method(F, 0, 3)
plt.plot(root_bisection, F(root_bisection), 'ro', label='Корень (бисекция)')

# Применение метода секущих
root_secant = secant_method(F, 0, 3)
plt.plot(root_secant, F(root_secant), 'go', label='Корень (секущие)')

plt.legend()
plt.show()

print(f'\nКорень методом деления отрезка пополам: {root_bisection}')
print(f'Корень методом секущих: {root_secant}')
