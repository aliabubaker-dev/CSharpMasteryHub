// ===== MOBILE NAVBAR FEATURES =====

document.addEventListener('DOMContentLoaded', function () {

    // ===== DROPDOWN FIX FOR MOBILE =====
    // Let Bootstrap handle dropdowns natively, just prevent navbar from closing
    const navbarToggler = document.querySelector('.navbar-toggler');
    const navbarCollapse = document.querySelector('.navbar-collapse');

    // Only close navbar when clicking on actual page links (not dropdown toggles)
    document.querySelectorAll('.navbar-nav .nav-link').forEach(link => {
        link.addEventListener('click', function (e) {
            // Check if this is a dropdown toggle
            const isDropdownToggle = this.classList.contains('dropdown-toggle') ||
                this.getAttribute('data-bs-toggle') === 'dropdown' ||
                this.getAttribute('data-bs-toggle') === 'dropdown' ||
                this.getAttribute('href') === '#';

            // Check if this is the search toggle
            const isSearchToggle = this.id === 'searchToggle';

            // Only close if it's NOT a dropdown toggle and NOT the search toggle
            if (!isDropdownToggle && !isSearchToggle) {
                if (navbarCollapse && navbarCollapse.classList.contains('show')) {
                    // Use Bootstrap's collapse hide method
                    const bsCollapse = bootstrap.Collapse.getInstance(navbarCollapse);
                    if (bsCollapse) {
                        bsCollapse.hide();
                    }
                }
            }
        });
    });

    // Close the mobile menu after a destination is chosen from a dropdown.
    document.querySelectorAll('.navbar-collapse .dropdown-item').forEach(item => {
        item.addEventListener('click', function () {
            if (navbarCollapse && navbarCollapse.classList.contains('show') && window.innerWidth < 992) {
                bootstrap.Collapse.getOrCreateInstance(navbarCollapse).hide();
            }
        });
    });

    // Let Bootstrap handle dropdown toggles natively.
    document.querySelectorAll('.dropdown-toggle').forEach(toggle => {
        toggle.addEventListener('click', function (e) {
            // Don't stop propagation - let Bootstrap handle it
            // Just prevent any custom interference
        });
    });

    // ===== SEARCH TOGGLE =====
    const searchToggle = document.getElementById('searchToggle');
    const searchContainer = document.getElementById('searchContainer');
    const searchInput = document.getElementById('searchInput');
    const searchButton = document.getElementById('searchButton');

    if (searchToggle && searchContainer) {
        searchToggle.addEventListener('click', function (e) {
            e.preventDefault();
            // Close mobile menu if open
            if (navbarCollapse && navbarCollapse.classList.contains('show')) {
                const bsCollapse = bootstrap.Collapse.getInstance(navbarCollapse);
                if (bsCollapse) {
                    bsCollapse.hide();
                }
            }
            // Toggle search
            searchContainer.classList.toggle('show');
            if (searchContainer.classList.contains('show')) {
                setTimeout(() => {
                    searchInput.focus();
                }, 300);
            }
        });
    }

    // ===== SEARCH FUNCTIONALITY =====
    function performSearch() {
        const query = searchInput.value.trim();
        if (query.length > 0) {
            window.location.href = `/search?q=${encodeURIComponent(query)}`;
        }
    }

    if (searchButton && searchInput) {
        searchButton.addEventListener('click', performSearch);
        searchInput.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    }

    // ===== HIGHLIGHT CURRENT PAGE =====
    const currentPath = window.location.pathname;
    document.querySelectorAll('.navbar-nav .nav-link').forEach(link => {
        // Skip dropdown toggles
        if (link.classList.contains('dropdown-toggle')) return;
        if (link.getAttribute('data-bs-toggle') === 'dropdown') return;
        if (link.id === 'searchToggle') return;

        const href = link.getAttribute('href');
        if (href && href !== '/' && currentPath.startsWith(href)) {
            link.classList.add('active');
        } else if (href === '/' && currentPath === '/') {
            link.classList.add('active');
        }
    });

    // ===== CLOSE SEARCH ON OUTSIDE CLICK =====
    document.addEventListener('click', function (e) {
        if (searchContainer && searchContainer.classList.contains('show')) {
            const isSearchClick = searchContainer.contains(e.target) ||
                searchToggle.contains(e.target);
            if (!isSearchClick) {
                searchContainer.classList.remove('show');
            }
        }
    });

    // ===== BACK TO TOP =====
    const backToTopBtn = document.createElement('a');
    backToTopBtn.className = 'back-to-top';
    backToTopBtn.innerHTML = '<i class="fas fa-arrow-up"></i>';
    backToTopBtn.href = '#';
    backToTopBtn.setAttribute('aria-label', 'Back to top');
    document.body.appendChild(backToTopBtn);

    window.addEventListener('scroll', function () {
        if (window.scrollY > 300) {
            backToTopBtn.style.display = 'flex';
        } else {
            backToTopBtn.style.display = 'none';
        }
    });

    backToTopBtn.addEventListener('click', function (e) {
        e.preventDefault();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
});

// ===== SCROLL EFFECT FOR NAVBAR =====
// Handled via the .scrolled class in _Layout.cshtml + glass-navbar.css.

// ===== PROGRESS TRACKING =====
// Handled by ~/js/progress.js (unified theme + progress engine).
// Legacy helpers getProgress() / saveProgress() remain available there.

// ===== NEWSLETTER FORM =====
document.addEventListener('DOMContentLoaded', function () {
    const newsletterForm = document.getElementById('newsletterForm');
    const newsletterEmail = document.getElementById('newsletterEmail');
    const newsletterBtn = document.getElementById('newsletterBtn');

    if (!newsletterForm || !newsletterEmail || !newsletterBtn) return;

    const originalText = 'Subscribe';

    function showState(text, bgColor, duration) {
        newsletterBtn.textContent = text;
        newsletterBtn.style.background = bgColor;
        newsletterBtn.disabled = true;
        setTimeout(function () {
            newsletterBtn.textContent = originalText;
            newsletterBtn.style.background = '';
            newsletterBtn.disabled = false;
        }, duration);
    }

    newsletterForm.addEventListener('submit', async function (e) {
        e.preventDefault();

        const email = newsletterEmail.value.trim();

        // Client-side email check
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!email || !emailPattern.test(email)) {
            showState('Invalid email', '#DC3545', 2000);
            return;
        }

        // Loading state
        newsletterBtn.textContent = 'Subscribing...';
        newsletterBtn.disabled = true;

        try {
            const response = await fetch('/api/newsletter/subscribe', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                body: JSON.stringify({ email: email })
            });

            const data = await response.json().catch(() => ({}));

            console.log('[Newsletter] Response:', response.status, data);

            if (response.ok && data.success) {
                newsletterEmail.value = '';
                showState('✓ Subscribed!', 'linear-gradient(135deg, #198754, #20c997)', 2500);
            } else {
                showState(data.message || 'Error', '#DC3545', 3000);
            }
        } catch (err) {
            console.error('[Newsletter] Network error:', err);
            showState('Network error', '#DC3545', 3000);
        }
    });
});
       