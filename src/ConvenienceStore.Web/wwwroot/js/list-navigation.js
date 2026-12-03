// Progressive enhancement: only GET filters/paging; business mutations keep their own flows.
(() => {
    const paths = new Set(['/products', '/categories', '/customers', '/nhacungcap', '/nhaphang',
        '/kho', '/invoices', '/returns', '/returns/slips', '/pos',
        '/promotions/promotions', '/nhaphang/lichsuncc']);
    const canonicalPath = path => path.toLowerCase().replace(/\/$/, '').replace(/\/index$/, '');
    const supported = url => url.origin === location.origin &&
        (paths.has(canonicalPath(url.pathname)) || /^\/Kho\/\d+\/TheKho$/i.test(url.pathname) ||
         /^\/Reports\/Reports\/(Revenue|Products|Categories|Cashiers|Inventory|Purchases|GrossProfit|Returns|Customers|Promotions)$/i.test(url.pathname));
    let controller;
    let serial = 0;
    async function navigate(url) {
        if (document.querySelector('.pos-index-page[aria-busy="true"]')) return;
        controller?.abort();
        controller = new AbortController();
        const request = ++serial;
        const main = document.getElementById('main-content');
        if (!main) { location.assign(url); return; }
        main.setAttribute('aria-busy', 'true');
        let status = document.getElementById('list-navigation-status');
        if (!status) {
            status = document.createElement('p');
            status.id = 'list-navigation-status';
            status.setAttribute('role', 'status');
            main.before(status);
        }
        status.className = 'alert alert-info';
        status.textContent = 'Đang cập nhật danh sách…';
        try {
            const response = await fetch(url, { credentials: 'same-origin', signal: controller.signal });
            if (!response.ok || new URL(response.url).pathname !== url.pathname) throw new Error('Unexpected response');
            const page = new DOMParser().parseFromString(await response.text(), 'text/html');
            const content = page.getElementById('main-content');
            if (!content || request !== serial) return;
            main.replaceChildren(...content.childNodes);
            syncReportDates();
            history.pushState({ listNavigation: true }, '', response.url);
            status.textContent = 'Đã cập nhật.';
            status.className = 'visually-hidden';
        } catch (error) {
            if (error.name === 'AbortError' || request !== serial) return;
            status.className = 'alert alert-warning';
            status.textContent = 'Không tải được danh sách. Bạn có thể thử lại hoặc mở trang đầy đủ. ';
            const link = document.createElement('a');
            link.href = url.href;
            link.textContent = 'Mở trang';
            status.append(link);
        } finally {
            if (request === serial) main.removeAttribute('aria-busy');
        }
    }
    document.addEventListener('submit', event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || form.method.toLowerCase() !== 'get' ||
            !form.closest('#main-content')) return;
        const url = new URL(form.action, location.href);
        if (!supported(url)) return;
        event.preventDefault();
        url.search = new URLSearchParams(new FormData(form)).toString();
        navigate(url);
    });
    document.addEventListener('click', event => {
        if (event.defaultPrevented || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        const link = event.target.closest('a[href]');
        if (!link?.closest('#main-content') || link.target || link.hasAttribute('download') || link.hasAttribute('data-full-navigation')) return;
        const url = new URL(link.href, location.href);
        if (!supported(url) || canonicalPath(url.pathname) !== canonicalPath(location.pathname) || url.hash || url.href === location.href) return;
        event.preventDefault();
        navigate(url);
    });
    function syncReportDates() {
        const period = document.getElementById('period');
        if (!period) return;
        ['from', 'to'].forEach(id => {
            const input = document.getElementById(id);
            if (input) input.disabled = period.value !== 'custom';
        });
    }
    document.addEventListener('change', event => {
        if (event.target.id === 'period') syncReportDates();
        if (event.target.matches('[data-auto-submit]')) event.target.form?.requestSubmit();
    });
    window.addEventListener('popstate', () => location.reload());
})();
