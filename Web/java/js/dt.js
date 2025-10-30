// Запуск после загрузки DOM
document.addEventListener("DOMContentLoaded", () => {
    const dateTimeContent = document.getElementById("dateTimeContent");
    const calendarContent = document.getElementById("calendarContent");
    const linksContent = document.getElementById("linksContent");
    const changeObjectContent = document.getElementById("changeObjectContent");
    const toggleDateTime = document.getElementById("toggleDateTime");
    const toggleCalendar = document.getElementById("toggleCalendar");
    const toggleLinks = document.getElementById("toggleLinks");
    const toggleChangeObject = document.getElementById("toggleChangeObject");
    const calendarContainer = document.getElementById("calendar");
    const linksCount = document.getElementById("linksCount");
    const changeObject = document.getElementById("changeObject");
    const changeObjectContentBlocks = [];  // Массив для блоков внутри changeObjectContent
    const numberOfBlocks = 5; // Количество блоков внутри changeObjectContent
    let intervalId; // ID интервала для очистки
    //5
    const toggleDynamicElements = document.getElementById("toggleDynamicElements");
    const dynamicElementsContent = document.getElementById("dynamicElementsContent");
    const dynamicContainer = document.getElementById("dynamicContainer");
    //6
    const toggleImageSwap = document.getElementById("toggleImageSwap");
   const imageSwapContent = document.getElementById("imageSwapContent");
   const swapImage1 = document.getElementById("swapImage1");
   const swapImage2 = document.getElementById("swapImage2");
   const swapImage3 = document.getElementById("swapImage3");
    
    //7
     const toggleMenu = document.getElementById("toggleMenu");
     const menuContent = document.getElementById("menuContent");
     const myMenu = document.getElementById("myMenu");
     const message = document.getElementById("message");

     // 8
    const toggleOpacity = document.getElementById("toggleOpacity");
    const opacityContent = document.getElementById("opacityContent");
    const opacityImage = document.getElementById("opacityImage");
    
     // Массивы для месяцев и дней недели
    const months = [
        "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
        "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
    ];
    const daysOfWeek = ["Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"];

    // Функция обновления даты и времени
    function updateDateTime() {
        const now = new Date();

        // Дни недели
        const days = ["Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота"];

        // Формат даты: ДД-ММ-ГГГГ, день недели
        const day = String(now.getDate()).padStart(2, '0');
        const month = String(now.getMonth() + 1).padStart(2, '0');
        const year = now.getFullYear();
        const dayOfWeek = days[now.getDay()];
        document.getElementById("date").textContent = `${day}-${month}-${year}, ${dayOfWeek}`;

        // Формат времени: ЧЧ / ММ / СС
        const hours = String(now.getHours()).padStart(2, '0');
        const minutes = String(now.getMinutes()).padStart(2, '0');
        const seconds = String(now.getSeconds()).padStart(2, '0');
        document.getElementById("time").textContent = `${hours} / ${minutes} / ${seconds}`;
    }

    // Функция генерации календаря
    function generateCalendar() {
        const now = new Date();
        const year = now.getFullYear();
        const month = now.getMonth();
        const today = now.getDate();

        // Очистка календаря
        calendarContainer.innerHTML = "";

        // Заголовок: Название месяца и год
        const calendarTitle = document.createElement("h3");
        calendarTitle.textContent = `${months[month]} ${year}`;
        calendarContainer.appendChild(calendarTitle);

        // Заголовок дней недели
        const calendarGrid = document.createElement("div");
        calendarGrid.className = "calendar-grid";
        daysOfWeek.forEach(day => {
            const dayElement = document.createElement("div");
            dayElement.className = "day-name";
            dayElement.textContent = day;
            calendarGrid.appendChild(dayElement);
        });

        // Первый день месяца и количество дней
        const firstDay = new Date(year, month, 1).getDay();
        const daysInMonth = new Date(year, month + 1, 0).getDate();

        // Сдвиг (если первый день — воскресенье, сдвигаем на 6)
        const startOffset = firstDay === 0 ? 6 : firstDay - 1;

        // Пустые ячейки перед началом месяца
        for (let i = 0; i < startOffset; i++) {
            const emptyCell = document.createElement("div");
            calendarGrid.appendChild(emptyCell);
        }

        // Заполнение календаря днями
        for (let day = 1; day <= daysInMonth; day++) {
            const dayCell = document.createElement("div");
            dayCell.textContent = day;

            // Отмечаем субботы и воскресенья
            const currentDay = new Date(year, month, day).getDay();
            if (currentDay === 0 || currentDay === 6) {
                dayCell.classList.add("weekend");
            }

            // Подсветка сегодняшнего дня
            if (day === today) {
                dayCell.classList.add("today");
            }

            calendarGrid.appendChild(dayCell);
        }

        calendarContainer.appendChild(calendarGrid);
    }

    //3
    // Функция нахождения только изображений в 3ем гармошке
    function findImagesInLinksContent() {
        const linksContentElement = document.getElementById("linksContent");
        if (!linksContentElement) {
            console.error("Element with id 'linksContent' not found.");
            return;
        }
        const images = linksContentElement.getElementsByTagName("img");
        const imagesArray = Array.from(images);
        linksCount.textContent = `Количество изображений в 3ем гармошке: ${imagesArray.length}`;
    }



    // Функция для переключения гармошки
    function togglegarmoshka(element) {
        element.classList.toggle("open");
    }

    //4 2
    // Функция создания и добавления блоков в changeObjectContent
    function createChangeObjectBlocks() {
        for (let i = 0; i < numberOfBlocks; i++) {
            const block = document.createElement("div");
            block.textContent = `Блок ${i + 1}`;
            block.className = "change-object-block"; // Добавляем класс для стилизации
            changeObjectContentBlocks.push(block);
            changeObjectContent.appendChild(block);
        }
    }

    // Функция случайного выбора и удаления блока
    function removeRandomBlock() {
        if (changeObjectContentBlocks.length === 0) {
            clearInterval(intervalId); // Остановить интервал, если блоков больше нет
            return;
        }

        const randomIndex = Math.floor(Math.random() * changeObjectContentBlocks.length);
        const blockToRemove = changeObjectContentBlocks.splice(randomIndex, 1)[0]; // Удаляем блок из массива
        blockToRemove.remove(); // Удаляем блок из DOM
    }

    // Функция запуска интервала и подготовки к удалению
    function startRemovingBlocks() {
        // Создаем блоки, если их еще нет
        if (changeObjectContentBlocks.length === 0) {
            createChangeObjectBlocks();
        }

        // Запускаем интервал
        intervalId = setInterval(removeRandomBlock, 120);
    }

    // Функция остановки интервала
    function stopRemovingBlocks() {
        clearInterval(intervalId);
        // Восстанавливаем все блоки при закрытии гармошки
        while (changeObjectContentBlocks.length > 0) {
            const block = changeObjectContentBlocks.shift();
            block.remove();
        }
    }

    // Назначение событий
    toggleDateTime.addEventListener("click", () => togglegarmoshka(dateTimeContent));
    toggleCalendar.addEventListener("click", () => togglegarmoshka(calendarContent));
    toggleLinks.addEventListener("click", () => {
        togglegarmoshka(linksContent);
        findImagesInLinksContent();
    });
    toggleChangeObject.addEventListener("click", () => {
        togglegarmoshka(changeObjectContent);
        if (changeObjectContent.classList.contains('open')) {
          startRemovingBlocks(); // Запускаем удаление блоков при открытии
        } else {
          stopRemovingBlocks(); // Останавливаем удаление блоков при закрытии
        }
    });

    // Запуск анимации только один раз (через 50 мс)
    //setTimeout(animateChangeObject, 50);  - Убрали эту функцию

    // Инициализация
    setInterval(updateDateTime, 1000);
    updateDateTime();
    generateCalendar();
    // findLinks(); - Убрали вызов, т.к. больше не используется.






    //5 1-0

    // Функция создания динамического элемента
    function createDynamicElement() {
        let paragraphContent = prompt("Введите текст для параграфа:");
        if (!paragraphContent) return; // Прерываем, если нажали ESC

        const paragraph = document.createElement("p");
        paragraph.textContent = paragraphContent;
        paragraph.className = "dynamic-element";
        paragraph.addEventListener("click", removeDynamicElement);

        dynamicContainer.appendChild(paragraph); // Добавляем <p> в <div>
    }


    // Функция удаления динамического элемента
    function removeDynamicElement(event) {
        const elementToRemove = event.target;

        const confirmation = confirm(`Вы действительно хотите удалить этот элемент (${elementToRemove.textContent})?`);
        if (confirmation) {
            elementToRemove.remove();
        }
    }

    // Обработчик для открытия 5й гармошки
    toggleDynamicElements.addEventListener("click", () => {
        togglegarmoshka(dynamicElementsContent);
        if (dynamicElementsContent.classList.contains("open")) {
            createDynamicElement(); // Создаем первый элемент при открытии
        }
    });



    //6
    const imageSources = [
        "images/img1.akspic.ru-minimalizm-art-grafika-atmosfera-mir-7680x4320.jpg", 
        "images/img1.akspic.ru-cifrovoe_iskusstvo-art-derevo-artist-atmosfera-10240x5760.jpg",
        "images/img1.akspic.ru-les-trava-derevo-lesistaya_mestnost-prirodnyj_zapovednik-5472x3648.jpg"
    ];
    let currentImageIndex1 = 0;
    let currentImageIndex2 = 0;
    let currentImageIndex3 = 0;

    function swapImage(img, currentIndex, imageIndexVarName) {
        img.src = imageSources[currentIndex];
        // Обновляем значение индекса
        if(imageIndexVarName === "currentImageIndex1"){
             currentImageIndex1 = (currentImageIndex1 + 1) % imageSources.length;
             return currentImageIndex1;
        } else if (imageIndexVarName === "currentImageIndex2"){
            currentImageIndex2 = (currentImageIndex2 + 1) % imageSources.length;
            return currentImageIndex2;
        } else {
            currentImageIndex3 = (currentImageIndex3 + 1) % imageSources.length;
            return currentImageIndex3
        }


    }

    // Добавляем обработчики на наведение мыши для каждой картинки
    function addHoverListeners() {
        swapImage1.addEventListener('mouseover', function(){
          currentImageIndex1 =  swapImage(swapImage1, currentImageIndex1, "currentImageIndex1");
        });  //  При наведении

        swapImage2.addEventListener('mouseover', function(){
            currentImageIndex2 = swapImage(swapImage2, currentImageIndex2, "currentImageIndex2");
        });

        swapImage3.addEventListener('mouseover',function(){
            currentImageIndex3 = swapImage(swapImage3, currentImageIndex3, "currentImageIndex3");
        });
    }


    toggleImageSwap.addEventListener("click", () => {
        togglegarmoshka(imageSwapContent);
        if (imageSwapContent.classList.contains("open")) {
            addHoverListeners(); // Запускаем обработчики при открытии гармошки
        }
    });



    // 7ая гармошка - Меню
    function hideMenuItem(item, callback) {
        item.style.opacity = 0;  //  Начинаем делать элемент невидимым
        item.addEventListener('transitionend', function() {
            item.style.display = 'none';
            if (callback) {
                callback();  // Вызываем колбэк после завершения анимации и скрытия
            }
        }, {once: true});  // {once: true} - чтобы обработчик сработал только один раз
    }

    function showMessage() {
        message.style.display = 'block';
    }

    function setupMenu() {
        const menuItems = Array.from(myMenu.children); // Преобразуем HTMLCollection в массив

        menuItems.forEach(item => {
            item.addEventListener('click', function() {
                hideMenuItem(item, function() {
                    // После скрытия элемента
                    if (menuItems.every(item => item.style.display === 'none')) {
                        showMessage();
                    }
                });
            });
        });
    }

    toggleMenu.addEventListener("click", () => {
        togglegarmoshka(menuContent);
        if (menuContent.classList.contains("open")) {
            setupMenu(); // Настраиваем меню при открытии гармошки
        }
    });

    
    // Обработчик для открытия 8й гармошки и обработки наведения мыши
    toggleOpacity.addEventListener("click", () => {
        togglegarmoshka(opacityContent);
        if (opacityContent.classList.contains("open")) {
            opacityImage.addEventListener("mouseover", () => {
                opacityImage.style.opacity = "0.3"; // Делаем изображение полупрозрачным
            });

            opacityImage.addEventListener("mouseout", () => {
                opacityImage.style.opacity = "1"; // Возвращаем изображение к полной непрозрачности
            });
        }
    });
});

