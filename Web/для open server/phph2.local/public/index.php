<?php
session_start();
session_destroy(); // сброс предыдущих результатов
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Тест по веб-разработке</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
    <div class="container">
        <h1>Тест по теме «Веб-разработка»</h1>
        <p>Пройдите 10 вопросов и получите свою оценку!</p>
        <a href="task1.php" class="btn">Начать тест</a>
    </div>
</body>
</html>
