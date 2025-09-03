document.addEventListener('DOMContentLoaded', () => {
    const table = document.getElementById('contactsTable');

    const csrfToken = document.querySelector('input[name="__RequestVerificationToken"]').value;

    table.addEventListener('click', async function (e) {
        const btn = e.target.closest('.btn-delete');
        if (!btn) return;

        if (!confirm("Are you sure you want to delete this contact?")) {
            return;
        }

        try {
            const response = await fetch('/Home/Delete', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-TOKEN': csrfToken
                },
                body: JSON.stringify(parseInt(btn.dataset.id))
            });

            if (!response.ok) {
                const errorText = await response.text();
                alert("Error deleting contact: " + errorText);
                return;
            }

            const row = btn.closest('tr');
            row.remove();

        } catch (error) {
            alert("Request failed: " + error.message);
        }
    });
});
