/* ============================================================
   C# MASTERY HUB — THEME + UNIFIED PROGRESS ENGINE
   - Light / dark theme toggle (persisted in localStorage)
   - Automatic lesson completion while reading (scroll >= 90%)
   - Manual "Mark complete" dock on every lesson page
   - Per-section and per-topic completion controls
   - Live homepage dashboard + navbar progress pill
   ============================================================ */
(function () {
    'use strict';

    const PROGRESS_KEY = 'cmhProgress';
    const LEGACY_KEY = 'lessonProgress';
    const MIGRATED_KEY = 'cmhProgressMigrated';
    const AUTO_KEY = 'cmhAutoComplete';
    const THEME_KEY = 'cmhTheme';
    const GATED_TOPICS = new Set(['RazorPages', 'FormsMastery', 'CompanySuite']);

    // ===== STORAGE HELPERS =====
    function readJson(key, fallback) {
        try {
            const raw = localStorage.getItem(key);
            return raw ? (JSON.parse(raw) || fallback) : fallback;
        } catch (_) {
            return fallback;
        }
    }

    function writeJson(key, value) {
        try { localStorage.setItem(key, JSON.stringify(value)); } catch (_) { }
    }

    function normalizeUrl(url) {
        if (!url) return '';
        let clean = String(url).split('?')[0].split('#')[0];
        if (clean.length > 1 && clean.endsWith('/')) clean = clean.slice(0, -1);
        return clean;
    }

    // ===== THEME =====
    function preferredTheme() {
        let saved = null;
        try { saved = localStorage.getItem(THEME_KEY); } catch (_) { }
        if (saved === 'dark' || saved === 'light') return saved;
        return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches
            ? 'dark' : 'light';
    }

    function applyTheme(theme, persist) {
        document.documentElement.setAttribute('data-theme', theme);
        if (persist) {
            try { localStorage.setItem(THEME_KEY, theme); } catch (_) { }
        }
        document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
            const isDark = theme === 'dark';
            btn.setAttribute('aria-pressed', isDark ? 'true' : 'false');
            btn.setAttribute('title', isDark ? 'Switch to light theme' : 'Switch to dark theme');
            btn.setAttribute('aria-label', isDark ? 'Switch to light theme' : 'Switch to dark theme');
            btn.innerHTML = isDark
                ? '<i class="fas fa-sun"></i>'
                : '<i class="fas fa-moon"></i>';
        });
        document.dispatchEvent(new CustomEvent('cmh:themechange', { detail: { theme } }));
    }

    // Apply before first paint to avoid a flash of the wrong theme
    applyTheme(preferredTheme(), false);

    document.addEventListener('DOMContentLoaded', function () {
        document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
            btn.addEventListener('click', function () {
                const current = document.documentElement.getAttribute('data-theme');
                applyTheme(current === 'dark' ? 'light' : 'dark', true);
            });
        });
    });

    // ===== CATALOG =====
    function buildCatalog() {
        const tag = document.getElementById('lessonCatalog');
        let raw = [];
        if (tag) {
            try { raw = JSON.parse(tag.textContent || '[]'); } catch (_) { raw = []; }
        }
        const topics = raw.map(t => ({
            slug: t.slug,
            title: t.title,
            lessons: (t.lessons || []).map(l => ({ url: normalizeUrl(l.url), title: l.title }))
        }));
        const byUrl = {};
        const byTopic = {};
        const allLessons = [];

        topics.forEach((topic, topicIndex) => {
            byTopic[topic.slug] = { ...topic, index: topicIndex };
            topic.lessons.forEach((lesson, lessonIndex) => {
                const entry = { ...lesson, topicSlug: topic.slug, topicTitle: topic.title, topicIndex, lessonIndex };
                byUrl[lesson.url] = entry;
                allLessons.push(entry);
            });
        });

        return { topics, byTopic, byUrl, allLessons };
    }

    const catalog = buildCatalog();

    // ===== PROGRESS STORE =====
    let store = readJson(PROGRESS_KEY, {});

    // Migrate legacy lessonProgress = { "/url": true } entries
    try {
        if (!localStorage.getItem(MIGRATED_KEY)) {
            const legacy = readJson(LEGACY_KEY, {});
            Object.keys(legacy).forEach(url => {
                const key = normalizeUrl(url);
                if (legacy[url] === true && !store[key]) {
                    store[key] = { done: true, at: new Date().toISOString() };
                }
            });
            writeJson(PROGRESS_KEY, store);
            localStorage.setItem(MIGRATED_KEY, '1');
        }
    } catch (_) { }

    function isDone(url) {
        const entry = store[normalizeUrl(url)];
        return !!(entry && (entry === true || entry.done === true));
    }

    function setDone(url, done, silent) {
        const key = normalizeUrl(url);
        if (!key) return;
        if (done) {
            store[key] = { done: true, at: new Date().toISOString() };
        } else {
            delete store[key];
        }
        writeJson(PROGRESS_KEY, store);

        // Keep legacy key in sync for older page scripts
        const legacy = readJson(LEGACY_KEY, {});
        legacy[key] = !!done;
        writeJson(LEGACY_KEY, legacy);

        document.dispatchEvent(new CustomEvent('cmh:progresschange', { detail: { url: key, done: !!done } }));
        if (!silent) refreshAll();
    }

    function setTopicDone(slug, done) {
        const topic = catalog.byTopic[slug];
        if (!topic) return;
        if (GATED_TOPICS.has(slug) && done) {
            showToast('Pass each lesson check to complete this course.');
            return;
        }
        topic.lessons.forEach(lesson => setDone(lesson.url, done, true));
        refreshAll();
        showToast((done ? '✓ Completed: ' : 'Cleared: ') + topic.title);
    }

    function autoCompleteEnabled() {
        try { return localStorage.getItem(AUTO_KEY) !== 'off'; } catch (_) { return true; }
    }

    function setAutoComplete(enabled) {
        try { localStorage.setItem(AUTO_KEY, enabled ? 'on' : 'off'); } catch (_) { }
        refreshAll();
        showToast(enabled ? 'Auto-complete turned on' : 'Auto-complete turned off');
    }

    function stats() {
        const total = catalog.allLessons.length;
        const completed = catalog.allLessons.filter(l => isDone(l.url)).length;
        const pct = total > 0 ? Math.round(completed / total * 100) : 0;
        const topicsDone = catalog.topics.filter(t => t.lessons.length > 0 && t.lessons.every(l => isDone(l.url))).length;
        return { total, completed, pct, topicsDone, topicsTotal: catalog.topics.length };
    }

    function topicStats(slug) {
        const topic = catalog.byTopic[slug];
        if (!topic) return { completed: 0, total: 0, pct: 0, done: false };
        const completed = topic.lessons.filter(l => isDone(l.url)).length;
        const total = topic.lessons.length;
        return {
            completed, total,
            pct: total > 0 ? Math.round(completed / total * 100) : 0,
            done: total > 0 && completed === total
        };
    }

    // Public compatibility API for existing lesson scripts
    window.getProgress = function (page) { return isDone(page); };
    window.saveProgress = function (page, completed) { setDone(page, !!completed); };
    window.CMHProgress = {
        isDone, setDone, setTopicDone, stats, topicStats, refresh: refreshAll,
        autoCompleteEnabled, setAutoComplete, catalog
    };

    // ===== TOAST =====
    let toastEl = null;
    function showToast(message) {
        if (!toastEl) {
            toastEl = document.createElement('div');
            toastEl.className = 'cmh-toast';
            toastEl.setAttribute('role', 'status');
            document.body.appendChild(toastEl);
        }
        toastEl.innerHTML = '<i class="fas fa-circle-check me-2"></i>' + message;
        toastEl.classList.add('show');
        clearTimeout(toastEl._timer);
        toastEl._timer = setTimeout(() => toastEl.classList.remove('show'), 2800);
    }

    // ===== NAVBAR PILL =====
    function refreshNavbarPill() {
        const s = stats();
        document.querySelectorAll('.js-progress-pct').forEach(el => {
            el.textContent = s.pct + '%';
        });
        const pill = document.getElementById('navbarProgressPill');
        if (pill) pill.setAttribute('title', s.completed + ' of ' + s.total + ' lessons completed');
        const navbar = document.getElementById('mainNav');
        if (navbar) navbar.style.setProperty('--course-progress', s.pct + '%');
    }

    // ===== HOMEPAGE DASHBOARD =====
    function refreshHomepage() {
        const host = document.getElementById('progressDashboard');
        if (!host) return;

        const s = stats();
        // Build once, then update in place so buttons keep working
        if (!host.dataset.ready) {
            host.innerHTML =
                '<div class="cmh-dash-top">' +
                    '<div class="cmh-dash-ring" id="cmhDashRing"><div class="cmh-dash-ring-inner">' +
                        '<strong id="cmhDashPercent">0%</strong><small>Complete</small>' +
                    '</div></div>' +
                    '<div class="cmh-dash-heading">' +
                        '<h5 class="fw-bold mb-2"><i class="fas fa-trophy text-warning me-2"></i>Track Your Progress</h5>' +
                        '<p class="mb-0">Track your progress across the learning paths. Your progress is saved in this browser.</p>' +
                        '<div class="cmh-dash-stats mt-3">' +
                            '<span class="cmh-stat-chip" id="cmhDashLessons"><i class="fas fa-book-open"></i>0 / 0 lessons</span>' +
                            '<span class="cmh-stat-chip" id="cmhDashTopics"><i class="fas fa-award"></i>0 / 0 sections</span>' +
                            '<span class="cmh-stat-chip" id="cmhDashAuto"><i class="fas fa-magic"></i>Auto-complete: On</span>' +
                        '</div>' +
                    '</div>' +
                    '<div class="cmh-dash-tools">' +
                        '<button type="button" class="cmh-btn-subtle" id="cmhAutoToggle"><i class="fas fa-magic me-1"></i>Auto</button>' +
                        '<button type="button" class="cmh-btn-subtle" id="cmhResetProgress"><i class="fas fa-rotate-left me-1"></i>Reset</button>' +
                    '</div>' +
                '</div>' +
                '<hr class="cmh-dash-divider">' +
                '<div class="cmh-dash-topics-title"><i class="fas fa-layer-group me-2"></i>Your Learning Path — mark a section done</div>' +
                '<div class="cmh-topic-grid" id="cmhTopicGrid"></div>';

            document.getElementById('cmhAutoToggle').addEventListener('click', () => {
                setAutoComplete(!autoCompleteEnabled());
            });
            document.getElementById('cmhResetProgress').addEventListener('click', () => {
                if (window.confirm('Reset all your course progress? This cannot be undone.')) {
                    store = {};
                    writeJson(PROGRESS_KEY, store);
                    writeJson(LEGACY_KEY, {});
                    document.dispatchEvent(new CustomEvent('cmh:progressreset'));
                    refreshAll();
                    showToast('Progress reset');
                }
            });

            const grid = document.getElementById('cmhTopicGrid');
            catalog.topics.forEach(topic => {
                const row = document.createElement('div');
                row.className = 'cmh-topic-row';
                row.dataset.topic = topic.slug;
                row.innerHTML =
                    '<div class="cmh-topic-head">' +
                        '<a class="cmh-topic-name" href="/' + topic.slug + '"></a>' +
                        '<span class="cmh-topic-count"></span>' +
                    '</div>' +
                    '<div class="progress"><div class="progress-bar bg-success" role="progressbar" style="width:0%"></div></div>' +
                    '<div class="cmh-topic-foot">' +
                        '<span class="cmh-topic-status small text-muted"></span>' +
                        '<button type="button" class="cmh-btn-section">Mark section done</button>' +
                    '</div>';

                row.querySelector('.cmh-topic-name').textContent = topic.title;
                const sectionButton = row.querySelector('.cmh-btn-section');
                sectionButton.addEventListener('click', () => {
                    const ts = topicStats(topic.slug);
                    setTopicDone(topic.slug, !ts.done);
                });
                if (GATED_TOPICS.has(topic.slug)) {
                    sectionButton.disabled = true;
                    sectionButton.title = 'Pass each lesson check to complete this course';
                    sectionButton.textContent = 'Pass lesson checks';
                }
                grid.appendChild(row);
            });

            host.dataset.ready = '1';
        }

        document.getElementById('cmhDashPercent').textContent = s.pct + '%';
        document.getElementById('cmhDashRing').style.setProperty('--cmh-pct', s.pct + '%');
        document.getElementById('cmhDashLessons').innerHTML = '<i class="fas fa-book-open"></i>' + s.completed + ' / ' + s.total + ' lessons';
        document.getElementById('cmhDashTopics').innerHTML = '<i class="fas fa-award"></i>' + s.topicsDone + ' / ' + s.topicsTotal + ' sections';
        document.getElementById('cmhDashAuto').innerHTML = '<i class="fas fa-magic"></i>Auto-complete: ' + (autoCompleteEnabled() ? 'On' : 'Off');

        host.querySelectorAll('.cmh-topic-row').forEach(row => {
            const slug = row.dataset.topic;
            const ts = topicStats(slug);
            row.classList.toggle('is-complete', ts.done);
            row.querySelector('.cmh-topic-count').textContent = ts.completed + '/' + ts.total;
            row.querySelector('.progress-bar').style.width = ts.pct + '%';
            row.querySelector('.cmh-topic-status').textContent = ts.done ? '✓ Section complete' : (ts.pct > 0 ? ts.pct + '% done' : 'Not started');
            const btn = row.querySelector('.cmh-btn-section');
            btn.classList.toggle('done', ts.done);
            if (GATED_TOPICS.has(slug)) {
                btn.disabled = true;
                btn.textContent = ts.done ? '✓ Tests passed' : 'Pass lesson checks';
            } else {
                btn.textContent = ts.done ? '✓ Completed — undo' : 'Mark section done';
            }
        });

        // Path cards on homepage get a "Done" badge when their topic is 100% complete
        document.querySelectorAll('.path-card').forEach(card => {
            const link = card.querySelector('a[href^="/"]');
            const slug = link ? normalizeUrl(link.getAttribute('href')).split('/')[1] : '';
            const badge = card.querySelector('.cmh-path-check');
            if (!catalog.byTopic[slug]) return;
            if (topicStats(slug).done) {
                card.classList.add('is-complete');
                if (!badge) {
                    const span = document.createElement('span');
                    span.className = 'cmh-path-check';
                    span.innerHTML = '<i class="fas fa-check"></i> Done';
                    card.appendChild(span);
                }
            } else {
                card.classList.remove('is-complete');
                if (badge) badge.remove();
            }
        });
    }

    // ===== TOPIC INDEX PAGES =====
    function refreshTopicIndex(slug) {
        const topic = catalog.byTopic[slug];
        if (!topic) return;
        const ts = topicStats(slug);

        // Update existing progress bar (different pages use different IDs)
        const bar = document.querySelector('.progress-section .progress-bar') ||
            document.getElementById(slug.charAt(0).toLowerCase() + slug.slice(1) + 'Progress') ||
            document.querySelector('[id$="Progress"]');

        if (bar) {
            bar.style.width = ts.pct + '%';
            bar.textContent = ts.pct + '%';
            bar.setAttribute('aria-valuenow', String(ts.pct));
            bar.classList.toggle('bg-success', ts.done);
        }

        const section = document.querySelector('.progress-section');
        if (section) {
            let meta = section.querySelector('.cmh-section-meta');
            if (!meta) {
                meta = document.createElement('div');
                meta.className = 'cmh-section-meta';
                section.insertBefore(meta, section.querySelector('.progress'));
            }
            const done = ts.done;
            meta.innerHTML =
                '<span class="cmh-section-count">' + ts.completed + ' of ' + ts.total + ' lessons completed · ' + ts.pct + '%</span>' +
                '<button type="button" class="cmh-btn-section' + (done ? ' done' : '') + '">' +
                    (done ? '<i class="fas fa-check me-1"></i>Section complete — undo' : '<i class="fas fa-check-circle me-1"></i>Mark section done') +
                '</button>';
            const sectionButton = meta.querySelector('.cmh-btn-section');
            if (GATED_TOPICS.has(slug)) {
                sectionButton.disabled = true;
                sectionButton.title = 'Pass each lesson check to complete this course';
                sectionButton.innerHTML = '<i class="fas fa-lock me-1"></i>Pass lesson checks';
            }
            sectionButton.addEventListener('click', () => setTopicDone(slug, !done));
        }

        // Badge completed lesson cards
        document.querySelectorAll('.lesson-card').forEach(card => {
            const link = card.querySelector('a[href]');
            const url = link ? normalizeUrl(link.getAttribute('href')) : '';
            if (!catalog.byUrl[url]) return;
            const done = isDone(url);
            card.classList.toggle('is-complete', done);
            let check = card.querySelector('.cmh-lesson-check');
            if (done && !check) {
                check = document.createElement('span');
                check.className = 'cmh-lesson-check';
                check.innerHTML = '<i class="fas fa-check"></i>';
                check.title = 'Completed';
                card.appendChild(check);
            } else if (!done && check) {
                check.remove();
            }
        });
    }

    // ===== SIDEBAR NAV CHECKMARKS =====
    function refreshSidebar() {
        document.querySelectorAll('.sidebar-nav .nav-link[href]').forEach(link => {
            const url = normalizeUrl(link.getAttribute('href'));
            const done = isDone(url);
            let icon = link.querySelector('.cmh-nav-check');
            if (done && !icon) {
                icon = document.createElement('i');
                icon.className = 'fas fa-check-circle cmh-nav-check';
                icon.title = 'Completed';
                link.appendChild(icon);
            } else if (!done && icon) {
                icon.remove();
            }
        });
    }

    // ===== LESSON PAGE DOCK + AUTO-COMPLETE =====
    const currentUrl = normalizeUrl(window.location.pathname);
    const currentLesson = catalog.byUrl[currentUrl];

    function renderDock() {
        let dock = document.getElementById('cmhLessonDock');
        if (!currentLesson || GATED_TOPICS.has(currentLesson.topicSlug)) {
            if (dock) dock.remove();
            return;
        }
        const s = stats();
        const topic = catalog.byTopic[currentLesson.topicSlug];
        const next = topic && topic.lessons[currentLesson.lessonIndex + 1];
        const done = isDone(currentUrl);

        if (!dock) {
            dock = document.createElement('div');
            dock.id = 'cmhLessonDock';
            dock.className = 'cmh-dock';
            document.body.appendChild(dock);
            window.addEventListener('scroll', () => {
                dock.classList.toggle('visible', window.scrollY > 160);
            }, { passive: true });
            if (window.scrollY > 160) dock.classList.add('visible');
        }

        const ring = dock.querySelector('.cmh-dock-ring');
        const info = dock.querySelector('.cmh-dock-info');
        const actions = dock.querySelector('.cmh-dock-actions');

        if (!info) {
            dock.innerHTML =
                '<div class="cmh-dock-info">' +
                    '<div class="cmh-dock-ring"><span id="cmhDockRingText">0%</span></div>' +
                    '<div class="cmh-dock-label"><strong id="cmhDockTitle"></strong><span id="cmhDockSub"></span></div>' +
                '</div>' +
                '<div class="cmh-dock-actions">' +
                    '<button type="button" class="cmh-btn-complete" id="cmhDockComplete"></button>' +
                '</div>';
            dock.querySelector('#cmhDockComplete').addEventListener('click', () => {
                setDone(currentUrl, !isDone(currentUrl));
                showToast(isDone(currentUrl)
                    ? '✓ ' + currentLesson.title + ' completed!'
                    : 'Lesson marked as not done');
            });
        }

        dock.querySelector('.cmh-dock-ring').style.setProperty('--cmh-pct', s.pct + '%');
        dock.querySelector('#cmhDockRingText').textContent = s.pct + '%';
        dock.querySelector('#cmhDockTitle').textContent = currentLesson.title;
        dock.querySelector('#cmhDockSub').textContent =
            'Lesson ' + (currentLesson.lessonIndex + 1) + ' of ' + topic.lessons.length + ' · ' + s.completed + '/' + s.total + ' overall';

        const btn = dock.querySelector('#cmhDockComplete');
        btn.classList.toggle('done', done);
        btn.innerHTML = done
            ? '<i class="fas fa-check me-2"></i>Completed'
            : '<i class="fas fa-check-circle me-2"></i>Mark lesson complete';

        let nextLink = dock.querySelector('.cmh-btn-next');
        if (next) {
            if (!nextLink) {
                nextLink = document.createElement('a');
                nextLink.className = 'cmh-btn-next';
                nextLink.href = next.url;
                dock.querySelector('.cmh-dock-actions').appendChild(nextLink);
            }
            nextLink.href = next.url;
            nextLink.innerHTML = 'Next <i class="fas fa-arrow-right ms-1"></i>';
        } else if (nextLink) {
            nextLink.remove();
        }
    }

    function setupAutoComplete() {
        if (!currentLesson || GATED_TOPICS.has(currentLesson.topicSlug) || !autoCompleteEnabled()) return;
        if (isDone(currentUrl)) return;

        let fired = false;
        function checkScroll() {
            if (fired || !autoCompleteEnabled() || isDone(currentUrl)) return;
            const doc = document.documentElement;
            const scrollable = doc.scrollHeight - window.innerHeight;
            const pct = scrollable > 0 ? (window.scrollY / scrollable) * 100 : 100;
            if (scrollable > 250 && pct >= 90) {
                fired = true;
                setDone(currentUrl, true);
                showToast('✓ Lesson completed! ' + stats().completed + ' of ' + stats().total + ' done');
                window.removeEventListener('scroll', checkScroll);
            }
        }
        window.addEventListener('scroll', checkScroll, { passive: true });
    }

    // ===== REFRESH ALL =====
    function refreshAll() {
        refreshNavbarPill();
        refreshSidebar();
        refreshHomepage();
        const cleanPath = normalizeUrl(window.location.pathname);
        const slug = cleanPath.split('/')[1];
        if (slug && catalog.byTopic[slug] && cleanPath.split('/').length === 2) {
            refreshTopicIndex(slug);
        }
        renderDock();

        document.querySelectorAll('.mark-complete[data-page]').forEach(btn => {
            const page = normalizeUrl(btn.dataset.page);
            const done = isDone(page);
            btn.classList.toggle('completed', done);
            btn.textContent = done ? '✓ Completed' : 'Mark as Complete';
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        refreshAll();
        setupAutoComplete();
        document.querySelectorAll('.mark-complete[data-page]').forEach(btn => {
            if (btn.dataset.bound) return;
            btn.dataset.bound = '1';
            btn.addEventListener('click', () => {
                const page = normalizeUrl(btn.dataset.page);
                setDone(page, !isDone(page));
            });
        });
    });

    document.addEventListener('cmh:progresschange', function () {
        refreshNavbarPill();
        refreshSidebar();
    });
})();
