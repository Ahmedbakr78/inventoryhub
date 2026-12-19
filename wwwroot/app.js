// InventoryHub front-end: talks JSON with the back-end API.
(() => {
    const API = '/api/products';
    const state = { page: 1, pageSize: 5, total: 0, search: '' };

    const $ = (id) => document.getElementById(id);
    const tbody = $('products');
    const errorBox = $('error');

    function showError(message) {
        errorBox.textContent = message;
        errorBox.classList.toggle('hidden', !message);
    }

    function debounce(fn, ms) {
        let timer;
        return (...args) => {
            clearTimeout(timer);
            timer = setTimeout(() => fn(...args), ms);
        };
    }

    async function request(url, options) {
        const res = await fetch(url, options);
        let body = null;
        try {
            body = await res.json();
        } catch {
            throw new Error(`Server returned ${res.status} without JSON.`);
        }
        if (!res.ok || body.success === false) {
            throw new Error(body.error || `Request failed (${res.status}).`);
        }
        return body;
    }

    async function load() {
        const params = new URLSearchParams({ page: state.page, pageSize: state.pageSize });
        if (state.search) params.set('search', state.search);
        try {
            const body = await request(`${API}?${params}`);
            state.total = body.total ?? 0;
            render(body.data ?? []);
            showError('');
        } catch (err) {
            showError(err.message);
        }
    }

    function render(items) {
        tbody.innerHTML = '';
        for (const p of items) {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td>${p.id}</td>
                <td>${escapeHtml(p.name)}</td>
                <td>${escapeHtml(p.category)}</td>
                <td>$${Number(p.price).toFixed(2)}</td>
                <td>${p.stock}</td>
                <td>
                    <button data-edit="${p.id}" type="button">Edit</button>
                    <button data-delete="${p.id}" type="button" class="danger">Delete</button>
                </td>`;
            tbody.appendChild(tr);
        }
        const pages = Math.max(1, Math.ceil(state.total / state.pageSize));
        $('page-info').textContent = `Page ${state.page} of ${pages} · ${state.total} products`;
        $('prev').disabled = state.page <= 1;
        $('next').disabled = state.page >= pages;
    }

    function escapeHtml(s) {
        const div = document.createElement('div');
        div.textContent = s ?? '';
        return div.innerHTML;
    }

    // Edit/delete buttons are delegated from the table.
    tbody.addEventListener('click', async (e) => {
        const editId = e.target.dataset?.edit;
        const deleteId = e.target.dataset?.delete;
        if (editId) {
            const body = await request(`${API}/${editId}`);
            const p = body.data;
            $('product-id').value = p.id;
            $('name').value = p.name;
            $('category').value = p.category;
            $('price').value = p.price;
            $('stock').value = p.stock;
            $('form-title').textContent = `Edit product #${p.id}`;
            $('cancel-edit').classList.remove('hidden');
            window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' });
        }
        if (deleteId) {
            if (!confirm(`Delete product ${deleteId}?`)) return;
            try {
                await request(`${API}/${deleteId}`, { method: 'DELETE' });
                await load();
            } catch (err) {
                showError(err.message);
            }
        }
    });

    $('product-form').addEventListener('submit', async (e) => {
        e.preventDefault();
        const id = $('product-id').value;
        const payload = {
            name: $('name').value,
            category: $('category').value,
            price: Number($('price').value),
            stock: Number($('stock').value),
        };
        try {
            await request(id ? `${API}/${id}` : API, {
                method: id ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload),
            });
            resetForm();
            await load();
        } catch (err) {
            showError(err.message);
        }
    });

    function resetForm() {
        $('product-form').reset();
        $('product-id').value = '';
        $('category').value = 'General';
        $('form-title').textContent = 'Add product';
        $('cancel-edit').classList.add('hidden');
    }

    $('cancel-edit').addEventListener('click', resetForm);
    $('search').addEventListener('input', debounce((e) => {
        state.search = e.target.value;
        state.page = 1;
        load();
    }, 300));
    $('refresh').addEventListener('click', load);
    $('prev').addEventListener('click', () => { if (state.page > 1) { state.page--; load(); } });
    $('next').addEventListener('click', () => { state.page++; load(); });

    document.addEventListener('DOMContentLoaded', () => {
        $('status').textContent = 'Connected';
        load();
    });
    // The script is loaded at the end of the body, so run now too.
    $('status').textContent = 'Connected';
    load();
})();
