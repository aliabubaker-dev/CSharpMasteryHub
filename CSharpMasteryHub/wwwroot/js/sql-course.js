/* ============================================================
   C# MASTERY HUB — GATED SQL SERVER MASTERY COURSE
   Practice-first progression: a module stays locked until its
   practice tasks are passed AND the learner confirms them.
   ============================================================ */
(function () {
    'use strict';

    const KEY = 'cmhSqlCourse';
    const rules = JSON.parse(document.getElementById('sqlCourseRules')?.textContent || '{}');
    const modules = Array.from(document.querySelectorAll('.sqlc-module[data-module-id]'));
    const ids = modules.map(m => m.dataset.moduleId);

    let state = {};
    try { state = JSON.parse(localStorage.getItem(KEY) || '{}') || {}; } catch (_) { state = {}; }

    function save() {
        try { localStorage.setItem(KEY, JSON.stringify(state)); } catch (_) { }
    }

    function ensure(moduleId) {
        if (!state[moduleId]) state[moduleId] = { tasks: {}, passed: false };
        if (!state[moduleId].tasks) state[moduleId].tasks = {};
        return state[moduleId];
    }

    function currentIndex() {
        let i = 0;
        while (i < modules.length && state[ids[i]] && state[ids[i]].passed === true) i++;
        return i;
    }

    function toast(message, warn) {
        let el = document.getElementById('sqlcToast');
        if (!el) {
            el = document.createElement('div');
            el.id = 'sqlcToast';
            el.className = 'sqlc-toast';
            el.setAttribute('role', 'status');
            document.body.appendChild(el);
        }
        el.className = 'sqlc-toast show' + (warn ? ' warn' : '');
        el.innerHTML = (warn ? '<i class="fas fa-lock me-2"></i>' : '<i class="fas fa-circle-check me-2"></i>') + message;
        clearTimeout(el._t);
        el._t = setTimeout(() => el.classList.remove('show'), 3200);
    }

    function normalizeSql(text) {
        return String(text || '')
            .replace(/[\u2018\u2019]/g, "'")
            .replace(/[\u201C\u201D]/g, '"')
            .split('\n')
            .map(line => line.replace(/--.*$/, ''))
            .join('\n')
            .replace(/\[|\]|`/g, '')
            .replace(/\s+/g, ' ')
            .trim();
    }

    function renderGates() {
        const cur = currentIndex();
        const total = modules.length;
        const passedCount = modules.filter(m => state[m.dataset.moduleId]?.passed === true).length;
        const pct = total ? Math.round(passedCount / total * 100) : 0;

        modules.forEach((mod, idx) => {
            const id = mod.dataset.moduleId;
            const passed = state[id]?.passed === true;
            const locked = idx > cur;
            const isCurrent = idx === cur && !passed;

            mod.classList.toggle('locked', locked);
            mod.classList.toggle('passed', passed);
            mod.classList.toggle('current', isCurrent);
            mod.setAttribute('aria-hidden', locked ? 'true' : 'false');

            const pill = mod.querySelector('.sqlc-state-pill');
            if (pill) {
                pill.innerHTML = passed
                    ? '<i class="fas fa-check me-1"></i>Confirmed'
                    : (locked
                        ? '<i class="fas fa-lock me-1"></i>Locked'
                        : '<i class="fas fa-pen me-1"></i>Practice to unlock');
            }

            const tocItem = document.querySelector('.sqlc-toc li[data-toc="' + id + '"]');
            if (tocItem) {
                tocItem.classList.toggle('locked', locked);
                tocItem.classList.toggle('passed', passed);
                tocItem.classList.toggle('current', isCurrent);
                const icon = tocItem.querySelector('.sqlc-toc-icon');
                if (icon) icon.innerHTML = passed
                    ? '<i class="fas fa-check sqlc-toc-pass"></i>'
                    : (locked ? '<i class="fas fa-lock sqlc-toc-lock"></i>' : '<i class="fas fa-pen sqlc-toc-lock"></i>');
            }

            const option = document.querySelector('#sqlcMobileJump option[value="' + id + '"]');
            if (option) {
                option.disabled = locked;
                option.textContent = (passed ? '✓ ' : (locked ? '🔒 ' : '')) + (idx + 1) + '. ' + mod.dataset.title;
            }
        });

        document.querySelectorAll('.sqlc-hero-bar, .sqlc-sidebar-bar').forEach(bar => {
            bar.style.width = pct + '%';
            bar.setAttribute('aria-valuenow', String(pct));
        });
        document.querySelectorAll('.sqlc-sidebar-pct').forEach(el => { el.textContent = pct + '%'; });
        const count = document.getElementById('sqlcHeroCount');
        if (count) count.textContent = passedCount + ' of ' + total + ' modules confirmed (' + pct + '%)';

        const finish = document.getElementById('sqlcFinish');
        if (finish) finish.classList.toggle('show', passedCount === total);

        restoreModuleState();
    }

    function restoreModuleState() {
        modules.forEach(mod => {
            const id = mod.dataset.moduleId;
            const saved = state[id] || {};
            const rec = saved.tasks || {};

            mod.querySelectorAll('.sqlc-task[data-task-id]').forEach(task => {
                const tid = task.dataset.taskId;
                const rule = rules[tid];
                if (!rule) return;
                const passed = rec[tid] === true;
                task.classList.toggle('task-passed', passed);

                if (rule.type === 'choice') {
                    const options = Array.from(task.querySelectorAll('.sqlc-option'));
                    options.forEach((btn, i) => {
                        btn.classList.remove('correct', 'wrong');
                        if (passed && i === rule.correctIndex) btn.classList.add('correct');
                    });
                    const fb = task.querySelector('.sqlc-feedback');
                    if (passed && fb) {
                        fb.className = 'sqlc-feedback ok show';
                        fb.innerHTML = '<i class="fas fa-check me-2"></i>' + rule.explanation;
                    }
                } else {
                    const editor = task.querySelector('.sqlc-sql-editor');
                    if (editor && saved[tid + '_sql']) editor.value = saved[tid + '_sql'];
                    const fb = task.querySelector('.sqlc-feedback');
                    if (passed && fb) {
                        fb.className = 'sqlc-feedback ok show';
                        fb.innerHTML = '<i class="fas fa-check me-2"></i>Practice passed. Your SQL met every requirement.';
                    }
                }
            });
            refreshConfirm(mod);
        });
    }

    function refreshConfirm(mod) {
        const id = mod.dataset.moduleId;
        const rec = ensure(id);
        const tasks = Array.from(mod.querySelectorAll('.sqlc-task[data-task-id]'));
        const passedTasks = tasks.filter(t => rec.tasks[t.dataset.taskId] === true).length;
        const allPassed = tasks.length > 0 && passedTasks === tasks.length;
        const meter = mod.querySelector('.sqlc-lab-meter');
        if (meter) meter.textContent = 'Practice checks passed: ' + passedTasks + ' / ' + tasks.length;

        const box = mod.querySelector('.sqlc-confirm-box');
        if (!box) return;
        const check = box.querySelector('.sqlc-confirm-check');
        const btn = box.querySelector('.sqlc-confirm-btn');
        const already = rec.passed === true;

        if (already) {
            if (check) { check.checked = true; check.disabled = true; }
            if (btn) {
                btn.disabled = true;
                btn.classList.add('done');
                btn.innerHTML = '<i class="fas fa-check me-2"></i>Confirmed — next module unlocked';
            }
        } else {
            if (check) check.disabled = !allPassed;
            if (btn) {
                btn.classList.remove('done');
                btn.disabled = !(allPassed && check && check.checked);
            }
        }
    }

    function checkSqlTask(task, rule) {
        const editor = task.querySelector('.sqlc-sql-editor');
        const raw = editor ? editor.value : '';
        const clean = normalizeSql(raw);
        const passedMust = (rule.must || []).map(pattern => {
            try { return new RegExp(pattern, 'i').test(clean); } catch (_) { return true; }
        });
        const passedForbid = (rule.forbid || []).map(pattern => {
            try { return !new RegExp(pattern, 'i').test(clean); } catch (_) { return true; }
        });
        const ok = clean.length > 0 && passedMust.every(Boolean) && passedForbid.every(Boolean);

        const list = document.createElement('ul');
        list.className = 'sqlc-checklist';
        (rule.must || []).forEach((pattern, i) => {
            const li = document.createElement('li');
            li.className = passedMust[i] ? 'pass' : 'fail';
            li.innerHTML = '<i class="fas fa-' + (passedMust[i] ? 'circle-check' : 'circle-xmark') + '"></i>' +
                (passedMust[i] ? 'Requirement met' : 'Missing: ' + friendlyRequirement(pattern));
            list.appendChild(li);
        });
        (rule.forbid || []).forEach((pattern, i) => {
            const li = document.createElement('li');
            li.className = passedForbid[i] ? 'pass' : 'fail';
            li.innerHTML = '<i class="fas fa-' + (passedForbid[i] ? 'circle-check' : 'circle-xmark') + '"></i>' +
                (passedForbid[i] ? 'No unsafe command used' : 'Remove the forbidden command (' + pattern.replace(/\\/g, '') + ')');
            list.appendChild(li);
        });

        const fb = task.querySelector('.sqlc-feedback');
        if (fb) {
            fb.className = 'sqlc-feedback show ' + (ok ? 'ok' : 'err');
            fb.innerHTML = ok
                ? '<i class="fas fa-check me-2"></i><strong>Practice passed!</strong> Your query meets every requirement.'
                : '<i class="fas fa-triangle-exclamation me-2"></i><strong>' + (rule.feedback || 'Not quite yet.') + '</strong>';
            fb.appendChild(list);
        }

        const mod = task.closest('.sqlc-module');
        const moduleId = mod.dataset.moduleId;
        const rec = ensure(moduleId);
        rec[task.dataset.taskId + '_sql'] = raw;
        task.classList.toggle('task-passed', ok);
        if (ok) rec.tasks[task.dataset.taskId] = true;
        else delete rec.tasks[task.dataset.taskId];
        save();
        refreshConfirm(mod);
        if (ok) toast('Practice check passed!');
        return ok;
    }

    function friendlyRequirement(pattern) {
        const guesses = [
            [/\bCREATE\s+DATABASE/i, 'CREATE DATABASE statement'],
            [/\bTrainingDB\b/, 'database name TrainingDB'],
            [/\bCREATE\s+TABLE\s+Products/i, 'CREATE TABLE Products'],
            [/\bProductId\b/, 'ProductId column'],
            [/\bName\b/, 'Name column'],
            [/\bPrice\b/, 'Price column'],
            [/\bCHECK/i, 'a CHECK constraint'],
            [/\bINSERT\s+INTO\s+Users/i, 'INSERT INTO Users'],
            [/\bVALUES\b/, 'VALUES keyword'],
            [/'Nora'/, "Name = 'Nora'"],
            [/'Alex'/, "City = 'Alex'"],
            [/\b28\b/, 'Age = 28'],
            [/@example/, 'the email address'],
            [/\bProductId\b/, 'ProductId INT ... PRIMARY KEY'],
            [/\bNVARCHAR\b/, 'an NVARCHAR column'],
            [/\bDECIMAL\b/, 'a DECIMAL(10,2) column'],
            [/\bIDENTITY\b/, 'IDENTITY(1,1)'],
            [/\bOrderDate\b/, 'the OrderDate column'],
            [/\bIX_Orders_OrderDate\b/, 'index name IX_Orders_OrderDate'],
            [/\bNONCLUSTERED\b/, 'a NONCLUSTERED INDEX'],
            [/\bFK_Orders_Users\b/, 'constraint name FK_Orders_Users'],
            [/\bTotalSpent\b/, 'a TotalSpent alias'],
            [/\bWHERE\b/, 'a WHERE clause'],
            [/City\s*=\s*'Cairo'/, "City = 'Cairo'"],
            [/Age\s*>=\s*25/, 'Age >= 25'],
            [/ORDER\s+BY\s+Age\s+DESC/i, 'ORDER BY Age DESC'],
            [/\bUPDATE\s+Orders\b/i, 'UPDATE Orders'],
            [/SET\s+Status\s*=\s*'Shipped'/i, "SET Status = 'Shipped'"],
            [/OrderId\s*=\s*101/, 'WHERE OrderId = 101'],
            [/\bCASE\b/, 'CASE expression'],
            [/WHEN\s+Age\s*>=\s*18/i, 'WHEN Age >= 18'],
            [/'Adult'/, "'Adult'"],
            [/'Minor'/, "'Minor'"],
            [/AS\s+AgeGroup/i, 'AS AgeGroup'],
            [/\bJOIN\s+Orders\b/i, 'a JOIN with Orders'],
            [/\bON\b/, 'an ON clause'],
            [/\bGROUP\s+BY\b/i, 'GROUP BY'],
            [/\bHAVING\b/i, 'HAVING'],
            [/\bFOREIGN\s+KEY/i, 'FOREIGN KEY'],
            [/\bREFERENCES\s+Users/i, 'REFERENCES Users(UserId)'],
            [/\bINDEX\b/, 'CREATE INDEX'],
            [/\bINCLUDE\b/, 'INCLUDE (Total)'],
            [/\bBEGIN\s+TRAN/i, 'BEGIN TRANSACTION'],
            [/\bCOMMIT\b/, 'COMMIT'],
            [/\bBACKUP\s+DATABASE/i, 'BACKUP DATABASE'],
            [/\bTO\s+DISK\b/i, 'TO DISK'],
            [/\.bak/i, 'a .bak file path']
        ];
        for (const [re, label] of guesses) if (re.test(pattern)) return label;
        return 'required SQL clause (' + pattern.replace(/\\/g, '') + ')';
    }

    function navigateTo(moduleId) {
        const idx = ids.indexOf(moduleId);
        if (idx === -1) return;
        const cur = currentIndex();
        if (idx > cur) {
            const blocker = ids[cur];
            const num = cur + 1;
            toast('Module ' + (idx + 1) + ' is locked. Pass the practice in Module ' + num + ' first.', true);
            const target = document.getElementById(blocker);
            if (target) {
                history.replaceState(null, '', '#' + blocker);
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
                setTimeout(() => {
                    const lab = target.querySelector('.sqlc-lab');
                    if (lab) lab.scrollIntoView({ behavior: 'smooth', block: 'center' });
                }, 350);
            }
            return;
        }
        const target = document.getElementById(moduleId);
        if (target) target.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    function bindEvents() {
        // Choice questions
        document.querySelectorAll('.sqlc-task[data-task-id]').forEach(task => {
            const tid = task.dataset.taskId;
            const rule = rules[tid];
            if (!rule) return;

            if (rule.type === 'choice') {
                const options = Array.from(task.querySelectorAll('.sqlc-option'));
                options.forEach((btn, idx) => {
                    btn.addEventListener('click', () => {
                        const correct = idx === rule.correctIndex;
                        options.forEach((o, i) => {
                            o.classList.remove('correct', 'wrong');
                            if (i === rule.correctIndex) o.classList.add('correct');
                            else if (i === idx) o.classList.add('wrong');
                        });
                        const fb = task.querySelector('.sqlc-feedback');
                        if (fb) {
                            fb.className = 'sqlc-feedback show ' + (correct ? 'ok' : 'err');
                            fb.innerHTML = '<i class="fas fa-' + (correct ? 'check' : 'triangle-exclamation') + ' me-2"></i>' +
                                (correct ? '<strong>Correct!</strong> ' : '<strong>Not quite — try again.</strong> ') + rule.explanation;
                        }
                        const mod = task.closest('.sqlc-module');
                        const rec = ensure(mod.dataset.moduleId);
                        if (correct) {
                            task.classList.add('task-passed');
                            rec.tasks[tid] = true;
                            save();
                            refreshConfirm(mod);
                            toast('Concept check passed!');
                        }
                    });
                });
            } else {
                const checkBtn = task.querySelector('.sqlc-btn-check');
                if (checkBtn) checkBtn.addEventListener('click', () => checkSqlTask(task, rule));

                const hintBtn = task.querySelector('.sqlc-btn-hint');
                if (hintBtn) hintBtn.addEventListener('click', () => {
                    const fb = task.querySelector('.sqlc-feedback');
                    if (fb) {
                        fb.className = 'sqlc-feedback hint show';
                        fb.innerHTML = '<i class="fas fa-lightbulb me-2"></i>' + rule.hint;
                    }
                });

                const solBtn = task.querySelector('.sqlc-btn-solution');
                const solEl = task.querySelector('.sqlc-solution');
                if (solBtn && solEl) solBtn.addEventListener('click', () => solEl.classList.toggle('show'));
            }
        });

        // Confirmation gate
        document.querySelectorAll('.sqlc-confirm-box').forEach(box => {
            const mod = box.closest('.sqlc-module');
            const check = box.querySelector('.sqlc-confirm-check');
            const btn = box.querySelector('.sqlc-confirm-btn');
            if (check) check.addEventListener('change', () => refreshConfirm(mod));
            if (btn) btn.addEventListener('click', () => {
                const id = mod.dataset.moduleId;
                const idx = ids.indexOf(id);
                if (idx !== currentIndex()) {
                    toast('Finish and confirm the current module first.', true);
                    return;
                }
                const rec = ensure(id);
                const tasks = Array.from(mod.querySelectorAll('.sqlc-task[data-task-id]'));
                if (!tasks.every(t => rec.tasks[t.dataset.taskId] === true) || !check.checked) {
                    toast('Pass every practice task and confirm first.', true);
                    return;
                }
                rec.passed = true;
                rec.at = new Date().toISOString();
                save();
                renderGates();
                if (idx + 1 < ids.length) {
                    toast('Module ' + (idx + 1) + ' confirmed! Module ' + (idx + 2) + ' is now unlocked.');
                    const next = document.getElementById(ids[idx + 1]);
                    if (next) next.scrollIntoView({ behavior: 'smooth', block: 'start' });
                } else {
                    toast('All 12 modules confirmed — you completed SQL Server Mastery!');
                    const finish = document.getElementById('sqlcFinish');
                    if (finish) finish.scrollIntoView({ behavior: 'smooth', block: 'center' });
                }
            });
        });

        // Locked navigation gates
        document.querySelectorAll('.sqlc-toc a[href^="#"], .sqlc-next-btn').forEach(link => {
            link.addEventListener('click', e => {
                const href = link.getAttribute('href') || '';
                const id = href.replace('#', '');
                if (ids.indexOf(id) !== -1) {
                    e.preventDefault();
                    navigateTo(id);
                }
            });
        });

        const jump = document.getElementById('sqlcMobileJump');
        if (jump) {
            modules.forEach((mod, idx) => {
                const opt = document.createElement('option');
                opt.value = mod.dataset.moduleId;
                opt.textContent = (idx + 1) + '. ' + mod.dataset.title;
                jump.appendChild(opt);
            });
            jump.addEventListener('change', () => navigateTo(jump.value));
        }

        document.querySelectorAll('.sqlc-unlock-jump').forEach(btn => {
            btn.addEventListener('click', () => navigateTo(btn.dataset.target));
        });

        window.addEventListener('hashchange', () => {
            const id = location.hash.replace('#', '');
            if (ids.indexOf(id) !== -1) navigateTo(id);
        });

        // Copy buttons
        document.querySelectorAll('.sqlc-copy').forEach(btn => {
            btn.addEventListener('click', async () => {
                const wrap = btn.closest('.sqlc-code');
                const code = wrap ? wrap.querySelector('pre code') : null;
                if (!code) return;
                try {
                    await navigator.clipboard.writeText(code.textContent);
                    const old = btn.innerHTML;
                    btn.innerHTML = '<i class="fas fa-check me-1"></i>Copied';
                    setTimeout(() => { btn.innerHTML = old; }, 1500);
                } catch (_) { }
            });
        });

        // Reset
        const reset = document.getElementById('sqlcResetBtn');
        if (reset) reset.addEventListener('click', () => {
            if (window.confirm('Reset ALL SQL Server course progress and practice answers?')) {
                localStorage.removeItem(KEY);
                location.reload();
            }
        });

        // Reading bar
        const bar = document.getElementById('sqlcReadingBar');
        if (bar) {
            bar.style.display = 'block';
            window.addEventListener('scroll', () => {
                const scrollable = document.documentElement.scrollHeight - window.innerHeight;
                bar.style.width = (scrollable > 0 ? (window.scrollY / scrollable) * 100 : 0) + '%';
            }, { passive: true });
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        bindEvents();
        renderGates();
        if (location.hash) {
            const id = location.hash.replace('#', '');
            if (ids.indexOf(id) !== -1) setTimeout(() => navigateTo(id), 120);
        }
    });
})();
