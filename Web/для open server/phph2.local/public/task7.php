<?php
session_start();
if (isset($_POST['answer6'])) {
    $_SESSION['answer6'] = $_POST['answer6'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 7</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 7 из 10</h2>
    <form action="task8.php" method="post">
        <p class="question-text">Что означает DOM в JavaScript?</p>
        <label><input type="radio" name="answer7" value="Document Object Model"> Document Object Model</label>
        <label><input type="radio" name="answer7" value="Data Object Method"> Data Object Method</label>
        <label><input type="radio" name="answer7" value="Dynamic Open Memory"> Dynamic Open Memory</label>
        <label><input type="radio" name="answer7" value="Direct Output Manager"> Direct Output Manager</label>
        <input type="submit" value="Далее">
    </form>
</div>
</body>
</html>
