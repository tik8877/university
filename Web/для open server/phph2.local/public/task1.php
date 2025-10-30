<?php
session_start();
if (isset($_POST['answer0'])) {
    $_SESSION['answer0'] = $_POST['answer0'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 1</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 1 из 10</h2>
    <form action="task2.php" method="post">
        <p class="question-text">Какой тег HTML используется для создания гиперссылки?</p>
        <label><input type="radio" name="answer1" value="<a>"> &lt;a&gt;</label>
        <label><input type="radio" name="answer1" value="<link>"> &lt;link&gt;</label>
        <label><input type="radio" name="answer1" value="<href>"> &lt;href&gt;</label>
        <label><input type="radio" name="answer1" value="<hyperlink>"> &lt;hyperlink&gt;</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
