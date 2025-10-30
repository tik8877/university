<?php
session_start();
if (isset($_POST['answer9'])) {
    $_SESSION['answer9'] = $_POST['answer9'];
}
?>
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <title>Вопрос 10</title>
    <link rel="stylesheet" href="style.css">
</head>
<body>
<div class="container">
    <h2 class="question-number">Вопрос 10 из 10</h2>
    <form action="result.php" method="post">
        <p class="question-text">Какая технология отвечает за динамическое обновление части страницы без перезагрузки?</p>
        <label><input type="radio" name="answer10" value="AJAX"> AJAX</label>
        <label><input type="radio" name="answer10" value="JSON Parser"> JSON Parser</label>
        <label><input type="radio" name="answer10" value="JavaScript Framework"> JavaScript-фреймворк</label>
        <label><input type="radio" name="answer10" value="Web API"> Web API</label>
        <input type="submit" value="Завершить">
    </form>
</div>
</body>
</html>
