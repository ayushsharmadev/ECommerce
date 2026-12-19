/* ==========================================
   PAYMENT RECEIPT - PRINT / SAVE AS PDF
========================================== */
document.addEventListener("DOMContentLoaded", function () {
    const button = document.getElementById("printReceiptButton");
    if (!button) return;
    button.addEventListener("click", function () {
        window.print();
    });
});