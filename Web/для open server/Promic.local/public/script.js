// Функция delay, которая возвращает промис
function delay(ms) {
    return new Promise(resolve => {
        setTimeout(resolve, ms);
    });
}

// Использование функции delay
document.getElementById('delayButton').addEventListener('click', async function() {
    const output = document.getElementById('output');
    
    output.textContent = 'Задержка началась...';
    
    await delay(2000); // Ждем 2 секунды
    
    output.textContent = 'Задержка завершена! Через 2 секунды.';
    
    // Дополнительный пример с цепочкой промисов
    output.textContent += '\nНачинаем цепочку задержек...';
    
    await delay(1000);
    output.textContent += '\nПрошла 1 секунда';
    
    await delay(1000);
    output.textContent += '\nПрошло еще 1 секунда';
    
    await delay(500);
    output.textContent += '\nИ еще полсекунды';
});