<?php
session_start();
if (isset($_POST['answer8'])) {
    $_SESSION['answer8'] = $_POST['answer8'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 9</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 9 из 10</h2>
    <form action="task10.php" method="post">
        <p class="question-text">Что делает свойство CSS <code>display: none</code>?</p>
        <label><input type="radio" name="answer9" value="Скрывает элемент"> Скрывает элемент</label>
        <label><input type="radio" name="answer9" value="Делает элемент прозрачным"> Делает элемент прозрачным</label>
        <label><input type="radio" name="answer9" value="Удаляет элемент"> Удаляет элемент</label>
        <label><input type="radio" name="answer9" value="Перемещает элемент"> Перемещает элемент</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
