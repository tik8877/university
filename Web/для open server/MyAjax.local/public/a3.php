<?php
header('Content-Type: text/plain; charset=utf-8');

// Проверяем, что данные получены методом POST
if ($_SERVER['REQUEST_METHOD'] !== 'POST') {
    http_response_code(405);
    die('Ошибка: разрешен только POST-запрос');
}

// Получаем и проверяем параметры
$sex = $_POST['sex'] ?? null;
$height = $_POST['height'] ?? null;

if (!$sex || !$height) {
    http_response_code(400);
    die('Ошибка: не переданы обязательные параметры');
}

if (!in_array($sex, ['man', 'woman'])) {
    http_response_code(400);
    die('Ошибка: неверное значение параметра пол');
}

if (!is_numeric($height) || $height < 140 || $height > 220) {
    http_response_code(400);
    die('Ошибка: неверное значение роста');
}

// Рассчитываем идеальный вес по формуле Брока
$height = (int)$height;
if ($sex === 'man') {
    $idealWeight = ($height - 100) * 1;
} else {
    $idealWeight = ($height - 110) * 1;
}

// Форматируем вывод (1 знак после запятой)
$idealWeight = number_format($idealWeight, 1);

echo "Ваш идеальный вес: {$idealWeight} кг";
?>