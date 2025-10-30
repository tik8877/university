<?php
session_start();
if (isset($_POST['answer3'])) {
    $_SESSION['answer3'] = $_POST['answer3'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 4</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 4 из 10</h2>
    <form action="task5.php" method="post">
        <p class="question-text">Какой тег HTML используется для подключения стилей?</p>
        <label><input type="radio" name="answer4" value="<link>"> &lt;link&gt;</label>
        <label><input type="radio" name="answer4" value="<style>"> &lt;style&gt;</label>
        <label><input type="radio" name="answer4" value="<script>"> &lt;script&gt;</label>
        <label><input type="radio" name="answer4" value="<css>"> &lt;css&gt;</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
