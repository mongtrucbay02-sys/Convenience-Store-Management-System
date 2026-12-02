// Keep server-side validation/pricing and antiforgery; update the POS without navigation.
(() => {
    let pending = false;
    document.addEventListener('submit', async event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.closest('.pos-index-page')) return;
        const action = new URL(form.action, location.href);
        if (form.method.toLowerCase() !== 'post' || action.origin !== location.origin ||
            !(/^\/Pos\/(Add|Update|Remove|Hold|Recall)$/i.test(action.pathname) ||
              /^\/Customers\/Attach$/i.test(action.pathname))) return;
        event.preventDefault();
        if (pending || document.getElementById('main-content')?.getAttribute('aria-busy') === 'true') return;
        pending = true;
        let completed = false;
        const cartOnly = /^\/Pos\/(Add|Update|Remove)$/i.test(action.pathname);
        const root = form.closest('.pos-index-page');
        const data = new FormData(form);
        const controls = [...root.querySelectorAll('button, input, select')].filter(el => !el.disabled);
        const notice = document.createElement('p');
        notice.setAttribute('role', 'status');
        notice.className = 'alert alert-info';
        notice.textContent = 'Đang cập nhật giỏ hàng…';
        root.prepend(notice);
        root.setAttribute('aria-busy', 'true');
        controls.forEach(el => { el.disabled = true; });
        try {
            const response = await fetch(action, {
                method: 'POST', body: data, credentials: 'same-origin',
                headers: cartOnly ? { 'X-Pos-Cart': '1' } : {}
            });
            if (!response.ok || (!cartOnly && new URL(response.url).pathname.toLowerCase() !== '/pos'))
                throw new Error('Unexpected response');
            if (cartOnly) {
                const page = new DOMParser().parseFromString(await response.text(), 'text/html');
                const cart = page.querySelector('[data-pos-cart]');
                if (!cart) throw new Error('Missing cart');
                root.querySelector('[data-pos-cart]').replaceWith(cart);
                root.querySelector('.pos-cart-badge').textContent = `Giỏ hàng: ${cart.dataset.quantity} sản phẩm`;
            } else {
                const page = new DOMParser().parseFromString(await response.text(), 'text/html');
                const updated = page.querySelector('.pos-index-page');
                if (!updated) throw new Error('Missing cart');
                root.replaceWith(updated);
            }
            completed = true;
        } catch {
            notice.className = 'alert alert-warning';
            notice.textContent = 'Chưa xác nhận được kết quả. Tải lại trang để kiểm tra giỏ trước khi thao tác tiếp.';
            const reload = document.createElement('a');
            reload.href = '/Pos';
            reload.setAttribute('data-full-navigation', '');
            reload.className = 'btn btn-outline-primary ms-2';
            reload.textContent = 'Kiểm tra giỏ hàng';
            notice.append(reload);
            // Do not retry a mutation automatically after a lost response.
        } finally {
            // A connected old root means the response was not confirmed. Keep writes locked
            // until the cashier reloads through the recovery link; never risk a duplicate add.
            if (completed) {
                controls.forEach(el => { el.disabled = false; });
                const hold = root.querySelector('.pos-hold-form button');
                if (cartOnly && hold) hold.disabled = Number(root.querySelector('[data-pos-cart]').dataset.quantity) === 0 || Number(hold.dataset.heldCount) >= 5;
                root.removeAttribute('aria-busy');
                notice.remove();
                pending = false;
            }
        }
    });
})();
