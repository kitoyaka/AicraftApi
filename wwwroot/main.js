const fileInput = document.getElementById('fileInput');
const dropZone = document.getElementById('dropZone');
const previewContainer = document.getElementById('previewContainer');
const previewImg = document.getElementById('imagePreview');

fileInput.onchange = (e) => {
    const [file] = fileInput.files;
    if (file) {
        
        previewImg.src = URL.createObjectURL(file);
        
        
        dropZone.style.display = 'none';
        previewContainer.style.display = 'block';
    }
};


document.getElementById('analyzeBtn').onclick = async () => {
    const btn = document.getElementById('analyzeBtn');
    const file = fileInput.files[0];
    
    if (!file) {
        alert("Будь ласка, спочатку виберіть файл");
        return;
    }

    
    const originalContent = btn.innerHTML;
    btn.innerHTML = '<i class="bi bi-hourglass-split"></i> Йде аналіз...';
    btn.disabled = true;
    btn.style.opacity = '0.7';

    const formData = new FormData();
    formData.append('file', file);

    try {
        // ВІДПРАВКА НА СЕРВЕР
        const response = await fetch('http://localhost:5296/api/Detection/upload', {
            method: 'POST',
            body: formData
        });

        if (!response.ok) throw new Error(`Помилка сервера: ${response.status}`);

        const data = await response.json();
        
      
        const resultBlock = document.getElementById('resultBlock');
        if (resultBlock) {
            resultBlock.style.display = 'block';
            document.getElementById('resName').innerText = data.details.displayName;
            document.getElementById('resManuf').innerText = data.details.manufacturer || 'Невідомо';
            document.getElementById('resSpeed').innerText = data.details.maxSpeed || 'Невідомо';
            document.getElementById('resDesc').innerText = data.details.description;
        }

        btn.innerHTML = '<i class="bi bi-check-lg"></i> Готово';
        btn.style.background = '#22c55e';

    } catch (error) {
        console.error("Помилка при аналізі:", error);
        alert("Помилка: " + error.message);
        
      
        btn.innerHTML = originalContent;
        btn.disabled = false;
        btn.style.opacity = '1';
    }
};
    
function openAuthorModal() {
    console.log("Відкриваю вікно автора");
    const modal = document.getElementById('authorModal');
    if (modal) modal.style.display = 'flex';
}

function closeAuthorModal() {
    console.log("Закриваю вікно автора");
    const modal = document.getElementById('authorModal');
    if (modal) modal.style.display = 'none';
}

// Закриття модалки при кліку на темне тло навколо неї
window.onclick = function(event) {
    const modal = document.getElementById('authorModal');
    if (event.target === modal) {
        closeAuthorModal();
    }
}