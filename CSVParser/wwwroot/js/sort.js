document.addEventListener("DOMContentLoaded", () => {
    const table = document.getElementById("contactsTable");
    const headers = table.querySelectorAll("th[data-col]");
    let sortDirection = 1;

    headers.forEach((header, index) => {
        header.style.cursor = "pointer";
        header.addEventListener("click", () => {
            const col = header.getAttribute("data-col");
            sortTable(table, index, col);
            sortDirection *= -1;
        });
    });

    function sortTable(table, colIndex, colName) {
        const tbody = table.querySelector("tbody");
        const rows = Array.from(tbody.querySelectorAll("tr"));

        rows.sort((a, b) => {
            let valA = a.querySelector(`.cell.${colName}`).innerText.trim();
            let valB = b.querySelector(`.cell.${colName}`).innerText.trim();

            if (!isNaN(Date.parse(valA)) && !isNaN(Date.parse(valB))) {
                valA = new Date(valA);
                valB = new Date(valB);
            } else if (!isNaN(valA) && !isNaN(valB)) {
                valA = Number(valA);
                valB = Number(valB);
            }

            if (valA < valB) return -1 * sortDirection;
            if (valA > valB) return 1 * sortDirection;
            return 0;
        });

        tbody.innerHTML = "";
        rows.forEach(r => tbody.appendChild(r));
    }
});
