document.addEventListener('DOMContentLoaded', function() {
    // Обновляем отображаемое значение роста при изменении ползунка
    const heightSlider = document.getElementById('height');
    const heightValue = document.getElementById('heightValue');
    
    heightSlider.addEventListener('input', function() {
        heightValue.textContent = this.value;
    });
    
    // Обработчик нажатия кнопки
    const calculateBtn = document.getElementById('calculateBtn');
    const resultDiv = document.getElementById('result');
    
    calculateBtn.addEventListener('click', function() {
        // Получаем выбранные значения
        const sex = document.querySelector('input[name="sex"]:checked').value;
        const height = heightSlider.value;
        
        // Создаем объект FormData для отправки данных
        const formData = new FormData();
        formData.append('sex', sex);
        formData.append('height', height);
        
        // Отправляем AJAX-запрос
        const xhr = new XMLHttpRequest();
        xhr.open('POST', 'a3.php', true);
        
        xhr.onload = function() {
            if (xhr.status === 200) {
                // Успешный ответ
                resultDiv.textContent = xhr.responseText;
                resultDiv.className = 'success';
            } else {
                // Ошибка
                resultDiv.textContent = 'Произошла ошибка: ' + xhr.statusText;
                resultDiv.className = 'error';
            }
        };
        
        xhr.onerror = function() {
            resultDiv.textContent = 'Произошла ошибка при отправке запроса';
            resultDiv.className = 'error';
        };
        
        xhr.send(formData);
    });
});