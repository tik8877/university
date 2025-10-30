<?php
session_start();
if (isset($_POST['answer4'])) {
    $_SESSION['answer4'] = $_POST['answer4'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 5</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 5 из 10</h2>
    <form action="task6.php" method="post">
        <p class="question-text">Какой язык используется для оформления внешнего вида сайта?</p>
        <label><input type="radio" name="answer5" value="HTML"> HTML</label>
        <label><input type="radio" name="answer5" value="JavaScript"> JavaScript</label>
        <label><input type="radio" name="answer5" value="CSS"> CSS</label>
        <label><input type="radio" name="answer5" value="Python"> Python</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
