document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.getElementById("filter");
    const table = document.getElementById("contactsTable");

    searchInput.addEventListener("keyup", () => {
        const filter = searchInput.value.toLowerCase();
        const rows = table.querySelectorAll("tbody tr");

        rows.forEach(row => {
            const text = row.innerText.toLowerCase();
            row.style.display = text.includes(filter) ? "" : "none";
        });
    });
});