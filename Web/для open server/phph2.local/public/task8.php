<?php
session_start();
if (isset($_POST['answer7'])) {
    $_SESSION['answer7'] = $_POST['answer7'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 8</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 8 из 10</h2>
    <form action="task9.php" method="post">
        <p class="question-text">Какой HTML тег используется для ненумерованного списка?</p>
        <label><input type="radio" name="answer8" value="<ul>"> &lt;ul&gt;</label>
        <label><input type="radio" name="answer8" value="<ol>"> &lt;ol&gt;</label>
        <label><input type="radio" name="answer8" value="<li>"> &lt;li&gt;</label>
        <label><input type="radio" name="answer8" value="<list>"> &lt;list&gt;</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
