$(document).ready(function() {
    const $form = $("#advancedForm");
    const $errorsDiv = $("#formErrors");
    
    $form.on("submit", function(e) {
        e.preventDefault();
        $errorsDiv.empty();
        
        const $login = $("#login");
        const $name = $("#name");
        const $pass1 = $("#password1");
        const $pass2 = $("#password2");
        const $email = $("#email");
        const $birth = $("#birthDate");
        const $university = $("#university");
        const $about = $("#about");
        const $skills = $("#skills");
        const $experience = $("#experience");
        
        const $fields = [$login, $name, $pass1, $pass2, $email, $about, $skills, $birth, $university];
        $fields.forEach(f => f.removeClass("invalid"));
        
        let errors = [];
        
        if (!/^[a-zA-Z0-9]{3,16}$/.test($login.val())) {
            errors.push("Логин: от 3 до 16 латинских букв и цифр.");
            $login.addClass("invalid");
        }
        
        if (!/^[А-Яа-яЁё]+([\\s-][А-Яа-яЁё]+)*$/.test($name.val())) {
            errors.push("Имя: только кириллица, допустимы пробелы и дефисы.");
            $name.addClass("invalid");
        }
        
        const passRegex = /^(?=.*[a-zа-я])(?=.*[A-ZА-Я])(?=.*\d)(?=.*[~!?@#$%^&*_\-+()\[\]{}<>\/\\|\"'.:,;]).{8,128}$/;
        if (!passRegex.test($pass1.val())) {
            errors.push("Пароль: 8-128 символов, минимум 1 строчная, 1 заглавная буква, 1 цифра, 1 спецсимвол.");
            $pass1.addClass("invalid");
        }
        
        if ($pass1.val() !== $pass2.val()) {
            errors.push("Пароли не совпадают.");
            $pass2.addClass("invalid");
        }
        
        const emailRegex = /^(([^<>()[\].,;:\s@"]+(\.[^<>()[\].,;:\s@"]+)*)|(".+"))@(([^<>()[\].,;:\s@"]+\.)+[^<>()[\].,;:\s@"]{2,})$/iu;
        if (!emailRegex.test($email.val())) {
            errors.push("Email некорректен: минимум 2 символа до @ и домены от 2 до 4 символов.");
            $email.addClass("invalid");
        }
        
        if ($birth.val() && new Date($birth.val()) > new Date()) {
            errors.push("Дата рождения не может быть позже текущей.");
            $birth.addClass("invalid");
        }
        
        if ($university.val() === "none") {
            errors.push("Выберите университет.");
            $university.addClass("invalid");
        }
        
        if ($about.val().trim().length < 20) {
            errors.push("Поле 'О себе' должно содержать минимум 20 символов.");
            $about.addClass("invalid");
        }
        
        if ($skills.val().trim().length < 20) {
            errors.push("Поле 'Навыки' должно содержать минимум 20 символов.");
            $skills.addClass("invalid");
        }
        
        if (errors.length > 0) {
            $errorsDiv.html(errors.map(e => `<div>• ${e}</div>`).join(""));
        } else {
            alert("Форма успешно отправлена!");
            $form.trigger("reset");
        }
    });
});