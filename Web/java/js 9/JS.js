document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("advancedForm");
    const errorsDiv = document.getElementById("formErrors");

    form.addEventListener("submit", (e) => {
        e.preventDefault();
        errorsDiv.innerHTML = "";
        
        const login = document.getElementById("login");
        const name = document.getElementById("name");
        const pass1 = document.getElementById("password1");
        const pass2 = document.getElementById("password2");
        const email = document.getElementById("email");
        const birth = document.getElementById("birthDate");
        const university = document.getElementById("university");
        const about = document.getElementById("about");
        const skills = document.getElementById("skills");
        const experience = document.getElementById("experience");
        
        const fields = [login, name, pass1, pass2, email, about, skills];
        fields.forEach(f => f.classList.remove("invalid"));
        
        let errors = [];
        
        if (!/^[a-zA-Z0-9]{3,16}$/.test(login.value)) {
            errors.push("Логин: от 3 до 16 латинских букв и цифр.");
            login.classList.add("invalid");
        }
        
        if (!/^[А-Яа-яЁё]+([\\s-][А-Яа-яЁё]+)*$/.test(name.value)) {
            errors.push("Имя: только кириллица, допустимы пробелы и дефисы.");
            name.classList.add("invalid");
        }
        
        const passRegex = /^(?=.*[a-zа-я])(?=.*[A-ZА-Я])(?=.*\d)(?=.*[~!?@#$%^&*_\-+()\[\]{}<>\/\\|\"'.:,;]).{8,128}$/;
        if (!passRegex.test(pass1.value)) {
            errors.push("Пароль: 8-128 символов, минимум 1 строчная, 1 заглавная буква, 1 цифра, 1 спецсимвол.");
            pass1.classList.add("invalid");
        }
        
        if (pass1.value !== pass2.value) {
            errors.push("Пароли не совпадают.");
            pass2.classList.add("invalid");
        }
        
        const emailRegex = /^(([^<>()[\].,;:\s@"]+(\.[^<>()[\].,;:\s@"]+)*)|(".+"))@(([^<>()[\].,;:\s@"]+\.)+[^<>()[\].,;:\s@"]{2,})$/iu;
        if (!emailRegex.test(email.value)) {
            errors.push("Email некорректен: минимум 2 символа до @ и домены от 2 до 4 символов.");
            email.classList.add("invalid");
        }
        
        if (birth.value && new Date(birth.value) > new Date()) {
            errors.push("Дата рождения не может быть позже текущей.");
            birth.classList.add("invalid");
        }
        
        if (university.value === "none") {
            errors.push("Выберите университет.");
            university.classList.add("invalid");
        }
        
        if (about.value.trim().length < 20) {
            errors.push("Поле 'О себе' должно содержать минимум 20 символов.");
            about.classList.add("invalid");
        }
        
        if (skills.value.trim().length < 20) {
            errors.push("Поле 'Навыки' должно содержать минимум 20 символов.");
            skills.classList.add("invalid");
        }
        
        if (errors.length > 0) {
            errorsDiv.innerHTML = errors.map(e => `<div>• ${e}</div>`).join("");
        } else {
            alert("Форма успешно отправлена!");
            form.reset();
        }
    });
});