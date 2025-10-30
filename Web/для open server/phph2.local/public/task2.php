<?php
session_start();
if (isset($_POST['answer1'])) {
    $_SESSION['answer1'] = $_POST['answer1'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 2</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 2 из 10</h2>
    <form action="task3.php" method="post">
        <p class="question-text">Какая функция в PHP используется для вывода текста?</p>
        <label><input type="radio" name="answer2" value="print"> print</label>
        <label><input type="radio" name="answer2" value="write"> write</label>
        <label><input type="radio" name="answer2" value="echo"> echo</label>
        <label><input type="radio" name="answer2" value="say"> say</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
