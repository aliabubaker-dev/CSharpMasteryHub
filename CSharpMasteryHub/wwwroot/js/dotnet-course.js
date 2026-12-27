/* ============================================================
   C# MASTERY HUB — STEP-BY-STEP COURSE PROGRESSION
   Lessons unlock in order after the learner completes the lesson
   and passes its short check. Progress is saved in this browser.
   ============================================================ */
(function () {
    'use strict';

    const KEY = 'cmhDotNetCourseV2';
    const OLD_KEY = 'cmhDotNetCourse';

    function readStore() {
        try {
            const current = JSON.parse(localStorage.getItem(KEY) || 'null');
            if (current && !Array.isArray(current)) return current;

            // Keep the old read markers, but require the new lesson tests to unlock lessons.
            const oldDone = JSON.parse(localStorage.getItem(OLD_KEY) || '[]');
            return oldDone.reduce((result, id) => {
                result[id] = { completed: true, passed: false };
                return result;
            }, {});
        } catch (_) {
            return {};
        }
    }

    function writeStore(status) {
        try { localStorage.setItem(KEY, JSON.stringify(status)); } catch (_) { }
    }

    function isUnlocked(modules, index, status) {
        if (index === 0) return true;
        const previousId = modules[index - 1].dataset.moduleId;
        return Boolean(status[previousId] && status[previousId].passed);
    }

    function renderProgress() {
        const modules = Array.from(document.querySelectorAll('.dnc-module[data-module-id]'));
        const status = readStore();
        const passedCount = modules.filter(module => status[module.dataset.moduleId]?.passed).length;
        const pct = modules.length ? Math.round(passedCount / modules.length * 100) : 0;

        modules.forEach((module, index) => {
            const id = module.dataset.moduleId;
            const lesson = status[id] || {};
            const unlocked = isUnlocked(modules, index, status);
            const locked = !unlocked;
            const passed = Boolean(lesson.passed);
            const complete = Boolean(lesson.completed);

            module.classList.toggle('is-locked', locked);
            module.classList.toggle('is-done', passed);

            const lockMessage = module.querySelector('.dnc-lock-message');
            if (lockMessage) lockMessage.hidden = !locked;

            const content = module.querySelector('.dnc-lesson-content');
            if (content) content.hidden = locked;

            const completeButton = module.querySelector('[data-complete-lesson]');
            if (completeButton) {
                completeButton.disabled = locked || passed;
                completeButton.setAttribute('aria-pressed', complete ? 'true' : 'false');
                completeButton.innerHTML = passed
                    ? '<i class="fas fa-circle-check me-2"></i>Lesson complete — test passed'
                    : complete
                        ? '<i class="fas fa-circle-check me-2"></i>Lesson finished — take the test above'
                        : '<i class="fas fa-circle-check me-2"></i>I finished this lesson';
            }

            const test = module.querySelector('[data-lesson-test]');
            if (test) test.hidden = locked || !complete || passed;

            const tocItem = document.querySelector('.dnc-toc li[data-toc="' + id + '"]');
            const tocLink = tocItem?.querySelector('a');
            if (tocItem) {
                tocItem.classList.toggle('done', passed);
                tocItem.classList.toggle('locked', locked);
            }
            if (tocLink) {
                tocLink.setAttribute('aria-disabled', locked ? 'true' : 'false');
                tocLink.tabIndex = locked ? -1 : 0;
            }

            const mobileOption = document.querySelector('#dncMobileJump option[value="' + id + '"]');
            if (mobileOption) mobileOption.disabled = locked;

            const nextLink = module.querySelector('.dnc-module-next a[href^="#m"]');
            if (nextLink) {
                const nextModule = document.querySelector(nextLink.getAttribute('href'));
                const nextIndex = modules.indexOf(nextModule);
                const nextLocked = nextIndex > -1 && !isUnlocked(modules, nextIndex, status);
                nextLink.setAttribute('aria-disabled', nextLocked ? 'true' : 'false');
                nextLink.tabIndex = nextLocked ? -1 : 0;
                nextLink.classList.toggle('is-locked-link', nextLocked);
            }
        });

        document.querySelectorAll('.dnc-sidebar-pct').forEach(el => { el.textContent = pct + '%'; });
        document.querySelectorAll('.dnc-sidebar-bar').forEach(el => {
            el.style.width = pct + '%';
            el.setAttribute('aria-valuenow', String(pct));
        });
        const heroBar = document.getElementById('dncHeroBar');
        if (heroBar) {
            heroBar.style.width = pct + '%';
            heroBar.setAttribute('aria-valuenow', String(pct));
        }
        const label = document.getElementById('dncHeroProgressText');
        if (label) label.textContent = passedCount + ' of ' + modules.length + ' lessons passed (' + pct + '%)';
    }

    function bindCompletion() {
        document.querySelectorAll('[data-complete-lesson]').forEach(button => {
            button.addEventListener('click', () => {
                const status = readStore();
                const id = button.dataset.completeLesson;
                if (status[id]?.passed) return;
                status[id] = { ...(status[id] || {}), completed: true, passed: false };
                writeStore(status);
                renderProgress();
                const test = document.querySelector('#' + id + ' [data-lesson-test]');
                test?.scrollIntoView({ behavior: 'smooth', block: 'center' });
            });
        });
    }

    function bindLessonTests() {
        document.querySelectorAll('.dnc-module[data-module-id]').forEach(module => {
            const test = module.querySelector('[data-lesson-test]');
            if (!test) return;

            const questions = Array.from(test.querySelectorAll('.dnc-lesson-question'));
            const result = test.querySelector('[data-test-result]');
            const retry = test.querySelector('[data-test-retry]');
            const passNeeded = Number(test.dataset.passNeeded) || questions.length;
            let score = 0;
            let answered = 0;

            function resetTest() {
                score = 0;
                answered = 0;
                questions.forEach(question => {
                    delete question.dataset.answered;
                    question.querySelectorAll('.dnc-lesson-option').forEach(option => {
                        option.disabled = false;
                        option.classList.remove('correct', 'wrong');
                    });
                    const explanation = question.querySelector('.dnc-lesson-explain');
                    if (explanation) explanation.classList.remove('show');
                });
                if (result) {
                    result.textContent = '';
                    result.classList.remove('passed', 'failed');
                }
                if (retry) retry.hidden = true;
            }

            questions.forEach(question => {
                const correctIndex = Number(question.dataset.correct);
                question.querySelectorAll('.dnc-lesson-option').forEach((option, index) => {
                    option.addEventListener('click', () => {
                        if (question.dataset.answered) return;
                        question.dataset.answered = 'true';
                        answered++;
                        if (index === correctIndex) {
                            score++;
                            option.classList.add('correct');
                        } else {
                            option.classList.add('wrong');
                            question.querySelectorAll('.dnc-lesson-option')[correctIndex]?.classList.add('correct');
                        }
                        question.querySelectorAll('.dnc-lesson-option').forEach(button => { button.disabled = true; });
                        question.querySelector('.dnc-lesson-explain')?.classList.add('show');

                        if (answered !== questions.length) return;

                        const passed = score >= passNeeded;
                        const status = readStore();
                        const id = module.dataset.moduleId;
                        status[id] = { ...(status[id] || {}), completed: true, passed };
                        writeStore(status);

                        if (result) {
                            result.textContent = passed
                                ? 'You passed! ' + score + ' of ' + questions.length + ' correct. The next lesson is now unlocked.'
                                : 'You got ' + score + ' of ' + questions.length + '. Review the answers, then try again. You need ' + passNeeded + ' correct to pass.';
                            result.classList.toggle('passed', passed);
                            result.classList.toggle('failed', !passed);
                        }
                        if (retry) retry.hidden = passed;
                        renderProgress();
                    });
                });
            });

            retry?.addEventListener('click', resetTest);
        });
    }

    function bindCopy() {
        document.querySelectorAll('.dnc-copy-btn').forEach(button => {
            button.addEventListener('click', async () => {
                const wrap = button.closest('.dnc-code-wrap');
                const code = wrap?.querySelector('pre code');
                if (!code) return;
                try {
                    const lines = code.querySelectorAll('.vs-line');
                    const copyText = lines.length
                        ? Array.from(lines).map(line => line.querySelector('.vs-code')?.textContent || '').join('\n')
                        : code.textContent;
                    await navigator.clipboard.writeText(copyText);
                    const original = button.innerHTML;
                    button.innerHTML = '<i class="fas fa-check me-1"></i>Copied';
                    window.setTimeout(() => { button.innerHTML = original; }, 1600);
                } catch (_) {
                    const range = document.createRange();
                    range.selectNodeContents(code);
                    const selection = window.getSelection();
                    selection?.removeAllRanges();
                    selection?.addRange(range);
                }
            });
        });
    }

    function bindNavigation() {
        const select = document.getElementById('dncMobileJump');
        if (select) {
            select.addEventListener('change', () => {
                const target = document.getElementById(select.value);
                if (target && !target.classList.contains('is-locked')) {
                    target.scrollIntoView({ behavior: 'smooth', block: 'start' });
                }
            });
        }

        document.querySelectorAll('.dnc-toc a[href^="#m"], .dnc-module-next a[href^="#m"]').forEach(link => {
            link.addEventListener('click', event => {
                const target = document.querySelector(link.getAttribute('href'));
                if (target?.classList.contains('is-locked')) {
                    event.preventDefault();
                    target.querySelector('.dnc-lock-message')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
                }
            });
        });

        const links = Array.from(document.querySelectorAll('.dnc-toc a[href^="#"]'));
        if ('IntersectionObserver' in window && links.length) {
            const observer = new IntersectionObserver(entries => {
                entries.forEach(entry => {
                    if (!entry.isIntersecting) return;
                    links.forEach(link => link.classList.toggle('active', link.getAttribute('href') === '#' + entry.target.id));
                    if (select) select.value = entry.target.id;
                });
            }, { rootMargin: '-120px 0px -65% 0px', threshold: 0 });
            document.querySelectorAll('.dnc-module').forEach(module => observer.observe(module));
        }
    }

    function bindFinalQuiz() {
        const quiz = document.getElementById('dncQuizQuestions');
        if (!quiz) return;
        let score = 0;
        const total = quiz.querySelectorAll('.dnc-quiz-q').length;
        let answered = 0;

        function resetQuiz() {
            answered = 0;
            score = 0;
            quiz.querySelectorAll('.dnc-quiz-q').forEach(question => {
                delete question.dataset.answered;
                question.querySelectorAll('.dnc-option').forEach(button => {
                    button.disabled = false;
                    button.classList.remove('correct', 'wrong');
                });
                question.querySelector('.dnc-explain')?.classList.remove('show');
            });
            const result = document.getElementById('dncQuizResult');
            if (result) result.style.display = 'none';
        }

        function updateResult() {
            const result = document.getElementById('dncQuizResult');
            if (!result) return;
            result.innerHTML = '<span><strong>' + score + ' / ' + total + ' correct</strong> · ' +
                (answered < total ? answered + ' of ' + total + ' answered' : (score === total ? 'Perfect! Great work.' : 'Review the explanations, then try again.')) +
                '</span><button type="button" class="dnc-done-btn" id="dncQuizReset"><i class="fas fa-rotate-right me-2"></i>Retry quiz</button>';
            result.style.display = 'flex';
            document.getElementById('dncQuizReset')?.addEventListener('click', resetQuiz);
        }

        quiz.querySelectorAll('.dnc-quiz-q').forEach(question => {
            const correct = Number(question.dataset.correct);
            question.querySelectorAll('.dnc-option').forEach((button, index) => {
                button.addEventListener('click', () => {
                    if (question.dataset.answered) return;
                    question.dataset.answered = 'true';
                    answered++;
                    if (index === correct) {
                        score++;
                        button.classList.add('correct');
                    } else {
                        button.classList.add('wrong');
                        question.querySelectorAll('.dnc-option')[correct]?.classList.add('correct');
                    }
                    question.querySelectorAll('.dnc-option').forEach(option => { option.disabled = true; });
                    question.querySelector('.dnc-explain')?.classList.add('show');
                    updateResult();
                });
            });
        });

        document.getElementById('dncQuizRetryTop')?.addEventListener('click', resetQuiz);
    }

    function bindGlossary() {
        const input = document.getElementById('dncGlossaryFilter');
        if (!input) return;
        input.addEventListener('input', () => {
            const term = input.value.trim().toLowerCase();
            document.querySelectorAll('.dnc-gloss-item').forEach(item => {
                item.style.display = !term || item.textContent.toLowerCase().includes(term) ? '' : 'none';
            });
        });
    }

    function bindReadingBar() {
        const bar = document.getElementById('dncReadingBar');
        if (!bar) return;
        bar.style.display = 'block';
        window.addEventListener('scroll', () => {
            const scrollable = document.documentElement.scrollHeight - window.innerHeight;
            bar.style.width = (scrollable > 0 ? (window.scrollY / scrollable) * 100 : 0) + '%';
        }, { passive: true });
    }

    document.addEventListener('DOMContentLoaded', () => {
        bindCompletion();
        bindLessonTests();
        bindCopy();
        bindNavigation();
        bindFinalQuiz();
        bindGlossary();
        bindReadingBar();
        renderProgress();
    });
})();
