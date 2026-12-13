// Handles wishlist add/remove via AJAX without page refresh

document.addEventListener('submit', async (e) => {
    const form = e.target.closest('.wishlist-ajax-form');
    if (!form) return;
    e.preventDefault();

    const btn = form.querySelector('button[type="submit"]');
    const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value;
    const productId = form.dataset.productId;
    const isWishlisted = form.dataset.wishlisted === 'true';

    btn.disabled = true;
    try {
        const res = await fetch('/Wishlist/Toggle', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': token,
                'X-Requested-With': 'XMLHttpRequest'
            },
            body: `productId=${encodeURIComponent(productId)}&isWishlisted=${isWishlisted}`
        });

        if (res.redirected) {
            window.location.href = res.url; // Redirects guests to Login
            return;
        }

        if (res.ok) {
            const data = await res.json();

            form.dataset.wishlisted = data.isWishlisted;

            btn.classList.toggle('active', data.isWishlisted);

            if (btn.classList.contains('btn-lg')) {

                if (data.isWishlisted) {
                    btn.classList.remove('btn-outline-danger');
                    btn.classList.add('btn-danger');
                    btn.innerHTML = '❤ Remove From Wishlist';
                } else {
                    btn.classList.remove('btn-danger');
                    btn.classList.add('btn-outline-danger');
                    btn.innerHTML = '❤ Add To Wishlist';
                }
            }
        }
    } finally {
        btn.disabled = false;
    }
});