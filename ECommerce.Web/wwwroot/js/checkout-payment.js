/* ============================================================
   RAZORPAY CHECKOUT
   Handles gateway UI and server-side payment verification.
   Never treats a browser callback alone as payment confirmation.
   ============================================================ */

document.addEventListener("DOMContentLoaded", () => {
    const button = document.getElementById("payNowButton");
    const form = document.getElementById("paymentVerificationForm");
    const message = document.getElementById("paymentMessage");

    if (!button || !form) return;

    let processing = false;

    function showError(text) {
        if (!message) return;
        message.textContent = text;
        message.classList.remove("d-none");
    }

    button.addEventListener("click", () => {
        if (processing) return;

        if (typeof Razorpay === "undefined") {
            showError(button.dataset.paymentFailed);
            return;
        }

        processing = true;
        button.disabled = true;

        const options = {
            key: button.dataset.keyId,
            amount: Number(button.dataset.amount),
            currency: button.dataset.currency,
            order_id: button.dataset.gatewayOrderId,
            handler: async function (response) {
                try {
                    const data = new FormData(form);
                    data.append("gatewayOrderId", response.razorpay_order_id);
                    data.append("gatewayPaymentId", response.razorpay_payment_id);
                    data.append("signature", response.razorpay_signature);

                    const result = await fetch(form.action, {
                        method: "POST",
                        body: data,
                        credentials: "same-origin",
                        headers: { "Accept": "application/json" }
                    });

                    if (!result.ok)
                        throw new Error("PaymentVerificationFailed");

                    const payload = await result.json();

                    if (!payload.success || !payload.redirectUrl)
                        throw new Error("PaymentVerificationFailed");

                    window.location.assign(payload.redirectUrl);
                } catch {
                    showError(button.dataset.verificationFailed);
                    processing = false;
                    button.disabled = false;
                }
            },
            modal: {
                ondismiss: function () {
                    processing = false;
                    button.disabled = false;
                }
            }
        };

        try {
            const checkout = new Razorpay(options);

            checkout.on("payment.failed", function () {
                showError(button.dataset.paymentFailed);
                processing = false;
                button.disabled = false;
            });

            checkout.open();
        } catch {
            showError(button.dataset.paymentFailed);
            processing = false;
            button.disabled = false;
        }
    });
});