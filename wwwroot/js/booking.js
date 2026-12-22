/* ============================================================
   booking.js
   Handles: live price calc, date validation, payment method
   toggling, card input formatting, submit guards.
   Used by: Views/Rental/Booking.cshtml, Views/Rental/Checkout.cshtml
   ============================================================ */

(function () {
    'use strict';

    /* --------------------------------------------------------
       1. LIVE PRICE CALCULATOR (Booking page)
       Reads #StartDate, #EndDate and the data attributes set
       on the form by RentalViewModel.
       -------------------------------------------------------- */
    function initPriceCalculator() {
        const startEl = document.getElementById('StartDate');
        const endEl = document.getElementById('EndDate');
        if (!startEl || !endEl) return;

        const daysEl = document.getElementById('days');
        const subEl = document.getElementById('subtotal');
        const totalEl = document.getElementById('total');
        const dailyRate = parseFloat(startEl.dataset.dailyRate || window.dailyRate || 0);
        const deposit = parseFloat(startEl.dataset.deposit || window.securityDeposit || 0);

        function recalc() {
            const start = new Date(startEl.value);
            const end = new Date(endEl.value);
            if (isNaN(start) || isNaN(end) || end < start) {
                if (daysEl) daysEl.textContent = '0';
                if (subEl) subEl.textContent = '$0.00';
                if (totalEl) totalEl.textContent = '$0.00';
                return;
            }
            const days = Math.max(1, Math.ceil((end - start) / 86400000) + 1);
            const sub = dailyRate * days;
            const total = sub + deposit;

            if (daysEl) daysEl.textContent = days;
            if (subEl) subEl.textContent = '$' + sub.toFixed(2);
            if (totalEl) totalEl.textContent = '$' + total.toFixed(2);
        }

        startEl.addEventListener('change', recalc);
        endEl.addEventListener('change', recalc);

        // Enforce min dates
        const today = new Date().toISOString().split('T')[0];
        if (!startEl.min) startEl.min = today;
        if (!endEl.min) endEl.min = today;

        startEl.addEventListener('change', () => {
            if (startEl.value) endEl.min = startEl.value;
            if (endEl.value && endEl.value < startEl.value) endEl.value = startEl.value;
            recalc();
        });

        recalc();
    }

    /* --------------------------------------------------------
       2. DATE VALIDATION (submit guard)
       Prevents submitting a rental with invalid dates.
       -------------------------------------------------------- */
    function initDateValidation() {
        const form = document.querySelector('form[data-validate-dates]');
        if (!form) return;

        form.addEventListener('submit', function (e) {
            const startEl = form.querySelector('#StartDate');
            const endEl = form.querySelector('#EndDate');
            if (!startEl || !endEl) return;

            const start = new Date(startEl.value);
            const end = new Date(endEl.value);
            const today = new Date();
            today.setHours(0, 0, 0, 0);

            let err = null;
            if (isNaN(start) || isNaN(end)) err = 'Please select both start and end dates.';
            else if (start < today) err = 'Start date cannot be in the past.';
            else if (end < start) err = 'End date must be on or after the start date.';

            if (err) {
                e.preventDefault();
                showAlert(err, 'danger');
                return;
            }
        });
    }

    /* --------------------------------------------------------
       3. PAYMENT METHOD TOGGLE (Checkout page)
       Shows the correct field group for the selected method.
       -------------------------------------------------------- */
    function initPaymentToggle() {
        const radios = document.querySelectorAll('input[name="PaymentMethod"]');
        if (!radios.length) return;

        const groups = {
            Card: document.getElementById('cardFields'),
            UPI: document.getElementById('upiFields'),
            PayPal: document.getElementById('paypalFields'),
            Cash: document.getElementById('cashFields')
        };

        function show(method) {
            Object.entries(groups).forEach(([key, el]) => {
                if (el) el.style.display = (key === method) ? 'block' : 'none';
            });

            // Toggle required attributes on card fields
            const cardInputs = document.querySelectorAll(
                '#cardFields input'
            );
            cardInputs.forEach(inp => {
                if (method === 'Card') inp.setAttribute('required', 'required');
                else inp.removeAttribute('required');
            });
        }

        radios.forEach(r => {
            r.addEventListener('change', () => show(r.value));
            if (r.checked) show(r.value);
        });

        const checked = document.querySelector('input[name="PaymentMethod"]:checked');
        show(checked ? checked.value : 'Card');
    }

    /* --------------------------------------------------------
       4. CARD NUMBER FORMATTING + VALIDATION
       Groups digits in 4s, restricts input, Luhn check on submit.
       -------------------------------------------------------- */
    function initCardFormatting() {
        const cardInput = document.getElementById('CardNumber');
        if (!cardInput) return;

        cardInput.addEventListener('input', function () {
            let v = this.value.replace(/\D/g, '').slice(0, 16);
            this.value = v.replace(/(\d{4})(?=\d)/g, '$1 ');
        });

        const expiryInput = document.getElementById('ExpiryDate');
        if (expiryInput) {
            expiryInput.addEventListener('input', function () {
                let v = this.value.replace(/\D/g, '').slice(0, 4);
                if (v.length >= 3) {
                    v = v.slice(0, 2) + '/' + v.slice(2);
                }
                this.value = v;
            });
        }

        const cvvInput = document.getElementById('Cvv');
        if (cvvInput) {
            cvvInput.addEventListener('input', function () {
                this.value = this.value.replace(/\D/g, '').slice(0, 4);
            });
        }
    }

    /* --------------------------------------------------------
       5. LUHN ALGORITHM — basic card-number validation
       -------------------------------------------------------- */
    function luhnCheck(num) {
        num = num.replace(/\s/g, '');
        if (!/^\d{13,19}$/.test(num)) return false;
        let sum = 0, alt = false;
        for (let i = num.length - 1; i >= 0; i--) {
            let n = parseInt(num[i], 10);
            if (alt) {
                n *= 2;
                if (n > 9) n -= 9;
            }
            sum += n;
            alt = !alt;
        }
        return sum % 10 === 0;
    }

    function initCardValidation() {
        const form = document.querySelector('form[data-validate-card]');
        if (!form) return;

        form.addEventListener('submit', function (e) {
            const method = form.querySelector('input[name="PaymentMethod"]:checked')?.value;
            if (method !== 'Card') return;

            const cardEl = form.querySelector('#CardNumber');
            const nameEl = form.querySelector('#CardHolderName');
            const expEl = form.querySelector('#ExpiryDate');
            const cvvEl = form.querySelector('#Cvv');

            let err = null;
            if (!cardEl?.value || !luhnCheck(cardEl.value))
                err = 'Please enter a valid card number.';
            else if (!nameEl?.value?.trim())
                err = 'Please enter the cardholder name.';
            else if (!expEl?.value || !/^\d{2}\/\d{2}$/.test(expEl.value))
                err = 'Expiry must be in MM/YY format.';
            else if (!cvvEl?.value || !/^\d{3,4}$/.test(cvvEl.value))
                err = 'CVV must be 3 or 4 digits.';

            if (err) {
                e.preventDefault();
                showAlert(err, 'danger');
            }
        });
    }

    /* --------------------------------------------------------
       6. ALERT HELPER
       Shows a Bootstrap alert at the top of the form.
       -------------------------------------------------------- */
    function showAlert(message, type = 'danger') {
        const container = document.querySelector('.booking-alert') ||
            document.querySelector('main .container') ||
            document.body;

        const alert = document.createElement('div');
        alert.className = `alert alert-${type} alert-dismissible fade show`;
        alert.role = 'alert';
        alert.innerHTML = `
            <i class="bi bi-exclamation-triangle-fill me-1"></i>
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;

        container.prepend(alert);
        alert.scrollIntoView({ behavior: 'smooth', block: 'center' });

        setTimeout(() => {
            const inst = bootstrap.Alert.getOrCreateInstance(alert);
            inst.close();
        }, 5000);
    }

    /* --------------------------------------------------------
       7. RENTAL BOOKING FORM — disable double submit
       -------------------------------------------------------- */
    function initDoubleSubmitGuard() {
        document.querySelectorAll('form[data-single-submit]').forEach(form => {
            form.addEventListener('submit', function () {
                if (form.dataset.submitting === '1') {
                    event.preventDefault();
                    return;
                }
                form.dataset.submitting = '1';
                const btn = form.querySelector('button[type="submit"]');
                if (btn) {
                    btn.disabled = true;
                    btn.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span>Processing...`;
                }
            });
        });
    }

    /* --------------------------------------------------------
       8. BOOT
       -------------------------------------------------------- */
    document.addEventListener('DOMContentLoaded', function () {
        initPriceCalculator();
        initDateValidation();
        initPaymentToggle();
        initCardFormatting();
        initCardValidation();
        initDoubleSubmitGuard();
    });

    /* Expose helpers globally for inline scripts */
    window.bookingJS = {
        luhnCheck,
        showAlert
    };
})();