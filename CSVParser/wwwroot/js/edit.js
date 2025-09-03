document.addEventListener('DOMContentLoaded', () => {
    const table = document.getElementById('contactsTable');

    const csrfInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const csrfToken = csrfInput ? csrfInput.value : '';

    table.addEventListener('click', function (e) {
        const btn = e.target;
        const row = btn.closest('tr');

        if (!row) return;

        if (btn.classList.contains('btn-edit')) {
            enableEditMode(row);
        }

        if (btn.classList.contains('btn-cancel')) {
            cancelEdit(row);
        }

        if (btn.classList.contains('btn-save')) {
            saveChanges(row, csrfToken);
        }
    });

    function normalizeNumberString(s) {
        if (!s) return '';
        s = s.trim();
        s = s.replace(/\s+/g, '');

        const hasComma = s.indexOf(',') !== -1;
        const hasDot = s.indexOf('.') !== -1;

        if (hasComma && hasDot) {
            s = s.replace(/,/g, '');
        } else if (hasComma && !hasDot) {
            s = s.replace(/,/g, '.');
        }

        s = s.replace(/[^0-9.\-]/g, '');

        const parts = s.split('.');
        if (parts.length > 2) {
            s = parts.shift() + '.' + parts.join('');
        }

        return s;
    }

    function toInputDate(val) {
        if (!val) return '';
        val = val.trim();

        if (/^\d{4}-\d{2}-\d{2}$/.test(val)) return val;

        const parsed = new Date(val);
        if (!isNaN(parsed)) {
            return parsed.toISOString().slice(0, 10);
        }

        const m = val.match(/^(\d{1,2})\.(\d{1,2})\.(\d{4})$/);
        if (m) {
            const dd = m[1].padStart(2, '0'), mm = m[2].padStart(2, '0'), yyyy = m[3];
            return `${yyyy}-${mm}-${dd}`;
        }

        return '';
    }

    function enableEditMode(row) {
        row.querySelectorAll('.cell').forEach(cell => {
            const value = cell.innerText.trim();

            if (cell.classList.contains('Married')) {
                const select = document.createElement('select');
                select.className = 'form-control';
                ['true', 'false'].forEach(v => {
                    const opt = document.createElement('option');
                    opt.value = v;
                    opt.text = v;
                    if (value === v) opt.selected = true;
                    select.appendChild(opt);
                });
                cell.innerHTML = '';
                cell.appendChild(select);
                return;
            }

            let inputType = 'text';
            if (cell.classList.contains('DateOfBirth')) inputType = 'date';
            if (cell.classList.contains('Salary')) inputType = 'number';
            if (cell.classList.contains('Phone')) inputType = 'tel';

            const input = document.createElement('input');
            input.type = inputType;
            input.className = 'form-control';

            if (inputType === 'number') {
                const norm = normalizeNumberString(value);
                if (norm === '' || isNaN(Number(norm))) {
                    input.value = '';
                } else {
                    input.value = Number(norm);
                    input.step = '0.01';
                }
            } else if (inputType === 'date') {
                input.value = toInputDate(value);
            } else {
                input.value = value;
            }

            cell.innerHTML = '';
            cell.appendChild(input);
        });

        toggleButtons(row, true);
    }

    function cancelEdit(row) {
        window.location.reload();
    }

    function validateData(data) {
        const errors = [];

        if (!data.Name || data.Name.trim() === '') {
            errors.push('Name is required.');
        }

        if (!data.Phone || data.Phone.trim() === '') {
            errors.push('Phone is required.');
        }

        if (data.Salary === null || isNaN(data.Salary)) {
            errors.push('Salary is required and must be a number.');
        } else if (data.Salary <= 0) {
            errors.push('Salary must be greater than 0.');
        }

        return errors;
    }

    async function saveChanges(row, csrfToken) {
        const id = row.dataset.id;

        const nameInput = row.querySelector('.Name input');
        const dobInput = row.querySelector('.DateOfBirth input');
        const marriedSelect = row.querySelector('.Married select');
        const phoneInput = row.querySelector('.Phone input');
        const salaryInput = row.querySelector('.Salary input');

        const salaryVal = salaryInput && salaryInput.value !== '' ? normalizeNumberString(salaryInput.value) : null;
        const salaryNumber = salaryVal !== null && salaryVal !== '' ? parseFloat(salaryVal) : null;

        const data = {
            Id: parseInt(id),
            Name: nameInput ? nameInput.value : null,
            DateOfBirth: dobInput && dobInput.value ? dobInput.value : null,
            Married: marriedSelect ? (marriedSelect.value === 'true') : false,
            Phone: phoneInput ? phoneInput.value : null,
            Salary: salaryNumber
        };

        // --- Validate before sending ---
        const validationErrors = validateData(data);
        if (validationErrors.length > 0) {
            alert('Validation failed:\n' + validationErrors.join('\n'));
            return;
        }

        try {
            const response = await fetch('/Home/Update', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-TOKEN': csrfToken
                },
                body: JSON.stringify(data)
            });

            if (!response.ok) {
                const errorText = await response.text();
                alert('Error: ' + errorText);
                return;
            }

            const result = await response.json();

            row.querySelector('.Name').innerText = data.Name ?? '';
            row.querySelector('.DateOfBirth').innerText = data.DateOfBirth ?? '';
            row.querySelector('.Married').innerText = data.Married ? 'true' : 'false';
            row.querySelector('.Phone').innerText = data.Phone ?? '';
            row.querySelector('.Salary').innerText = (data.Salary !== null && data.Salary !== undefined)
                ? Number(data.Salary).toFixed(2)
                : '';

            toggleButtons(row, false);

            alert('Contact successfully updated!');
        } catch (err) {
            alert('Request failed: ' + err.message);
        }
    }

    function toggleButtons(row, isEditing) {
        const editBtn = row.querySelector('.btn-edit');
        const saveBtn = row.querySelector('.btn-save');
        const cancelBtn = row.querySelector('.btn-cancel');

        if (editBtn) editBtn.style.display = isEditing ? 'none' : '';
        if (saveBtn) saveBtn.style.display = isEditing ? '' : 'none';
        if (cancelBtn) cancelBtn.style.display = isEditing ? '' : 'none';
    }
});
