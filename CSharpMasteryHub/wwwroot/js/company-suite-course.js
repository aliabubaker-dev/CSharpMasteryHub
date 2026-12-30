/* Company Operations Suite: confirm every line, then pass a hard shuffled check. */
(function () {
    'use strict';

    const TOPIC = 'CompanySuite';
    const STORE_KEY = 'cmhCompanySuiteCourseV2';
    const PASS_MARK = 2;

    const checks = [
        [
            ['You forget await _db.SaveChangesAsync() in OnPostAsync. What happens?', ['The employee is not inserted into SQL Server, even though the page redirects', 'EF Core saves the row automatically when the object is created', 'The first migration runs again and rebuilds the table'], 2, 'Adding an object to a DbSet only tracks it in memory. SaveChangesAsync is what sends the INSERT to SQL Server.'],
            ['Why must EmployeeInput be a separate class from Employee?', ['It limits which fields a form can set, so Id and IsActive cannot be changed by a visitor', 'Because a class library cannot use the same namespace twice', 'It makes SQL Server create two tables for each employee'], 0, 'Binding straight to the entity would let anyone post extra fields such as IsActive=false.'],
            ['Why does the local connection string use Trusted_Connection=True?', ['It uses your Windows login so no database password is stored in source code', 'It allows anonymous visitors to edit the database', 'It removes the need to create CompanySuiteDb in SSMS'], 1, 'Windows authentication is the safe default for local development with SQL Server.']
        ],
        [
            ['Why is Status="Pending" set in server code instead of coming from a hidden form field?', ['A visitor could otherwise post Status=Approved and approve their own leave', 'EF Core cannot save strings that came from a form', 'DateOnly requires the word Pending to be present'], 1, 'Never trust status or role fields submitted by a browser; the server owns workflow state.'],
            ['What happens if you delete Include(r => r.Employee) from the list query?', ['Rows still load, but the employee name in the table renders blank', 'SQL Server deletes the Employees table', 'The page fails to compile because Include is mandatory'], 2, 'Navigation properties are not loaded unless you ask for them with Include.'],
            ['Why does OnPostApproveAsync check if (request.Status == "Pending")?', ['It stops the same request from being approved twice or changed after a decision', 'SQL Server only allows one UPDATE per second', 'It checks that the end date is valid'], 0, 'State guards keep repeated or out-of-order POST requests harmless.']
        ],
        [
            ['Why filter with Where(t => t.WorkDate >= From && t.WorkDate <= To) instead of loading every entry into C#?', ['SQL Server returns only the chosen rows, keeping the page fast as years of data pile up', 'C# cannot compare DateOnly values', 'It prevents duplicate primary keys in TimeEntries'], 0, 'Filtering in SQL pushes the work to the database and shrinks the result set.'],
            ['Why put TimeEntryRules.IsValidTimes in Application instead of directly inside the Razor page?', ['Both the page and an automatic test can run the exact same rule', 'Razor Pages do not support if statements', 'EF Core requires all rules to live in Infrastructure'], 2, 'Shared rule code means the test checks the very logic the page uses.'],
            ['If you remove await _db.SaveChangesAsync() from OnPostAsync, what changes?', ['No time entry reaches SQL Server even though the page redirects', 'The entry is saved with zero hours', 'The date range filter stops accepting dates'], 1, 'Tracking an entity is not the same as saving it; SaveChangesAsync commits the INSERT.']
        ],
        [
            ['Why does CandidateRules.IsAllowed(status) reject unknown status strings?', ['A crafted POST could otherwise write arbitrary text into Status and bypass the hiring steps', 'SQL Server only accepts status strings of three characters', 'It stops candidates from having an email address'], 2, 'Whitelisting values protects the workflow from unexpected browser input.'],
            ['Why check Employees.AnyAsync(e => e.WorkEmail == candidate.Email) before hiring?', ['To avoid creating a duplicate employee record for someone already in HR', 'Because EmailAddress validation cannot run on the server', 'To close the job opening automatically'], 1, 'Hiring must not create two employee rows for the same person.'],
            ['Why keep the Candidate row after creating the Employee?', ['The application history stays available to HR after the hire', 'EF Core deletes parent rows automatically', 'The job opening needs the candidate password'], 0, 'Keeping history lets HR review how a hire happened without losing records.']
        ],
        [
            ['Why add HasIndex(a => a.AssetTag).IsUnique() in OnModelCreating?', ['SQL Server rejects duplicate tags even if two staff submit the same tag at the same moment', 'It automatically assigns an employee to every new asset', 'It turns AssetTag into a foreign key to Employees'], 1, 'An application-level check is helpful, but a database unique index is the final guard.'],
            ['Why does OnPostAssignAsync check asset.Status != "Available" first?', ['To stop an asset that someone already holds from being assigned twice', 'Because a nullable int cannot be saved twice', 'To hide the asset from the asset list'], 0, 'Status guards prevent two employees from being recorded as holding one laptop.'],
            ['What else must OnPostReturnAsync do besides setting Status = "Available"?', ['Clear AssignedEmployeeId, or the item still appears assigned to the previous person', 'Delete the asset row so its tag can be reused', 'Create a new Employee record'], 2, 'Both the status and the assignment field describe the same real-world state.']
        ],
        [
            ['Why use decimal for EstimatedCost instead of double?', ['Decimal represents money accurately; double can produce rounding errors such as 49.989999', 'Double cannot be used inside an input model', 'Decimal is the only numeric type SQL Server can store'], 0, 'Financial amounts should use decimal, never floating-point binary types.'],
            ['Why does OnPostDecideAsync check request.Status != "Pending"?', ['So a request cannot be approved twice or altered after a decision', 'So the estimated cost can be edited later', 'Because only Pending requests have an Id'], 2, 'A one-time decision guard keeps repeated POSTs from overwriting history.'],
            ['Why save a DecisionNote in its own column?', ['It explains why a manager approved or declined the request when reviewed later', 'It replaces the Status column', 'It stores the requester password'], 1, 'A short note gives context that a status word alone cannot provide.']
        ],
        [
            ['Why save the PDF as Path.GetRandomFileName() + ".pdf" instead of the visitor file name?', ['Random names prevent uploads from overwriting each other and stop visitors from guessing saved names', 'SQL Server only accepts names shorter than eight characters', 'It makes the PDF download faster'], 2, 'User-supplied file names can collide or contain unsafe characters.'],
            ['Why keep PrivatePolicies outside wwwroot?', ['Anything in wwwroot can be fetched directly by URL, bypassing your access checks', 'ASP.NET Core cannot read files inside wwwroot', 'IFormFile cannot upload to wwwroot'], 0, 'Private files belong outside the public web folder and are served only by a checked action.'],
            ['Why does PolicyFileRules.Validate run before the file is written to disk?', ['Empty, oversized, and non-PDF uploads are rejected before they consume server storage', 'FileStream needs the database Id first', 'It makes the browser show the file picker'], 1, 'Validate first, write second: never store a file you already know is invalid.']
        ],
        [
            ['What can go wrong if you remove the transaction from UsePartsAsync?', ['A failure between the stock update and the usage record can leave stock and job history disagreeing', 'EF Core refuses to call SaveChangesAsync without a transaction', 'QuantityOnHand changes from int to decimal'], 1, 'A transaction makes related database changes all succeed or all roll back.'],
            ['Why check item.QuantityOnHand < quantity before subtracting?', ['To stop stock from going below zero', 'Because int cannot store the value zero', 'To force the work order status to Open'], 2, 'The stock check is the core inventory rule; negative stock is meaningless.'],
            ['Why declare IInventoryService in Application and implement it in Infrastructure?', ['The page depends on a contract instead of SQL code, keeping the layers separated', 'Razor Pages cannot call any class in Infrastructure', 'It creates two separate copies of the database'], 0, 'Depending on an interface makes the page easier to test and swap.']
        ],
        [
            ['Why is [Authorize(Roles = "Manager,Admin")] needed on the server if the Approve button is hidden for others?', ['A user can send a direct POST request, so the server itself must check the role', 'Hiding a button changes the user role inside the browser', 'Cookies cannot store role names'], 0, 'UI visibility is convenience, not security. Authorization belongs on the server.'],
            ['Where does User.Identity?.Name in the audit event come from?', ['The authenticated signed-in account, never from a form field', 'The ItemName of the purchase request', 'The connection string in appsettings'], 1, 'An audit trail is only trustworthy when the actor comes from authentication.'],
            ['Why call AuditRules.IsAllowedDecision before changing the request?', ['It blocks any decision other than Approved or Declined from entering the workflow', 'It generates the manager password', 'It creates the AuditEvents table'], 2, 'Validating the decision word prevents unexpected state from being saved or audited.']
        ],
        [
            ['Why use CountAsync instead of ToListAsync().Count for dashboard totals?', ['SQL Server returns one number, avoiding loading every row into web server memory', 'ToListAsync cannot be used with a Where clause', 'CountAsync skips authorization checks'], 2, 'Aggregate in the database; only transfer the small result you actually display.'],
            ['Why does the dashboard need no new database table?', ['It only reads totals from tables created in Projects 1 through 9', 'EF Core stores dashboard numbers in memory permanently', 'SQL Server can count rows without any tables'], 0, 'The dashboard is a view over the connected data, not another data store.'],
            ['What should you do before publishing the solution?', ['Run dotnet test and a Release build, then check roles and secrets', 'Delete the migrations folder', 'Put the production password in Program.cs'], 1, 'Tests, a Release build, and a secret/permission review are the final safety net.']
        ]
    ];

    function normalize(path) {
        return String(path || '').split('?')[0].split('#')[0].replace(/\/$/, '') || '/';
    }

    function readStore() {
        try { return JSON.parse(localStorage.getItem(STORE_KEY) || '{}') || {}; }
        catch (_) { return {}; }
    }

    function writeStore(store) {
        try { localStorage.setItem(STORE_KEY, JSON.stringify(store)); } catch (_) { }
    }

    function isPassed(store, url) {
        return Boolean(store[normalize(url)] && store[normalize(url)].passed === true);
    }

    function getApi() { return window.CMHProgress || null; }

    function syncProgress(store, topic) {
        const progress = getApi();
        if (!progress || !topic) return;
        let changed = false;
        topic.lessons.forEach(lesson => {
            if (isPassed(store, lesson.url) && !progress.isDone(lesson.url)) {
                progress.setDone(lesson.url, true, true);
                changed = true;
            }
        });
        if (changed) progress.refresh();
    }

    function updateOverview(topic, store) {
        const passedCount = topic.lessons.filter(lesson => isPassed(store, lesson.url)).length;
        const count = document.getElementById('companySuiteProgressCount');
        const bar = document.getElementById('companySuiteProgressBar');
        const pct = topic.lessons.length ? Math.round(passedCount / topic.lessons.length * 100) : 0;
        if (count) count.textContent = passedCount + ' / ' + topic.lessons.length;
        if (bar) bar.style.width = pct + '%';

        document.querySelectorAll('[data-company-course-link]').forEach(link => {
            const url = normalize(link.getAttribute('href'));
            const index = topic.lessons.findIndex(lesson => normalize(lesson.url) === url);
            if (index < 0) return;
            const passed = isPassed(store, url);
            const unlocked = index === 0 || isPassed(store, topic.lessons[index - 1].url);
            link.classList.toggle('is-locked', !unlocked);
            link.classList.toggle('is-unlocked', unlocked && !passed);
            link.classList.toggle('is-passed', passed);
            link.setAttribute('aria-disabled', unlocked ? 'false' : 'true');
            link.tabIndex = unlocked ? 0 : -1;
            const status = link.querySelector('.razor-lesson-card-status');
            if (status) status.textContent = passed ? 'Project passed' : (unlocked ? 'Ready to start' : 'Locked');
        });
    }

    function element(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    }

    function shuffleWithCorrectIndex(options, correctIndex) {
        const correctText = options[correctIndex];
        const order = options.map((_, index) => index);
        for (let i = order.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [order[i], order[j]] = [order[j], order[i]];
        }
        const shuffled = order.map(index => options[index]);
        return { shuffled: shuffled, correctIndex: shuffled.indexOf(correctText) };
    }

    function buildCheck(main, topic, current, store) {
        const url = normalize(current.url);
        const index = current.lessonIndex;
        const passed = isPassed(store, url);
        const record = store[url] || {};
        const next = index + 1 < topic.lessons.length ? topic.lessons[index + 1] : null;
        const wrap = element('div', 'container razor-course-page');
        const card = element('section', 'razor-gate-card');
        card.setAttribute('aria-labelledby', 'companyGateTitle');
        card.appendChild(element('div', 'razor-gate-kicker', 'CompanySuite · Project ' + (index + 1) + ' check'));
        const heading = element('h2', '', passed ? 'Project passed' : 'Confirm the entire project before moving on');
        heading.id = 'companyGateTitle';
        card.appendChild(heading);
        const intro = element('p', '', passed
            ? 'You confirmed every line and passed the check. You can return to these steps at any time.'
            : 'Tick every line step above, then confirm you understand why each line is there. Only then will the hard check open.');
        card.appendChild(intro);

        const stepBoxes = Array.from(document.querySelectorAll('[data-cs-step-check]'));
        const savedSteps = Array.isArray(record.steps) ? record.steps : [];
        stepBoxes.forEach((box, stepIndex) => {
            box.checked = passed || savedSteps.includes(stepIndex);
            box.closest('.cs-step')?.classList.toggle('is-done', box.checked);
        });

        function saveSteps() {
            const checked = stepBoxes.map((box, i) => box.checked ? i : -1).filter(i => i >= 0);
            store[url] = { ...(store[url] || {}), steps: checked, passed: isPassed(store, url) };
            writeStore(store);
            updateConfirm();
        }

        const confirmBox = element('div', 'cs-confirm-box');
        confirmBox.hidden = passed;
        const countLine = element('p', 'cs-confirm-count');
        confirmBox.appendChild(countLine);
        const start = element('button', 'razor-gate-start', 'I learned every line and understand why');
        start.type = 'button';
        confirmBox.appendChild(start);
        card.appendChild(confirmBox);

        const test = element('div', 'razor-gate-test');
        test.hidden = true;
        card.appendChild(element('p', 'cs-quiz-note', '3 hard questions · answer positions are shuffled · get at least 2 right to unlock the next project.'));
        const result = element('div', 'razor-gate-result');
        result.setAttribute('aria-live', 'polite');
        const retry = element('button', 'razor-gate-retry', 'Review and try the check again');
        retry.type = 'button';
        retry.hidden = true;
        const success = element('div', 'razor-gate-success', '');
        success.hidden = true;
        const nextLink = element('a', 'razor-gate-next', next ? 'Next project' : 'Back to CompanySuite');
        nextLink.href = next ? next.url : '/CompanySuite';
        nextLink.innerHTML = next ? 'Next project <i class="fas fa-arrow-right"></i>' : 'Back to CompanySuite <i class="fas fa-arrow-right"></i>';
        nextLink.hidden = !passed;

        function updateConfirm() {
            const done = stepBoxes.filter(box => box.checked).length;
            const allDone = stepBoxes.length > 0 && done === stepBoxes.length;
            countLine.innerHTML = '';
            countLine.appendChild(element('strong', '', done + ' / ' + stepBoxes.length));
            countLine.appendChild(document.createTextNode(' line steps confirmed'));
            start.disabled = !allDone;
            start.textContent = allDone
                ? 'I learned every line and understand why'
                : 'Confirm all ' + stepBoxes.length + ' line steps first';
        }

        function buildQuestions() {
            test.querySelectorAll('.razor-gate-question').forEach(node => node.remove());
            result.textContent = '';
            result.className = 'razor-gate-result';
            retry.hidden = true;
            let score = 0;
            let answered = 0;
            const questions = checks[index] || [];

            questions.forEach((item, questionIndex) => {
                const question = element('div', 'razor-gate-question');
                question.appendChild(element('h3', '', (questionIndex + 1) + '. ' + item[0]));
                const options = element('div', 'razor-gate-options');
                const explanation = element('p', 'razor-gate-explanation', item[3]);
                const arranged = shuffleWithCorrectIndex(item[1], item[2]);
                const letters = ['A', 'B', 'C', 'D'];

                arranged.shuffled.forEach((text, optionIndex) => {
                    const option = element('button', 'razor-gate-option');
                    option.type = 'button';
                    const letter = element('span', 'cs-opt-letter', letters[optionIndex] || String(optionIndex + 1));
                    option.appendChild(letter);
                    option.appendChild(document.createTextNode(text));
                    option.addEventListener('click', () => {
                        if (question.dataset.answered) return;
                        question.dataset.answered = 'true';
                        answered++;
                        if (optionIndex === arranged.correctIndex) {
                            score++;
                            option.classList.add('correct');
                        } else {
                            option.classList.add('wrong');
                            options.children[arranged.correctIndex]?.classList.add('correct');
                        }
                        options.querySelectorAll('button').forEach(button => { button.disabled = true; });
                        explanation.classList.add('show');
                        if (answered !== questions.length) return;

                        if (score >= PASS_MARK) {
                            store[url] = { ...(store[url] || {}), completed: true, passed: true, passedAt: new Date().toISOString() };
                            writeStore(store);
                            getApi()?.setDone(url, true);
                            result.textContent = 'Passed — ' + score + ' of ' + questions.length + ' correct. The next project is open.';
                            result.classList.add('pass');
                            success.hidden = false;
                            success.textContent = next ? 'Great work. Your next CompanySuite project is unlocked.' : 'You finished the complete CompanySuite course. Great work!';
                            nextLink.hidden = false;
                            heading.textContent = 'Project passed';
                            intro.textContent = 'You confirmed every line and passed the check. You can return to these steps at any time.';
                            confirmBox.hidden = true;
                            test.hidden = true;
                            refreshPage();
                        } else {
                            result.textContent = 'You got ' + score + ' of ' + questions.length + '. Read the explanations and try again. You need ' + PASS_MARK + ' correct.';
                            result.classList.add('fail');
                            retry.hidden = false;
                        }
                    });
                    options.appendChild(option);
                });
                question.append(options, explanation);
                test.appendChild(question);
            });
        }

        stepBoxes.forEach(box => box.addEventListener('change', () => {
            box.closest('.cs-step')?.classList.toggle('is-done', box.checked);
            saveSteps();
        }));
        updateConfirm();

        retry.addEventListener('click', () => {
            buildQuestions();
            test.scrollIntoView({ behavior: 'smooth', block: 'center' });
        });
        start.addEventListener('click', () => {
            store[url] = { ...(store[url] || {}), steps: stepBoxes.map((_, i) => i), confirmed: true };
            writeStore(store);
            buildQuestions();
            confirmBox.hidden = true;
            test.hidden = false;
            test.scrollIntoView({ behavior: 'smooth', block: 'center' });
        });
        test.append(result, retry);
        card.append(test, success, nextLink);
        wrap.appendChild(card);
        main.appendChild(wrap);
    }

    function showLocked(main, previous) {
        Array.from(main.children).forEach(child => { child.hidden = true; });
        const wrap = element('div', 'container razor-course-page');
        const panel = element('section', 'razor-locked-panel');
        const icon = element('i', 'fas fa-lock');
        icon.setAttribute('aria-hidden', 'true');
        panel.append(icon, element('h1', '', 'This project is locked for now'), element('p', '', 'Finish the project before this one and pass its check to continue.'));
        const back = element('a', '', 'Return to: ' + previous.title);
        back.href = previous.url;
        panel.appendChild(back);
        wrap.appendChild(panel);
        main.appendChild(wrap);
    }

    function refreshPage() {
        const progress = window.CMHProgress;
        const topic = progress?.catalog?.byTopic?.[TOPIC];
        if (!topic) return;
        const store = readStore();
        syncProgress(store, topic);
        if (normalize(window.location.pathname) === '/CompanySuite') updateOverview(topic, store);

        const currentUrl = normalize(window.location.pathname);
        const current = progress.catalog.byUrl[currentUrl];
        if (!current || current.topicSlug !== TOPIC) return;
        const main = document.querySelector('main.main-content');
        if (!main) return;
        if (main.dataset.companyGateRendered !== 'true') {
            main.dataset.companyGateRendered = 'true';
            if (current.lessonIndex > 0) {
                const previous = topic.lessons[current.lessonIndex - 1];
                if (!isPassed(store, previous.url)) {
                    showLocked(main, previous);
                    return;
                }
            }
            buildCheck(main, topic, current, store);
        }
        main.querySelectorAll('a[href^="/CompanySuite/"]').forEach(link => {
            const url = normalize(link.getAttribute('href'));
            const index = topic.lessons.findIndex(lesson => normalize(lesson.url) === url);
            if (index < 0) return;
            const unlocked = index === 0 || isPassed(store, topic.lessons[index - 1].url);
            link.setAttribute('aria-disabled', unlocked ? 'false' : 'true');
            link.tabIndex = unlocked ? 0 : -1;
            link.classList.toggle('razor-link-locked', !unlocked);
        });
        window.CMHHighlight?.run(main);
    }

    document.addEventListener('click', event => {
        const link = event.target.closest('a[href^="/CompanySuite/"]');
        if (link && link.getAttribute('aria-disabled') === 'true') event.preventDefault();
    });
    document.addEventListener('DOMContentLoaded', refreshPage);
    document.addEventListener('cmh:progresschange', refreshPage);
    document.addEventListener('cmh:progressreset', () => {
        try { localStorage.removeItem(STORE_KEY); } catch (_) { }
        refreshPage();
    });
})();
