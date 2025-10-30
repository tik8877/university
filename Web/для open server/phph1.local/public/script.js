document.getElementById('loginForm').addEventListener('submit', async function(e) {
    e.preventDefault();
    
    const username = document.getElementById('username').value.trim();
    const passwordContainer = document.getElementById('passwordContainer');
    const passwordInput = document.getElementById('password');
    const submitBtn = document.getElementById('submitBtn');
    const messageDiv = document.getElementById('message');
    
    // Очищаем предыдущие сообщения
    messageDiv.textContent = '';
    messageDiv.className = '';

    try {
        // Если поле пароля скрыто, проверяем логин
        if (passwordContainer.style.display === 'none') {
            if (!username) {
                showMessage('Пожалуйста, введите логин', 'error');
                return;
            }

            const response = await fetch('check_user.php', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `username=${encodeURIComponent(username)}&check=login`
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const data = await response.json();

            if (data.status === 'registered') {
                passwordContainer.style.display = 'block';
                submitBtn.textContent = 'Войти';
                showMessage('Пожалуйста, введите ваш пароль', 'success');
                passwordInput.focus();
            } else {
                showMessage(data.message || 'Вы не зарегистрированный пользователь!', 'error');
            }
        } 
        // Иначе проверяем пароль
        else {
            const password = passwordInput.value.trim();

            if (!password) {
                showMessage('Пожалуйста, введите пароль', 'error');
                return;
            }

            const response = await fetch('check_user.php', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                },
                body: `username=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}&check=password`
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const data = await response.json();

            if (data.status === 'success') {
                showMessage(data.message, 'success');
                passwordContainer.style.display = 'none';
                submitBtn.textContent = 'Проверить';
                passwordInput.value = '';
            } else {
                showMessage(data.message || 'Неверный пароль!', 'error');
                passwordInput.value = '';
                passwordInput.focus();
            }
        }
    } catch (error) {
        console.error('Ошибка:', error);
        showMessage('Произошла ошибка при проверке. Пожалуйста, попробуйте позже.', 'error');
    }
});

// Вспомогательная функция для отображения сообщений
function showMessage(text, type) {
    const messageDiv = document.getElementById('message');
    messageDiv.textContent = text;
    messageDiv.className = type;
    
    // Автоматическое скрытие сообщения через 5 секунд
    if (type === 'success') {
        setTimeout(() => {
            messageDiv.textContent = '';
            messageDiv.className = '';
        }, 5000);
    }
}