<?php
session_start();
if (isset($_POST['answer2'])) {
    $_SESSION['answer2'] = $_POST['answer2'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 3</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 3 из 10</h2>
    <form action="task4.php" method="post">
        <p class="question-text">Что означает HTTP-статус 404?</p>
        <label><input type="radio" name="answer3" value="404"> Страница не найдена</label>
        <label><input type="radio" name="answer3" value="500"> Внутренняя ошибка сервера</label>
        <label><input type="radio" name="answer3" value="403"> Доступ запрещён</label>
        <label><input type="radio" name="answer3" value="301"> Постоянное перенаправление</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>

