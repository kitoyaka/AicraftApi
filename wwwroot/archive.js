document.addEventListener('DOMContentLoaded', async () => {
    const grid = document.getElementById('archiveGrid');
    console.log("Архів: Починаю завантаження...");

    try {
        const response = await fetch('http://localhost:5296/api/Detection/all');
        
        if (!response.ok) throw new Error(`Помилка сервера: ${response.status}`);
        
        const aircrafts = await response.json();
        console.log("Отримано з бази:", aircrafts); 

        if (aircrafts.length === 0) {
            grid.innerHTML = '<p class="subtitle">Архів порожній. Додайте дані в SQL Server.</p>';
            return;
        }

        grid.innerHTML = ''; 

        aircrafts.forEach(plane => {
         
            const dName = plane.displayName || plane.DisplayName || "Невідомо";
            const dManuf = plane.manufacturer || plane.Manufacturer || "Н/Д";
            const dSpeed = plane.maxSpeed || plane.MaxSpeed || "Н/Д";
            const dDesc = plane.description || plane.Description || "Опис відсутній";
            const dClass = plane.className || plane.ClassName || "Unknown";

            const card = document.createElement('div');
            card.className = 'aircraft-card';
            card.innerHTML = `
                <div class="card-accent"></div>
                <div class="card-content">
                    <div class="card-header">
                        <h3>${dName}</h3>
                        <span class="class-tag">${dClass}</span>
                    </div>
                    <div class="card-body">
                        <p><strong>Виробник:</strong> ${dManuf}</p>
                        <p><strong>Швидкість:</strong> ${dSpeed}</p>
                        <div class="card-divider"></div>
                        <p class="card-desc">${dDesc}</p>
                    </div>
                </div>
            `;
            grid.appendChild(card);
        });
        console.log("Архів: Картки успішно створені.");

    } catch (error) {
        console.error("Помилка архіву:", error);
        grid.innerHTML = `<div class="error-msg" style="color: #ef4444; padding: 20px;">
            <i class="bi bi-exclamation-triangle"></i> Помилка: ${error.message}
        </div>`;
    }
});