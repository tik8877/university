<?php
header('Content-Type: application/json; charset=utf-8');
error_reporting(0); // Отключаем вывод ошибок в ответ

// Массив зарегистрированных пользователей
$registered_users = [
    'Ivan_php' => [
        'full_name' => 'Иванов Иван Иванович',
        'password' => '12345' // В реальном проекте используйте password_hash()
    ],
    'Petr_web' => [
        'full_name' => 'Петров Петр Петрович',
        'password' => 'qwerty'
    ],
    'Anna_db' => [
        'full_name' => 'Аннова Анна Антоновна',
        'password' => 'password'
    ],
    'Sergey_js' => [
        'full_name' => 'Сергеев Сергей Сергеевич',
        'password' => 'admin'
    ]
];

// Стандартный ответ при ошибке
$response = [
    'status' => 'error',
    'message' => 'Неизвестная ошибка сервера'
];

try {
    // Проверяем метод запроса
    if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
        throw new Exception('Доступ только через POST-запрос');
    }

    // Получаем и очищаем данные
    $username = trim($_POST['username'] ?? '');
    $password = trim($_POST['password'] ?? '');
    $check_type = trim($_POST['check'] ?? '');

    // Проверяем тип операции
    if ($check_type === 'login') {
        // Проверка логина
        if (empty($username)) {
            throw new Exception('Логин не может быть пустым');
        }

        if (array_key_exists($username, $registered_users)) {
            $response = [
                'status' => 'registered',
                'message' => 'Пользователь найден'
            ];
        } else {
            $response = [
                'status' => 'error',
                'message' => 'Вы не зарегистрированный пользователь!'
            ];
        }
    } 
    elseif ($check_type === 'password') {
        // Проверка пароля
        if (empty($username) || empty($password)) {
            throw new Exception('Логин и пароль обязательны');
        }

        if (!array_key_exists($username, $registered_users)) {
            throw new Exception('Пользователь не найден');
        }

        if ($registered_users[$username]['password'] === $password) {
            $response = [
                'status' => 'success',
                'message' => 'Здравствуйте, ' . $registered_users[$username]['full_name']
            ];
        } else {
            $response = [
                'status' => 'error',
                'message' => 'Неверный пароль!'
            ];
        }
    } else {
        throw new Exception('Некорректный тип проверки');
    }

} catch (Exception $e) {
    $response['message'] = $e->getMessage();
}

// Отправляем ответ в JSON-формате
echo json_encode($response, JSON_UNESCAPED_UNICODE);
exit();
?>