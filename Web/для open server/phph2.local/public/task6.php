<?php
session_start();
if (isset($_POST['answer5'])) {
    $_SESSION['answer5'] = $_POST['answer5'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 6</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 6 из 10</h2>
    <form action="task7.php" method="post">
        <p class="question-text">Какой метод отправки формы скрывает параметры в адресной строке?</p>
        <label><input type="radio" name="answer6" value="GET"> GET</label>
        <label><input type="radio" name="answer6" value="POST"> POST</label>
        <label><input type="radio" name="answer6" value="SEND"> SEND</label>
        <label><input type="radio" name="answer6" value="HIDE"> HIDE</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
