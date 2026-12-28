/* Razor Pages course gate: read + practice + pass before the next lesson opens. */
(function () {
    'use strict';

    const TOPIC = 'RazorPages';
    const STORE_KEY = 'cmhRazorPagesCourseV1';
    const PASS_MARK = 2;

    const checks = [
        [
            ['What does a web browser do?', ['It asks for a page and shows the answer', 'It stores the C# source code', 'It creates the database'], 0, 'The browser asks the web app for a page, then displays the HTML it receives.'],
            ['What is Razor Pages?', ['A page-focused way to build ASP.NET Core websites', 'A database language', 'A browser'], 0, 'Razor Pages keeps a page and its C# code together.'],
            ['In a Razor Pages project, what is usually in a .cshtml file?', ['HTML for the page', 'Only SQL commands', 'The database password'], 0, 'The .cshtml file mostly contains the page structure and content.']
        ],
        [
            ['Which Visual Studio template do we use?', ['ASP.NET Core Web App (Razor Pages)', 'Windows Forms App', 'Class Library'], 0, 'The ASP.NET Core Web App (Razor Pages) template creates the right starter project.'],
            ['What is the Pages folder for?', ['Razor web pages and their page code', 'Downloaded pictures only', 'Database backups'], 0, 'Razor Pages files are placed in the Pages folder.'],
            ['What does dotnet watch do?', ['Runs the app and notices saved code changes', 'Deletes old pages', 'Creates a login automatically'], 0, 'dotnet watch runs the app and can reload it after you save changes.']
        ],
        [
            ['What does the PageModel do?', ['Holds C# data and actions for a page', 'Styles the browser window', 'Stores all website images'], 0, 'A PageModel holds the C# code that prepares a Razor Page.'],
            ['When does OnGet usually run?', ['When a visitor opens a page', 'Only when the server shuts down', 'When CSS is saved'], 0, 'OnGet handles a normal page request from the browser.'],
            ['What does @@Model.Message do in a Razor page?', ['Shows the Message value', 'Creates a database table', 'Starts a new URL'], 0, 'The @ symbol lets Razor print a C# value in the page.']
        ],
        [
            ['What does a form do?', ['Sends information from a visitor to the app', 'Changes the C# language', 'Creates a new database'], 0, 'A form lets a visitor send values such as a name or search word.'],
            ['What does [BindProperty] do?', ['Connects submitted form values to a PageModel property', 'Makes a CSS class', 'Changes the URL'], 0, 'BindProperty asks ASP.NET Core to copy submitted values into that property.'],
            ['Which form method is normally used to save a change?', ['POST', 'GET', 'STYLE'], 0, 'POST is used to send data that creates or changes something.']
        ],
        [
            ['What does [Required] check?', ['That a value was provided', 'That a web page has a title', 'That the browser is online'], 0, 'Required checks that the value is not missing.'],
            ['Why check ModelState.IsValid on the server?', ['To make sure submitted values pass the rules', 'To choose the page color', 'To close the browser'], 0, 'The server must check the values before saving them.'],
            ['Should you trust browser-only validation?', ['No, check the values on the server too', 'Yes, the browser cannot be changed', 'Only on phones'], 0, 'Visitors can change browser requests, so server checks are required.']
        ],
        [
            ['What does a layout usually contain?', ['Shared parts such as a header and footer', 'One visitor password', 'A database row'], 0, 'A layout keeps common page parts in one place.'],
            ['What does RenderBody put in a layout?', ['The current page content', 'A SQL table', 'A password reset email'], 0, 'RenderBody is where the page using the layout appears.'],
            ['Where do browser-ready CSS files usually go?', ['wwwroot', 'bin only', 'The database'], 0, 'The wwwroot folder holds files the browser can request, such as CSS and images.']
        ],
        [
            ['What is a database table like?', ['A spreadsheet with rows and columns', 'A web browser tab', 'A C# comment'], 0, 'A database table stores rows of information in columns.'],
            ['What does a DbContext help the app do?', ['Work with the database using C#', 'Draw an icon', 'Create a browser bookmark'], 0, 'DbContext is the app’s connection point for working with EF Core data.'],
            ['What is a migration?', ['A saved set of database structure changes', 'A page link', 'A C# loop'], 0, 'A migration records a change to the database structure.']
        ],
        [
            ['What do the letters CRUD mean?', ['Create, Read, Update, Delete', 'Code, Run, Upload, Download', 'Copy, Rename, Undo, Draw'], 0, 'CRUD describes the four common jobs for saved items.'],
            ['When should a create handler save a new row?', ['After the form passes validation', 'Before checking the form', 'Every time the page opens'], 0, 'Check the submitted data first, then save it.'],
            ['Why redirect after a successful form save?', ['It helps prevent the browser from sending the same form again on refresh', 'It deletes the record', 'It disables the database'], 0, 'Redirect-after-post gives the browser a new page to show after saving.']
        ],
        [
            ['What is paging for?', ['Showing a small group of results at a time', 'Changing a password', 'Making a form required'], 0, 'Paging prevents one page from loading a huge list all at once.'],
            ['What does OrderBy do?', ['Sorts results', 'Deletes results', 'Creates a user account'], 0, 'OrderBy arranges results by a chosen value.'],
            ['What should a search query do with visitor input?', ['Pass it as data to EF Core, not paste it into SQL text', 'Turn it into a SQL command by joining strings', 'Ignore validation'], 0, 'Keep visitor text as data and let EF Core build a safe query.']
        ],
        [
            ['What is TempData useful for?', ['A short message after a redirect', 'A permanent password store', 'A CSS file'], 0, 'TempData is useful for a brief message shown on the next request.'],
            ['What is a cookie?', ['A small value the browser sends with later requests', 'A database table', 'A page handler'], 0, 'Cookies are small values stored by the browser and sent back to the site.'],
            ['Should you store passwords in session or cookies yourself?', ['No, use a trusted sign-in system', 'Yes, as plain text', 'Only during testing'], 0, 'Do not invent password storage; use ASP.NET Core Identity.']
        ],
        [
            ['What does authentication answer?', ['Who are you?', 'Which CSS file is loaded?', 'How many rows are in a table?'], 0, 'Authentication is the sign-in step that checks who a visitor is.'],
            ['What does authorization answer?', ['What are you allowed to do?', 'What is the page title?', 'Where is the project folder?'], 0, 'Authorization checks what a signed-in visitor may access.'],
            ['What is ASP.NET Core Identity for?', ['Handling accounts and sign-in safely', 'Making page colors', 'Creating file names'], 0, 'Identity provides account features such as registration and sign-in.']
        ],
        [
            ['Why validate form data on the server?', ['A browser request can be changed', 'It makes the page load blue', 'It changes GET into CSS'], 0, 'Server-side validation checks values even if a visitor changes the browser request.'],
            ['What should you do with untrusted visitor text?', ['Let Razor encode it by default', 'Print it as raw HTML', 'Put it into a SQL command string'], 0, 'Razor encodes normal output; do not bypass that for visitor text.'],
            ['Where should real passwords and keys go?', ['A protected secrets store or environment settings', 'A public source file', 'The page heading'], 0, 'Keep real secrets outside your source code.']
        ],
        [
            ['Why set a file size limit?', ['To stop very large uploads from using too many resources', 'To make a file name shorter', 'To add a database row'], 0, 'A size limit protects your app from unexpectedly large files.'],
            ['Why create a random storage name?', ['The visitor-supplied name should not control the saved path', 'Random names make files public', 'It changes a picture into text'], 0, 'Use a generated name and do not trust a submitted file name as a path.'],
            ['Where should private uploads usually be kept?', ['Outside the public web folder', 'In a public URL folder', 'Inside Program.cs'], 0, 'Files outside wwwroot are not directly public; serve them only after checking access.']
        ],
        [
            ['What should a visitor see after an unexpected error?', ['A friendly general error page', 'A private server stack trace', 'A database password'], 0, 'Visitors should see a calm message, not internal details.'],
            ['What is ILogger used for?', ['Writing useful app logs', 'Changing a page route', 'Creating a form'], 0, 'ILogger records events that help you understand app behavior.'],
            ['What should not be written to logs?', ['Passwords and access tokens', 'A general page-open event', 'A safe error code'], 0, 'Logs may be read later, so never put secrets in them.']
        ],
        [
            ['What does await help with?', ['Waiting for slow work without blocking a web worker', 'Making a CPU calculation shorter automatically', 'Changing a URL'], 0, 'Await lets the app release the worker while it waits for I/O work.'],
            ['What should a Razor Pages handler use for an async database read?', ['An async method and await', 'Thread.Sleep', 'A while(true) loop'], 0, 'Use async database methods with await.'],
            ['What is IHttpClientFactory for?', ['Creating and managing HttpClient objects', 'Making an HTML title', 'Validating a password'], 0, 'The factory helps create and manage clients for web requests.']
        ],
        [
            ['What does a unit test check?', ['One small part of your code', 'Every server in the world', 'The browser color theme'], 0, 'A unit test checks one small piece of code.'],
            ['What does an integration test check?', ['Several app parts working together', 'Only a variable name', 'Whether the monitor is on'], 0, 'An integration test checks parts of your app working together, such as a page request.'],
            ['What command runs .NET tests?', ['dotnet test', 'dotnet paint', 'dotnet homepage'], 0, 'Run dotnet test from a project or solution folder.']
        ],
        [
            ['What does dotnet publish create?', ['Files prepared to run on a host', 'A new C# language', 'A browser cache'], 0, 'Publish creates the output files needed to run your app.'],
            ['Where should production secrets be stored?', ['In protected host settings or a secrets store', 'In a public source file', 'In a page heading'], 0, 'Use safe configuration outside the source code.'],
            ['What should you run before publishing?', ['Tests and a Release publish/build', 'Only a screenshot', 'A database delete'], 0, 'Run tests and prepare a Release build before deploying.']
        ],
        [
            ['What is a good way to finish the capstone?', ['Build and test one feature at a time', 'Write every feature before running the app', 'Skip validation and login checks'], 0, 'Small steps make the project easier to understand and finish.'],
            ['Why add login and authorization to a private task app?', ['So each visitor can access only their own tasks', 'To change the page font', 'To avoid using a database'], 0, 'Private data needs sign-in and server-side access checks.'],
            ['What should you do after a feature works?', ['Test it, then move to the next small feature', 'Delete the working code', 'Put secrets into the source file'], 0, 'Test each working piece before building on top of it.']
        ]
    ];

    function readGateStore() {
        try { return JSON.parse(localStorage.getItem(STORE_KEY) || '{}') || {}; }
        catch (_) { return {}; }
    }

    function writeGateStore(store) {
        try { localStorage.setItem(STORE_KEY, JSON.stringify(store)); } catch (_) { }
    }

    function normalize(path) {
        return String(path || '').split('?')[0].split('#')[0].replace(/\/$/, '') || '/';
    }

    function getProgressApi() {
        return window.CMHProgress || null;
    }

    function isPassed(store, url) {
        return Boolean(store[normalize(url)] && store[normalize(url)].passed === true);
    }

    function markPassed(store, url) {
        const key = normalize(url);
        store[key] = { completed: true, passed: true, passedAt: new Date().toISOString() };
        writeGateStore(store);
        const api = getProgressApi();
        if (api) api.setDone(key, true);
    }

    function syncProgress(store, topic) {
        const api = getProgressApi();
        if (!api || !topic) return;
        let changed = false;
        topic.lessons.forEach(lesson => {
            if (isPassed(store, lesson.url) && !api.isDone(lesson.url)) {
                api.setDone(lesson.url, true, true);
                changed = true;
            }
        });
        if (changed) api.refresh();
    }

    function updateOverview(topic, store) {
        const passedCount = topic.lessons.filter(lesson => isPassed(store, lesson.url)).length;
        const count = document.getElementById('razorCourseProgressCount');
        const bar = document.getElementById('razorCourseProgressBar');
        const pct = topic.lessons.length ? Math.round(passedCount / topic.lessons.length * 100) : 0;
        if (count) count.textContent = passedCount + ' / ' + topic.lessons.length;
        if (bar) bar.style.width = pct + '%';

        document.querySelectorAll('[data-razor-course-link]').forEach(link => {
            const url = normalize(link.getAttribute('href'));
            const index = topic.lessons.findIndex(lesson => normalize(lesson.url) === url);
            if (index < 0) return;
            const isLessonPassed = isPassed(store, url);
            const isUnlocked = index === 0 || isPassed(store, topic.lessons[index - 1].url);
            link.classList.toggle('is-locked', !isUnlocked);
            link.classList.toggle('is-unlocked', isUnlocked && !isLessonPassed);
            link.classList.toggle('is-passed', isLessonPassed);
            link.setAttribute('aria-disabled', isUnlocked ? 'false' : 'true');
            link.tabIndex = isUnlocked ? 0 : -1;
            const status = link.querySelector('.razor-lesson-card-status');
            if (status) status.textContent = isLessonPassed ? 'Test passed' : (isUnlocked ? 'Ready to start' : 'Locked');
        });
    }

    function createElement(tag, className, text) {
        const element = document.createElement(tag);
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function addLessonCheck(main, topic, current, store) {
        const currentUrl = normalize(current.url);
        const currentIndex = current.lessonIndex;
        const passed = isPassed(store, currentUrl);
        const record = store[currentUrl] || {};
        const gateWrap = createElement('div', 'container razor-course-page');
        const gate = createElement('section', 'razor-gate-card');
        gate.setAttribute('aria-labelledby', 'razorGateTitle');
        const kicker = createElement('div', 'razor-gate-kicker', 'Lesson ' + String(currentIndex + 1).padStart(2, '0') + ' check');
        const title = createElement('h2', '', passed ? 'Lesson passed' : 'Finish the lesson, then pass the check');
        title.id = 'razorGateTitle';
        const intro = createElement('p', '', passed
            ? 'Your result is saved. You can review this lesson whenever you like.'
            : 'When you have read the lesson and tried the practice, confirm below. Answer all 3 questions and get at least 2 right to unlock the next lesson.');
        gate.append(kicker, title, intro);

        const completeButton = createElement('button', 'razor-gate-start', record.completed && !passed ? 'Continue to the lesson check' : 'I finished this lesson and practice');
        completeButton.type = 'button';
        completeButton.hidden = passed;
        gate.appendChild(completeButton);

        const test = createElement('div', 'razor-gate-test');
        test.hidden = !record.completed || passed;
        const testItems = checks[currentIndex] || [];
        let score = 0;
        let answered = 0;
        const result = createElement('div', 'razor-gate-result');
        result.setAttribute('aria-live', 'polite');
        const retry = createElement('button', 'razor-gate-retry', 'Try the test again');
        retry.type = 'button';
        retry.hidden = true;
        const success = createElement('div', 'razor-gate-success', '');
        success.hidden = true;
        const next = currentIndex + 1 < topic.lessons.length ? topic.lessons[currentIndex + 1] : null;
        const nextLink = createElement('a', 'razor-gate-next', next ? 'Next lesson' : 'Back to the course map');
        nextLink.href = next ? next.url : '/RazorPages';
        nextLink.innerHTML = next ? 'Next lesson <i class="fas fa-arrow-right"></i>' : 'Back to the course map <i class="fas fa-arrow-right"></i>';
        nextLink.hidden = !passed;

        function resetTest() {
            score = 0;
            answered = 0;
            result.textContent = '';
            result.className = 'razor-gate-result';
            retry.hidden = true;
            test.querySelectorAll('.razor-gate-question').forEach(question => {
                delete question.dataset.answered;
                question.querySelectorAll('button').forEach(button => {
                    button.disabled = false;
                    button.classList.remove('correct', 'wrong');
                });
                const explanation = question.querySelector('.razor-gate-explanation');
                if (explanation) explanation.classList.remove('show');
            });
        }

        testItems.forEach((item, questionIndex) => {
            const question = createElement('div', 'razor-gate-question');
            const heading = createElement('h3', '', (questionIndex + 1) + '. ' + item[0]);
            const options = createElement('div', 'razor-gate-options');
            const explanation = createElement('p', 'razor-gate-explanation', item[3]);
            item[1].forEach((optionText, optionIndex) => {
                const option = createElement('button', 'razor-gate-option', optionText);
                option.type = 'button';
                option.addEventListener('click', () => {
                    if (question.dataset.answered) return;
                    question.dataset.answered = 'true';
                    answered++;
                    const correctIndex = item[2];
                    if (optionIndex === correctIndex) {
                        score++;
                        option.classList.add('correct');
                    } else {
                        option.classList.add('wrong');
                        options.children[correctIndex]?.classList.add('correct');
                    }
                    options.querySelectorAll('button').forEach(button => { button.disabled = true; });
                    explanation.classList.add('show');

                    if (answered !== testItems.length) return;
                    if (score >= PASS_MARK) {
                        markPassed(store, currentUrl);
                        result.textContent = 'Passed — ' + score + ' of ' + testItems.length + ' correct. The next lesson is open.';
                        result.classList.add('pass');
                        success.hidden = false;
                        success.textContent = next ? 'Great work. Your next lesson is now unlocked.' : 'You finished the complete Razor Pages course. Great work!';
                        nextLink.hidden = false;
                        completeButton.hidden = true;
                        title.textContent = 'Lesson passed';
                        intro.textContent = 'Your result is saved. You can review this lesson whenever you like.';
                        test.hidden = true;
                        refreshCoursePage();
                    } else {
                        result.textContent = 'You got ' + score + ' of ' + testItems.length + '. Review the explanations and try again. You need ' + PASS_MARK + ' correct.';
                        result.classList.add('fail');
                        retry.hidden = false;
                    }
                });
                options.appendChild(option);
            });
            question.append(heading, options, explanation);
            test.appendChild(question);
        });

        retry.addEventListener('click', resetTest);
        completeButton.addEventListener('click', () => {
            store[currentUrl] = { ...(store[currentUrl] || {}), completed: true, passed: false };
            writeGateStore(store);
            completeButton.hidden = true;
            test.hidden = false;
            test.scrollIntoView({ behavior: 'smooth', block: 'center' });
        });

        test.append(result, retry);
        gate.append(test, success, nextLink);
        gateWrap.appendChild(gate);
        main.appendChild(gateWrap);
    }

    function showLockedPage(main, previous, current) {
        Array.from(main.children).forEach(child => { child.hidden = true; });
        const wrap = createElement('div', 'container razor-course-page');
        const panel = createElement('section', 'razor-locked-panel');
        const icon = createElement('i', 'fas fa-lock');
        icon.setAttribute('aria-hidden', 'true');
        const title = createElement('h1', '', 'This lesson is locked for now');
        const message = createElement('p', '', 'Pass the lesson check before this one to unlock it. This keeps the course in a helpful order.');
        const back = createElement('a', '', 'Go to the lesson before this one: ' + previous.title);
        back.href = previous.url;
        panel.append(icon, title, message, back);
        wrap.appendChild(panel);
        main.appendChild(wrap);
    }

    function refreshCoursePage() {
        const api = getProgressApi();
        const topic = api?.catalog?.byTopic?.[TOPIC];
        if (!topic) return;
        const store = readGateStore();
        syncProgress(store, topic);
        if (normalize(window.location.pathname) === '/RazorPages') {
            updateOverview(topic, store);
        }

        const currentUrl = normalize(window.location.pathname);
        const current = api.catalog.byUrl[currentUrl];
        if (!current || current.topicSlug !== TOPIC) return;
        const main = document.querySelector('main.main-content');
        if (!main) return;
        if (main.dataset.razorGateRendered !== 'true') {
            main.dataset.razorGateRendered = 'true';
            if (current.lessonIndex > 0) {
                const previous = topic.lessons[current.lessonIndex - 1];
                if (!isPassed(store, previous.url)) {
                    showLockedPage(main, previous, current);
                    return;
                }
            }
            addLessonCheck(main, topic, current, store);
        }

        main.querySelectorAll('a[href^="/RazorPages/"]').forEach(link => {
            const url = normalize(link.getAttribute('href'));
            const index = topic.lessons.findIndex(lesson => normalize(lesson.url) === url);
            if (index < 0) return;
            const unlocked = index === 0 || isPassed(store, topic.lessons[index - 1].url);
            link.setAttribute('aria-disabled', unlocked ? 'false' : 'true');
            link.tabIndex = unlocked ? 0 : -1;
            link.classList.toggle('razor-link-locked', !unlocked);
        });
    }

    function bindBlockedLinks() {
        document.addEventListener('click', event => {
            const link = event.target.closest('a[href^="/RazorPages/"]');
            if (!link || link.getAttribute('aria-disabled') !== 'true') return;
            event.preventDefault();
        });
    }

    document.addEventListener('DOMContentLoaded', () => {
        bindBlockedLinks();
        refreshCoursePage();
    });
    document.addEventListener('cmh:progresschange', refreshCoursePage);
    document.addEventListener('cmh:progressreset', () => {
        try { localStorage.removeItem(STORE_KEY); } catch (_) { }
        refreshCoursePage();
    });
})();
