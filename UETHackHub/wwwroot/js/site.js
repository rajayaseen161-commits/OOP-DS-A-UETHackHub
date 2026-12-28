// UETHackHub — Lightweight Progressive Enhancements (Zero External Dependencies)

(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        initStickyHeader();
        initActiveNavLink();
        initCopyInviteCodes();
        initPasswordToggles();
        initLiveScorePreview();
        initClientFilters();
        initOtpInputAssist();
    });

    // Subtle header elevation when scrolling
    function initStickyHeader() {
        var header = document.getElementById("uhHeader");
        if (!header) return;

        var onScroll = function () {
            header.classList.toggle("is-scrolled", window.scrollY > 12);
        };

        onScroll();
        window.addEventListener("scroll", onScroll, { passive: true });
    }

    // Highlight current active navigation link
    function initActiveNavLink() {
        var path = window.location.pathname.toLowerCase().replace(/\/+$/, "") || "/";
        var links = document.querySelectorAll(".custom-navbar .nav-link[href]");

        links.forEach(function (link) {
            var rawHref = link.getAttribute("href");
            if (!rawHref || rawHref.indexOf("#") !== -1) return;

            var hrefPath = rawHref.split("?")[0].toLowerCase().replace(/\/+$/, "") || "/";
            if (path === hrefPath || (hrefPath !== "/" && path.indexOf(hrefPath + "/") === 0)) {
                link.classList.add("is-active");
            }
        });
    }

    // One-click copy for team invitation codes
    function initCopyInviteCodes() {
        document.addEventListener("click", function (event) {
            var btn = event.target.closest("[data-copy-code]");
            if (!btn) return;

            var code = btn.getAttribute("data-copy-code");
            if (!code) return;

            var markCopied = function () {
                var original = btn.textContent;
                btn.textContent = "Copied";
                btn.classList.add("is-copied");
                setTimeout(function () {
                    btn.textContent = original;
                    btn.classList.remove("is-copied");
                }, 1600);
            };

            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(code).then(markCopied).catch(function () {
                    fallbackCopy(code, markCopied);
                });
            } else {
                fallbackCopy(code, markCopied);
            }
        });
    }

    function fallbackCopy(text, onDone) {
        var temp = document.createElement("textarea");
        temp.value = text;
        temp.setAttribute("readonly", "");
        temp.style.position = "absolute";
        temp.style.left = "-9999px";
        document.body.appendChild(temp);
        temp.select();
        try {
            document.execCommand("copy");
            onDone();
        } catch (err) {
            // Silent fallback if clipboard is blocked
        }
        document.body.removeChild(temp);
    }

    // Accessible show/hide password toggles
    function initPasswordToggles() {
        document.addEventListener("click", function (event) {
            var toggle = event.target.closest("[data-toggle-password]");
            if (!toggle) return;

            var wrap = toggle.closest(".uh-pw-wrap");
            if (!wrap) return;

            var input = wrap.querySelector("input");
            if (!input) return;

            var isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";
            toggle.textContent = isPassword ? "Hide" : "Show";
            toggle.setAttribute("aria-label", isPassword ? "Hide password" : "Show password");
        });
    }

    // Live average preview on Judge/Evaluate without altering form values
    function initLiveScorePreview() {
        var output = document.getElementById("uhLiveScoreAverage");
        var inputs = document.querySelectorAll("[data-score-input]");
        if (!output || inputs.length === 0) return;

        var update = function () {
            var sum = 0;
            var count = 0;

            inputs.forEach(function (input) {
                var val = parseFloat(input.value);
                if (!isNaN(val) && val >= 1 && val <= 10) {
                    sum += val;
                    count++;
                }
            });

            output.textContent = count > 0 ? (sum / count).toFixed(2) + " / 10" : "— / 10";
        };

        inputs.forEach(function (input) {
            input.addEventListener("input", update);
            input.addEventListener("change", update);
        });

        update();
    }

    // Lightweight client-side card filtering on public Hackathons listing
    function initClientFilters() {
        var filters = document.querySelectorAll("[data-uh-filter]");
        filters.forEach(function (input) {
            var selector = input.getAttribute("data-uh-filter");
            if (!selector) return;

            input.addEventListener("input", function () {
                var term = input.value.trim().toLowerCase();
                var items = document.querySelectorAll(selector);

                items.forEach(function (item) {
                    var match = !term || item.textContent.toLowerCase().indexOf(term) !== -1;
                    item.style.display = match ? "" : "none";
                });
            });
        });
    }

    // Keep OTP field numeric and crisp
    function initOtpInputAssist() {
        var otp = document.querySelector(".uh-otp-input");
        if (!otp) return;

        otp.addEventListener("input", function () {
            otp.value = otp.value.replace(/\D/g, "").slice(0, 6);
        });
    }
})();