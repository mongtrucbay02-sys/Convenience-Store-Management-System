(() => {
    'use strict';

    const menuButton = document.getElementById('sm-menu-toggle');
    const menuContent = document.getElementById('sm-sidebar-content');
    if (menuButton && menuContent) {
        const mobile = window.matchMedia('(max-width: 620px)');
        const setExpanded = expanded => {
            menuContent.hidden = !expanded;
            menuButton.setAttribute('aria-expanded', String(expanded));
            menuButton.textContent = expanded ? 'Đóng menu' : 'Mở menu';
        };
        const syncViewport = () => {
            // Do not leave keyboard focus inside a hidden mobile menu on resize.
            const wasInside = menuContent.contains(document.activeElement);
            setExpanded(!mobile.matches);
            if (mobile.matches && wasInside) menuButton.focus();
        };
        menuButton.hidden = false;
        syncViewport();
        mobile.addEventListener('change', syncViewport);
        menuButton.addEventListener('click', () => setExpanded(menuContent.hidden));
        menuContent.addEventListener('keydown', event => {
            if (event.key === 'Escape' && mobile.matches) {
                setExpanded(false);
                menuButton.focus();
            }
        });
    }

    const normalizePath = path => path.replace(/\/+$/, '').toLowerCase() || '/';
    const currentPath = normalizePath(window.location.pathname);
    document.querySelectorAll('.sidebar nav a[href]').forEach(link => {
        const linkPath = normalizePath(new URL(link.href, window.location.href).pathname);
        const isProductSection = (linkPath === '/products' || linkPath === '/categories')
            && currentPath.startsWith(linkPath + '/');
        if (linkPath === currentPath || isProductSection) {
            link.setAttribute('aria-current', 'page');
            const group = link.closest('details');
            if (group) group.open = true;
        }
    });

    const dialog = document.getElementById('sm-confirm-dialog');
    const dialogMessage = document.getElementById('sm-confirm-message');
    const confirmed = new WeakSet();
    let pending = null;
    document.addEventListener('submit', event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement)) return;
        if (confirmed.delete(form)) return;
        const submitter = event.submitter;
        const message = submitter?.dataset.confirm || form.dataset.confirm;
        if (!message) return;
        if (!dialog || typeof dialog.showModal !== 'function') {
            if (!window.confirm(message)) event.preventDefault();
            return;
        }
        event.preventDefault();
        if (pending) return;
        pending = { form, submitter };
        dialogMessage.textContent = message;
        dialog.returnValue = 'cancel';
        dialog.showModal();
    });
    dialog?.addEventListener('close', () => {
        const action = pending;
        pending = null;
        if (!action) return;
        if (dialog.returnValue === 'confirm' && action.form.isConnected) {
            // Keep native validation, antiforgery and the clicked button's name/value.
            confirmed.add(action.form);
            action.form.requestSubmit(action.submitter?.isConnected ? action.submitter : undefined);
            confirmed.delete(action.form);
        }
        if (action.submitter?.isConnected) action.submitter.focus();
    });
})();
