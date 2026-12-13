

const ctx =
    document.getElementById('revenueChart');

new Chart(ctx, {

    type: 'line',

    data: {

        labels: [
            'Jan',
            'Feb',
            'Mar',
            'Apr',
            'May',
            'Jun'
        ],

        datasets: [{

            label: 'Revenue',

            data: [
                120000,
                180000,
                150000,
                220000,
                300000,
                450000
            ],

            borderColor: '#2563EB',

            backgroundColor:
                'rgba(37,99,235,.15)',

            fill: true,

            tension: .4

        }]
    }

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
