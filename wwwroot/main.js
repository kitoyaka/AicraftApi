const fileInput = document.getElementById('fileInput');
const dropZone = document.getElementById('dropZone');
const previewContainer = document.getElementById('previewContainer');
const previewImg = document.getElementById('imagePreview');

fileInput.onchange = (e) => {
    const [file] = fileInput.files;
    if (file) {
        // Створюємо URL для картинки
        previewImg.src = URL.createObjectURL(file);
        
        // Міняємо видимість блоків
        dropZone.style.display = 'none';
        previewContainer.style.display = 'block';
    }
};

// Функція для кнопки аналізу
document.getElementById('analyzeBtn').onclick = async () => {
    const btn = document.getElementById('analyzeBtn');
    btn.innerHTML = '<i class="bi bi-hourglass-split"></i> Йде аналіз...';
    btn.style.opacity = '0.7';
    
    // Тут ми пізніше зробимо реальний fetch до C#
    console.log("Відправка на сервер...");
};

function openAuthorModal() {
    document.getElementById('authorModal').style.display = 'flex';
}

function closeAuthorModal() {
    document.getElementById('authorModal').style.display = 'none';
}

// Закриття при кліку поза вікном
window.onclick = function(event) {
    const modal = document.getElementById('authorModal');
    if (event.target == modal) {
        closeAuthorModal();
    }
}