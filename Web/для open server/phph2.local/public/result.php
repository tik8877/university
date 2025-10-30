<?php
session_start();

// Сохраняем последний ответ, если он пришёл с POST
if (isset($_POST['answer10'])) {
    $_SESSION['answer10'] = $_POST['answer10'];
}

// Список всех ответов, которые должны быть заданы
$required_answers = ['answer1', 'answer2', 'answer3', 'answer4', 'answer5', 
                     'answer6', 'answer7', 'answer8', 'answer9', 'answer10'];

// Массив правильных ответов — НЕ ИЗМЕНЯЕМ!
$correct_answers = [
    'answer1' => '<a>',
    'answer2' => 'print',
    'answer3' => '404',
    'answer4' => '<link>',
    'answer5' => 'CSS',
    'answer6' => 'POST',
    'answer7' => 'Document Object Model',
    'answer8' => '<ul>',
    'answer9' => 'Скрывает элемент',
    'answer10' => 'AJAX'
];


// Подсчёт баллов
$score = 0;
foreach ($correct_answers as $question => $correct_answer) {
    if (isset($_SESSION[$question]) && $_SESSION[$question] === $correct_answer) {
        $score++;
    }
}

// Вычисление процента
$total_questions = count($correct_answers);
$percentage = ($score / $total_questions) * 100;

// Определение оценки
if ($percentage >= 90) {
    $grade = "Отлично (5)";
} elseif ($percentage >= 75) {
    $grade = "Хорошо (4)";
} elseif ($percentage >= 60) {
    $grade = "Удовлетворительно (3)";
} else {
    $grade = "Неудовлетворительно (2)";
}
?>

<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Результаты теста</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h1>Результаты тестирования</h1>

    <div class="test-info">
        <h2>Ваша оценка: <?php echo $grade; ?></h2>
        <p>Правильных ответов: <strong><?php echo $score; ?></strong> из <?php echo $total_questions; ?></p>
        <p>Процент правильных ответов: <strong><?php echo round($percentage, 2); ?>%</strong></p>
    </div>

    <h2>Подробные результаты:</h2>
    <table>
        <tr>
            <th>Вопрос</th>
            <th>Ваш ответ</th>
            <th>Правильный ответ</th>
            <th>Результат</th>
        </tr>
        <?php foreach ($correct_answers as $question => $correct_answer): ?>
            <tr>
                <td>Вопрос <?php echo substr($question, 6); ?></td>
                <td><?php echo isset($_SESSION[$question]) ? htmlspecialchars($_SESSION[$question]) : '—'; ?></td>
                <td><?php echo htmlspecialchars($correct_answer); ?></td>
                <td><?php echo (isset($_SESSION[$question]) && $_SESSION[$question] === $correct_answer) ? '✅' : '❌'; ?></td>
            </tr>
        <?php endforeach; ?>
    </table>

    <div class="footer">
        <a href="index.php" class="btn">Пройти тест снова</a>
        <p>Тест завершён: <?php echo date("d.m.Y H:i"); ?></p>
    </div>
</div>
</body>
</html>