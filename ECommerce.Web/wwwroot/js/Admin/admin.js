
/* ==========================================
   ADMIN DASHBOARD - REVENUE CHART
========================================== */

document.addEventListener("DOMContentLoaded", function () {

    const ctx = document.getElementById("revenueChart");

    if (!ctx || typeof Chart === "undefined") {
        return;
    }

    new Chart(ctx, {
        type: "line",

        data: {
            labels: [
                "Jan", "Feb", "Mar",
                "Apr", "May", "Jun"
            ],

            datasets: [{
                label: "Revenue",

                data: [
                    120000, 180000, 150000,
                    220000, 300000, 450000
                ],

                borderColor: "#2563EB",
                backgroundColor: "rgba(37,99,235,.15)",
                fill: true,
                tension: 0.4
            }]
        }
    });

});

/* =====================================
   PRODUCT SEARCH
===================================== */

document.addEventListener("DOMContentLoaded", function () {

    const searchInput =
        document.getElementById("productSearch");

    if (!searchInput)
        return;

    searchInput.addEventListener("keyup", function () {

        const term =
            this.value.toLowerCase();

        const rows =
            document.querySelectorAll(
                "tbody tr");

        rows.forEach(row => {

            const text =
                row.innerText.toLowerCase();

            row.style.display =
                text.includes(term)
                    ? ""
                    : "none";

        });

    });

});


/* =====================================
   ORDER STATUS REASON
===================================== */

document.addEventListener("DOMContentLoaded", function () {
    const status = document.getElementById("status");
    const reason = document.getElementById("reasonContainer");

    if (!status || !reason) {
        return;
    }

    const toggle = () => {
        const value = status.value;

        reason.style.display =
            value === "Delayed" || value === "Cancelled"
                ? "block"
                : "none";
    };

    status.addEventListener("change", toggle);

    toggle();
});


/* ==========================================
   ADMIN SIDEBAR
   Desktop: Expanded / Collapsed
   Mobile: Slide-over navigation
========================================== */

document.addEventListener("DOMContentLoaded", function () {

    "use strict";

    const wrapper = document.querySelector(".admin-wrapper");
    const sidebar = document.getElementById("adminSidebar");
    const toggle = document.getElementById("adminSidebarToggle");
    const backdrop = document.getElementById("adminBackdrop");

    if (!wrapper || !sidebar || !toggle || !backdrop) {
        return;
    }

    const mobileQuery = window.matchMedia("(max-width: 767.98px)");

    let drawerOpen = false;

    /* ==========================================
       DEVICE DETECTION
    ========================================== */

    function isMobile() {
        return mobileQuery.matches;
    }

    /* ==========================================
       ACCESSIBILITY STATE
    ========================================== */

    function updateAccessibility() {

        const expanded = isMobile()
            ? drawerOpen
            : !wrapper.classList.contains("sidebar-collapsed");

        toggle.setAttribute("aria-expanded", String(expanded));

        sidebar.inert = isMobile() && !drawerOpen;
    }

    /* ==========================================
       MOBILE DRAWER OPEN
    ========================================== */

    function openDrawer() {

        if (!isMobile()) return;

        drawerOpen = true;

        wrapper.classList.add("sidebar-mobile-open");

        document.body.classList.add("admin-drawer-open");

        backdrop.hidden = false;

        toggle.setAttribute("aria-label", "Close navigation");

        updateAccessibility();

        const firstLink = sidebar.querySelector("a[href]");

        firstLink?.focus();
    }

    /* ==========================================
       MOBILE DRAWER CLOSE
    ========================================== */

    function closeDrawer(restoreFocus = true) {

        drawerOpen = false;

        wrapper.classList.remove("sidebar-mobile-open");

        document.body.classList.remove("admin-drawer-open");

        backdrop.hidden = true;

        // Move focus outside before making sidebar inert.
        if (restoreFocus && isMobile()) {
            toggle.focus();
        }

        toggle.setAttribute("aria-label", "Toggle navigation");

        updateAccessibility();
    }

    /* ==========================================
       DESKTOP COLLAPSE
    ========================================== */

    function toggleDesktop() {

        wrapper.classList.toggle("sidebar-collapsed");

        updateAccessibility();
    }

    /* ==========================================
       MAIN TOGGLE
    ========================================== */

    toggle.addEventListener("click", function () {

        if (isMobile()) {

            if (drawerOpen) {
                closeDrawer();
            } else {
                openDrawer();
            }

        } else {

            toggleDesktop();

        }

    });

    /* ==========================================
       CLOSE ON BACKDROP
    ========================================== */

    backdrop.addEventListener("click", function () {
        closeDrawer();
    });

    /* ==========================================
       CLOSE ON NAVIGATION
    ========================================== */

    sidebar.querySelectorAll("a[href]").forEach(function (link) {

        link.addEventListener("click", function () {

            if (isMobile()) {
                closeDrawer(false);
            }

        });

    });

    /* ==========================================
       KEYBOARD SUPPORT
    ========================================== */

    document.addEventListener("keydown", function (event) {

        if (!isMobile() || !drawerOpen) {
            return;
        }

        if (event.key === "Escape") {

            event.preventDefault();

            closeDrawer();

            return;
        }

        // Keep keyboard focus within the open drawer.
        if (event.key !== "Tab") {
            return;
        }

        const focusable = Array.from(
            sidebar.querySelectorAll(
                'a[href], button:not([disabled]), input:not([disabled])'
            )
        ).filter(element => element.getClientRects().length > 0);

        if (!focusable.length) {
            return;
        }

        const first = focusable[0];
        const last = focusable[focusable.length - 1];

        if (event.shiftKey && document.activeElement === first) {

            event.preventDefault();

            last.focus();

        } else if (!event.shiftKey && document.activeElement === last) {

            event.preventDefault();

            first.focus();

        }

    });

    /* ==========================================
       HANDLE SCREEN RESIZING
    ========================================== */

    function syncLayout() {

        closeDrawer(false);

        updateAccessibility();
    }

    mobileQuery.addEventListener("change", syncLayout);

    /* ==========================================
       INITIAL STATE
    ========================================== */

    syncLayout();

}); 