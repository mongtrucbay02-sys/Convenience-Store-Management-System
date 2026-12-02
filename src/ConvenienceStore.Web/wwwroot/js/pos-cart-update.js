// Keep server-side validation/pricing and antiforgery; update the POS without navigation.
(() => {
    const el = (tag, className, text) => {
        const node = document.createElement(tag);
        node.className = className || '';
        if (text !== undefined) node.textContent = text;
        return node;
    };
    function renderCart(root, cart) {
        if (!Array.isArray(cart.items) || !Number.isInteger(cart.totalQuantity)) throw new Error('Invalid cart');
        const old = root.querySelector('[data-pos-cart]');
        const token = old.querySelector('input[name="__RequestVerificationToken"]')?.value;
        const cancel = old.querySelector('form[action$="/Cancel"]')?.cloneNode(true);
        if (!token || !cancel) throw new Error('Missing cart controls');
        const panel = el('section', 'pos-panel');
        panel.dataset.posCart = '';
        panel.dataset.quantity = cart.totalQuantity;
        panel.append(el('h2', '', '2. Giỏ hàng'));
        if (cart.message) {
            const message = el('p', cart.success ? 'alert alert-success' : 'alert alert-warning', cart.message);
            message.setAttribute('role', 'status'); panel.append(message);
        }
        if (!cart.items.length) panel.append(el('p', 'text-muted', 'Chưa có sản phẩm trong giỏ.'));
        if (cart.promotionsChanged) panel.append(el('p', 'text-success', 'Khuyến mãi đã được tính lại. Vui lòng kiểm tra tổng tiền.'));
        panel.append(el('p', 'text-muted small', 'Khuyến mãi tự động áp dụng theo sản phẩm. Chương trình dành cho thành viên cần gắn khách hàng qua POS-03.'));
        const field = (name, value, type = 'hidden') => {
            const input = el('input'); input.name = name; input.type = type; input.value = value; return input;
        };
        for (const item of cart.items) {
            const row = el('div', 'pos-cart-row');
            const details = el('div'); details.append(el('strong', '', item.name));
            if (item.hasDiscount) details.append(el('div', 'text-success', `${item.promotionName} · Giảm ${item.discountText}`));
            details.append(el('div', 'text-muted small', `Đơn giá: ${item.unitPriceText} × ${item.quantity}`), el('div', 'fw-semibold', `Thành tiền: ${item.totalText}`));
            const actions = el('div', 'pos-actions');
            const control = (action, text, quantity, editable, label) => {
                const form = el('form', editable ? 'd-flex gap-1 align-items-center' : '');
                form.method = 'post'; form.action = `/Pos/${action}`;
                form.append(field('__RequestVerificationToken', token), field('productId', item.productId));
                if (quantity !== null) {
                    const input = field('quantity', quantity, editable ? 'number' : 'hidden');
                    if (editable) { input.min = '0'; input.step = '1'; input.required = true; input.className = 'form-control form-control-sm pos-qty'; input.setAttribute('aria-label', `Số lượng ${item.name}`); }
                    form.append(input);
                }
                const button = el('button', action === 'Remove' ? 'btn btn-outline-danger btn-sm' : 'btn btn-outline-secondary btn-sm', text);
                button.type = 'submit'; button.setAttribute('aria-label', label); form.append(button); actions.append(form);
            };
            control('Update', '−', item.quantity - 1, false, `Giảm số lượng ${item.name}`);
            control('Update', 'Sửa', item.quantity, true, `Sửa số lượng ${item.name}`);
            control('Update', '+', item.quantity + 1, false, `Tăng số lượng ${item.name}`);
            control('Remove', 'Xóa', null, false, `Xóa ${item.name} khỏi giỏ`);
            row.append(details, actions); panel.append(row);
        }
        const totals = el('div', 'pos-total');
        const totalRow = (label, value, extra = '') => { const row = el('div', `pos-total-row ${extra}`); row.append(el('span', '', label), el('strong', '', value)); totals.append(row); };
        totalRow('Tạm tính:', cart.subtotalText);
        if (cart.hasDiscount) totalRow('Giảm giá:', cart.discountText);
        totals.append(el('hr')); totalRow('Tổng phải trả:', cart.totalText, 'pos-grand-total'); panel.append(totals);
        const checkout = el('div', 'pos-flow-actions');
        const next = el(cart.items.length ? 'a' : 'button', 'pos-flow-primary', cart.items.length ? 'Tiếp tục thanh toán →' : 'Thêm sản phẩm để thanh toán');
        if (cart.items.length) next.href = '/Pos/Checkout'; else { next.type = 'button'; next.disabled = true; }
        checkout.append(next, el('p', 'text-muted small text-center mb-0', 'Kiểm tra giỏ hàng trước khi chuyển sang bước chọn phương thức thanh toán.'));
        cancel.querySelector('button').disabled = cart.items.length === 0;
        panel.append(checkout, cancel); old.replaceWith(panel);
        root.querySelector('.pos-cart-badge').textContent = `Giỏ hàng: ${cart.totalQuantity} sản phẩm`;
    }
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
                renderCart(root, await response.json());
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
