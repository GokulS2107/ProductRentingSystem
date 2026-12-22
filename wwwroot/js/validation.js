/* ============================================================
   validation.js
   Custom client-side validation for forms across the app.
   Extends jQuery Unobtrusive Validation (requires jQuery +
   jquery.validate + jquery.validate.unobtrusive to be loaded).
   ============================================================ */

(function () {
    'use strict';

    /* --------------------------------------------------------
       1. CUSTOM VALIDATION RULES
       Registered once jQuery validation is available.
       -------------------------------------------------------- */
    function registerCustomRules() {
        if (typeof jQuery === 'undefined' || !jQuery.validator) {
            console.warn('[validation.js] jQuery validation not loaded — skipping custom rules.');
            return;
        }

        const $ = jQuery;

        // Strong password: min 6 chars, at least 1 letter and 1 digit
        $.validator.addMethod('strongpassword', function (value, element) {
            return this.optional(element) ||
                /^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d@$!%*#?&]{6,}$/.test(value);
        }, 'Password must be at least 6 characters and include a letter and a number.');

        // Phone: 10–15 digits (optional + prefix)
        $.validator.addMethod('phone', function (value, element) {
            return this.optional(element) || /^\+?[\d\s\-()]{10,15}$/.test(value);
        }, 'Please enter a valid phone number.');

        // Date range: end >= start
        $.validator.addMethod('greaterthan', function (value, element, params) {
            const other = $(params[0]).val();
            if (!value || !other) return true;
            return new Date(value) >= new Date(other);
        }, 'End date must be on or after start date.');

        // Safe text (no script tags)
        $.validator.addMethod('safetext', function (value, element) {
            return this.optional(element) || !/<[^>]*>/.test(value);
        }, 'HTML tags are not allowed.');

        // Wire up unobtrusive adapters
        $.validator.unobtrusive.adapters.addBool('strongpassword');
        $.validator.unobtrusive.adapters.addBool('phone');
        $.validator.unobtrusive.adapters.addBool('safetext');

        $.validator.unobtrusive.adapters.add('greaterthan', ['other'], function (options) {
            options.rules['greaterthan'] = '#' + options.params.other;
            options.messages['greaterthan'] = options.message;
        });
    }

    /* --------------------------------------------------------
       2. REGISTER FORM
       - live password-strength meter
       - confirm-password match highlight
       -------------------------------------------------------- */
    function initRegisterForm() {
        const pwd = document.getElementById('Password');
        const confirm = document.getElementById('ConfirmPassword');
        if (!pwd) return;

        // Password strength bar
        const meter = document.createElement('div');
        meter.className = 'progress mt-2';
        meter.style.height = '6px';
        meter.innerHTML = `<div id="pwdStrength" class="progress-bar" style="width:0%"></div>`;
        pwd.parentElement.appendChild(meter);

        pwd.addEventListener('input', function () {
            const strength = calcStrength(this.value);
            const bar = document.getElementById('pwdStrength');
            if (!bar) return;
            bar.style.width = strength + '%';
            bar.className = 'progress-bar ' + (
                strength < 34 ? 'bg-danger' :
                    strength < 67 ? 'bg-warning' : 'bg-success'
            );
        });

        // Confirm-match live feedback
        if (confirm) {
            confirm.addEventListener('input', function () {
                const ok = this.value === pwd.value;
                this.classList.toggle('is-valid', ok && this.value.length > 0);
                this.classList.toggle('is-invalid', !ok && this.value.length > 0);
            });
        }
    }

    function calcStrength(pwd) {
        let score = 0;
        if (pwd.length >= 6) score += 25;
        if (pwd.length >= 10) score += 15;
        if (/[a-z]/.test(pwd)) score += 10;
        if (/[A-Z]/.test(pwd)) score += 15;
        if (/\d/.test(pwd)) score += 15;
        if (/[^A-Za-z0-9]/.test(pwd)) score += 20;
        return Math.min(100, score);
    }

    /* --------------------------------------------------------
       3. LOGIN FORM
       Auto-focus email, trim spaces, disable double submit.
       -------------------------------------------------------- */
    function initLoginForm() {
        const form = document.querySelector('form[action*="/Account/Login"]');
        if (!form) return;

        const email = form.querySelector('#Email');
        if (email) {
            email.addEventListener('blur', function () {
                this.value = this.value.trim();
            });
        }

        form.addEventListener('submit', function (e) {
            if (form.dataset.submitting === '1') {
                e.preventDefault();
                return;
            }
            form.dataset.submitting = '1';
            const btn = form.querySelector('button[type="submit"]');
            if (btn) {
                btn.disabled = true;
                btn.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span>Signing in...`;
            }
        });
    }

    /* --------------------------------------------------------
       4. PRODUCT FORM (Owner Add/Edit)
       - Image file size + type guard
       - Live image preview
       -------------------------------------------------------- */
    function initProductForm() {
        const fileInput = document.querySelector('input[type="file"][accept="image/*"]');
        if (!fileInput) return;

        const MAX_SIZE_MB = 5;

        // Live preview
        let preview = document.getElementById('imagePreview');
        if (!preview) {
            preview = document.createElement('img');
            preview.id = 'imagePreview';
            preview.className = 'img-fluid rounded-3 mt-2 shadow-sm';
            preview.style.maxHeight = '220px';
            preview.style.display = 'none';
            fileInput.parentElement.appendChild(preview);
        }

        fileInput.addEventListener('change', function () {
            const file = this.files?.[0];
            if (!file) {
                preview.style.display = 'none';
                return;
            }

            // Type check
            if (!file.type.startsWith('image/')) {
                showAlert('Please select a valid image file.', 'danger');
                this.value = '';
                preview.style.display = 'none';
                return;
            }

            // Size check
            if (file.size > MAX_SIZE_MB * 1024 * 1024) {
                showAlert(`Image too large. Maximum size is ${MAX_SIZE_MB} MB.`, 'danger');
                this.value = '';
                preview.style.display = 'none';
                return;
            }

            // Preview
            const reader = new FileReader();
            reader.onload = e => {
                preview.src = e.target.result;
                preview.style.display = 'block';
            };
            reader.readAsDataURL(file);
        });
    }

    /* --------------------------------------------------------
       5. NUMERIC INPUT GUARDS
       Price / stock fields must be >= 0, integer for stock.
       -------------------------------------------------------- */
    function initNumericGuards() {
        document.querySelectorAll('input[type="number"]').forEach(inp => {
            inp.addEventListener('input', function () {
                if (this.value === '') return;
                const n = parseFloat(this.value);
                if (isNaN(n)) { this.value = ''; return; }
                if (n < 0) this.value = 0;
            });

            // Integer-only for fields whose name suggests count
            if (/quantity|stock|days/i.test(inp.name || '')) {
                inp.addEventListener('input', function () {
                    this.value = this.value.replace(/[^\d]/g, '');
                });
            }
        });
    }

    /* --------------------------------------------------------
       6. TEXTAREA AUTO-RESIZE
       -------------------------------------------------------- */
    function initAutoResize() {
        document.querySelectorAll('textarea:not([data-no-resize])').forEach(ta => {
            ta.addEventListener('input', function () {
                this.style.height = 'auto';
                this.style.height = Math.min(this.scrollHeight, 300) + 'px';
            });
        });
    }

    /* --------------------------------------------------------
       7. ALERT HELPER
       -------------------------------------------------------- */
    function showAlert(message, type = 'danger') {
        const container = document.querySelector('main .container') || document.body;
        const alert = document.createElement('div');
        alert.className = `alert alert-${type} alert-dismissible fade show`;
        alert.role = 'alert';
        alert.innerHTML = `${message}<button type="button" class="btn-close" data-bs-dismiss="alert"></button>`;
        container.prepend(alert);
        alert.scrollIntoView({ behavior: 'smooth', block: 'center' });
        setTimeout(() => {
            if (typeof bootstrap !== 'undefined') {
                bootstrap.Alert.getOrCreateInstance(alert).close();
            }
        }, 5000);
    }

    /* --------------------------------------------------------
       8. BOOT
       -------------------------------------------------------- */
    document.addEventListener('DOMContentLoaded', function () {
        registerCustomRules();
        initRegisterForm();
        initLoginForm();
        initProductForm();
        initNumericGuards();
        initAutoResize();
    });

    window.validationJS = { showAlert, calcStrength };
})();