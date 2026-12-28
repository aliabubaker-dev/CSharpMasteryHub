/* Forms Mastery course gate: complete the lesson, then pass its check. */
(function () {
    'use strict';

    const TOPIC = 'FormsMastery';
    const STORE_KEY = 'cmhFormsMasteryCourseV1';
    const PASS_MARK = 2;

    const checks = [
        [
            ['What is a form for?', ['Let a person enter answers and send them to the app', 'Change the website language', 'Create a database table'], 0, 'A form gathers answers and sends them to your app.'],
            ['What should the app do with answers?', ['Check them and give a helpful response', 'Trust them without checking', 'Show them as a password'], 0, 'The app should check answers before using or saving them.'],
            ['Which are common form parts?', ['Fields, labels, and a submit button', 'Only pictures', 'Only a URL'], 0, 'Fields collect answers, labels explain them, and a submit button sends them.']
        ],
        [
            ['Why give an input a label?', ['So people know what answer belongs there', 'To make the form save automatically', 'To hide the field'], 0, 'A clear label tells a person what the field asks for.'],
            ['Which input type is helpful for an email address?', ['email', 'checkbox', 'hidden'], 0, 'The email type can help browsers show an email-friendly keyboard and basic checks.'],
            ['When are checkboxes a good choice?', ['When a person may choose several options', 'When only one long message is needed', 'When saving a password'], 0, 'Checkboxes are for choices where more than one can be selected.']
        ],
        [
            ['What is GET commonly used for?', ['Reading or searching for information', 'Deleting a saved row', 'Sending a password safely'], 0, 'GET is useful for a search that can be shared or bookmarked.'],
            ['What is POST commonly used for?', ['Sending information that creates or changes something', 'Making a CSS style', 'Opening a picture'], 0, 'POST is used to submit information that changes data.'],
            ['Why should a password not be placed in a GET URL?', ['URLs can be saved or shared', 'GET turns it into a number', 'The browser cannot show letters'], 0, 'A URL may be stored in history or shared, so do not put private answers there.']
        ],
        [
            ['Which method runs when a Razor Pages form is submitted with POST?', ['OnPost', 'OnGet', 'OnStart'], 0, 'OnPost handles a POST form submission.'],
            ['What does asp-for connect?', ['A form field to a PageModel property', 'A database to a CSS file', 'A button to a browser tab'], 0, 'asp-for links the input to the matching C# property.'],
            ['What should the visitor see after a successful submit?', ['A useful result or confirmation', 'A stack trace', 'A blank page with no feedback'], 0, 'Visitors need to know their form was received or what to do next.']
        ],
        [
            ['What does model binding do?', ['Places submitted answers into C# properties', 'Encrypts all pictures', 'Creates a layout'], 0, 'Model binding takes the submitted form fields and fills matching properties.'],
            ['What is [BindProperty] used for?', ['Receiving form values in a PageModel property', 'Adding a CSS border', 'Changing a link color'], 0, 'BindProperty marks a property to receive submitted values.'],
            ['Why use a separate input model?', ['It only contains fields the visitor is allowed to set', 'It makes every answer valid', 'It stores passwords in the browser'], 0, 'An input model limits binding to the values this form accepts.']
        ],
        [
            ['What does [Required] mean?', ['The visitor must provide a value', 'The field is hidden', 'The form saves itself'], 0, 'Required means the answer cannot be left empty.'],
            ['What does [Range(1, 20)] check?', ['That a number is between 1 and 20', 'That text has exactly 20 letters', 'That a user has logged in'], 0, 'Range checks that a number falls within the given limits.'],
            ['Why make form rules clear?', ['So visitors know what answers are accepted', 'So the server does not need to validate', 'So all fields can be optional'], 0, 'Clear rules make a form easier to complete correctly.']
        ],
        [
            ['What should a handler do when ModelState is invalid?', ['Return the page with errors so the visitor can fix them', 'Save the data anyway', 'Delete the form'], 0, 'Return the page so it can show validation messages.'],
            ['Where should validation happen?', ['On the server, even if the browser also checks', 'Only in the browser', 'Only after the data is saved'], 0, 'Server-side checks are required because browser input can be changed.'],
            ['What does asp-validation-for show?', ['An error message for a field', 'A database password', 'A submit button'], 0, 'It shows validation feedback for the matching field.']
        ],
        [
            ['When should you use a dropdown?', ['For one choice from a longer list', 'For a paragraph answer', 'For several separate messages'], 0, 'A dropdown is useful for selecting one item from a longer list.'],
            ['How many options may a visitor choose with checkboxes?', ['More than one', 'Always exactly one', 'None can be selected'], 0, 'Checkboxes let a visitor choose one or several options.'],
            ['Should you trust a submitted category ID?', ['No, check it exists and is allowed', 'Yes, the visitor cannot change it', 'Only when it is hidden'], 0, 'A visitor can change submitted values, so check the selected ID on the server.']
        ],
        [
            ['When should a form save its answers?', ['After the server validation succeeds', 'Before checking the values', 'When the page first opens'], 0, 'Validate first, then save valid data.'],
            ['What does SaveChangesAsync do?', ['Writes tracked changes to the database', 'Shows a validation message', 'Creates a form label'], 0, 'SaveChangesAsync stores changes through EF Core.'],
            ['Why copy only allowed fields into a database object?', ['To prevent visitors from changing fields they do not own', 'To make every input optional', 'To make the page load more slowly'], 0, 'Only copy values the visitor is allowed to change.']
        ],
        [
            ['Should a delete action use a normal GET link?', ['No, changing data should use a POST form', 'Yes, GET always deletes safely', 'Only on a phone'], 0, 'A GET request should read data, not change or delete it.'],
            ['What does redirect-after-post help prevent?', ['Accidental repeat submissions after refresh', 'Validation rules', 'A page from loading'], 0, 'Redirecting after a successful POST helps avoid sending the same form again.'],
            ['What should an edit handler check before saving?', ['The record exists and the visitor may edit it', 'The browser has a dark theme', 'The page title is short'], 0, 'Check both record existence and access permission.']
        ],
        [
            ['What does anti-forgery protection help with?', ['Checking that a form POST came from your site flow', 'Making a form look better', 'Storing a password'], 0, 'Anti-forgery tokens help protect form POST requests.'],
            ['What is overposting?', ['A visitor sends extra fields the form did not intend to accept', 'A form is too short', 'A page has several buttons'], 0, 'Separate input models help prevent overposting of fields the visitor should not control.'],
            ['Where should a form check permissions?', ['On the server', 'Only by hiding a button', 'Only in the page title'], 0, 'Server code must check access, even if the user interface hides controls.']
        ],
        [
            ['Why set a maximum upload size?', ['To reject files that are too large', 'To rename the form', 'To disable validation'], 0, 'A size limit helps prevent unexpectedly large uploads.'],
            ['Why use a generated file name?', ['The submitted name should not control the saved path', 'Generated names make the file public', 'It removes the need to check size'], 0, 'Use a safe generated name instead of trusting a submitted path or name.'],
            ['Where should a private upload be stored?', ['Outside the public web folder', 'In a public folder with a guessable link', 'Inside a CSS file'], 0, 'Keep private files out of the public folder and check access before downloading.']
        ],
        [
            ['What should each step of a multi-step form show?', ['What step the visitor is on and what comes next', 'Only a blank page', 'The database password'], 0, 'Clear progress helps people understand a longer form.'],
            ['What should happen if a step has invalid answers?', ['Show the errors and let the visitor fix them', 'Silently discard everything', 'Skip validation'], 0, 'Keep the visitor on the step with clear error messages.'],
            ['Should passwords be kept in TempData or session?', ['No, do not store sensitive secrets there', 'Yes, as plain text', 'Only if the form has three steps'], 0, 'Session and TempData are not places to keep passwords.']
        ],
        [
            ['Should a form work without JavaScript when possible?', ['Yes, JavaScript should improve a working form', 'No, the server should never receive forms', 'Only for email fields'], 0, 'A normal server form is a reliable base; JavaScript can add optional convenience.'],
            ['Who must still validate a fetch-submitted form?', ['The server', 'Only the browser', 'The CSS file'], 0, 'The server must validate every submitted value.'],
            ['What can a disabled submit button help prevent?', ['Accidental double-click submissions', 'All invalid input', 'A database from being used'], 0, 'A disabled button can reduce accidental repeat clicks, but the server still needs safe handling.']
        ],
        [
            ['What should a good form test include?', ['Good answers and bad answers', 'Only a page color check', 'Only the home page title'], 0, 'Test successful submissions and validation failures.'],
            ['What does an integration test check?', ['Several app parts working together', 'Only one variable name', 'A keyboard layout'], 0, 'Integration tests can send requests through the app and check the response.'],
            ['What command runs .NET tests?', ['dotnet test', 'dotnet forms', 'dotnet submit'], 0, 'Run dotnet test to execute the test projects in your solution.']
        ],
        [
            ['Why use a label connected to every field?', ['Screen readers and visitors can identify the field', 'It saves the answer automatically', 'It replaces server validation'], 0, 'Labels help people understand and use each field, including assistive technology users.'],
            ['What should happen when a form has errors?', ['Show clear messages and keep valid answers', 'Clear every answer silently', 'Show a private stack trace'], 0, 'Keep their work and explain how to fix each issue.'],
            ['What is the final capstone meant to prove?', ['You can build, validate, save, secure, and test a form flow', 'You know every HTML element by memory', 'You can skip the server'], 0, 'The capstone joins the practical skills from the course.']
        ]
    ];

    const FORMS_PASS_MARK = 2;
    const FORMS_STORE_KEY = 'cmhFormsMasteryCourseV1';

    function readStore() {
        try { return JSON.parse(localStorage.getItem(FORMS_STORE_KEY) || '{}') || {}; }
        catch (_) { return {}; }
    }

    function writeStore(store) {
        try { localStorage.setItem(FORMS_STORE_KEY, JSON.stringify(store)); } catch (_) { }
    }

    function normalize(path) {
        return String(path || '').split('?')[0].split('#')[0].replace(/\/$/, '') || '/';
    }

    function api() { return window.CMHProgress || null; }
    function isPassed(store, url) { return Boolean(store[normalize(url)] && store[normalize(url)].passed === true); }

    function syncProgress(store, topic) {
        const progress = api();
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
        const count = document.getElementById('razorCourseProgressCount');
        const bar = document.getElementById('razorCourseProgressBar');
        const pct = topic.lessons.length ? Math.round(passedCount / topic.lessons.length * 100) : 0;
        if (count) count.textContent = passedCount + ' / ' + topic.lessons.length;
        if (bar) bar.style.width = pct + '%';

        document.querySelectorAll('[data-forms-course-link]').forEach(link => {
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
            if (status) status.textContent = passed ? 'Test passed' : (unlocked ? 'Ready to start' : 'Locked');
        });
    }

    function el(tag, className, text) {
        const node = document.createElement(tag);
        if (className) node.className = className;
        if (text !== undefined) node.textContent = text;
        return node;
    }

    function buildLessonCheck(main, topic, current, store) {
        const url = normalize(current.url);
        const index = current.lessonIndex;
        const passed = isPassed(store, url);
        const record = store[url] || {};
        const next = index + 1 < topic.lessons.length ? topic.lessons[index + 1] : null;
        const wrap = el('div', 'container razor-course-page');
        const card = el('section', 'razor-gate-card');
        const kicker = el('div', 'razor-gate-kicker', 'Forms Mastery · Lesson ' + String(index + 1).padStart(2, '0') + ' check');
        const title = el('h2', '', passed ? 'Lesson passed' : 'Finish the lesson, then pass the check');
        const intro = el('p', '', passed
            ? 'Your result is saved. You can review this lesson whenever you like.'
            : 'When you have read the lesson and tried the practice, confirm below. Answer all 3 questions and get at least 2 right to unlock the next lesson.');
        card.append(kicker, title, intro);

        const complete = el('button', 'razor-gate-start', record.completed && !passed ? 'Continue to the lesson check' : 'I finished this lesson and practice');
        complete.type = 'button';
        complete.hidden = passed;
        card.appendChild(complete);

        const test = el('div', 'razor-gate-test');
        test.hidden = !record.completed || passed;
        const questions = checks[index] || [];
        let score = 0;
        let answered = 0;
        const result = el('div', 'razor-gate-result');
        result.setAttribute('aria-live', 'polite');
        const retry = el('button', 'razor-gate-retry', 'Try the test again');
        retry.type = 'button';
        retry.hidden = true;
        const success = el('div', 'razor-gate-success', '');
        success.hidden = true;
        const nextLink = el('a', 'razor-gate-next', next ? 'Next lesson' : 'Back to Forms Mastery');
        nextLink.href = next ? next.url : '/FormsMastery';
        nextLink.innerHTML = next ? 'Next lesson <i class="fas fa-arrow-right"></i>' : 'Back to Forms Mastery <i class="fas fa-arrow-right"></i>';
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
                question.querySelector('.razor-gate-explanation')?.classList.remove('show');
            });
        }

        questions.forEach((item, questionIndex) => {
            const question = el('div', 'razor-gate-question');
            question.appendChild(el('h3', '', (questionIndex + 1) + '. ' + item[0]));
            const options = el('div', 'razor-gate-options');
            const explanation = el('p', 'razor-gate-explanation', item[3]);
            item[1].forEach((text, optionIndex) => {
                const option = el('button', 'razor-gate-option', text);
                option.type = 'button';
                option.addEventListener('click', () => {
                    if (question.dataset.answered) return;
                    question.dataset.answered = 'true';
                    answered++;
                    if (optionIndex === item[2]) {
                        score++;
                        option.classList.add('correct');
                    } else {
                        option.classList.add('wrong');
                        options.children[item[2]]?.classList.add('correct');
                    }
                    options.querySelectorAll('button').forEach(button => { button.disabled = true; });
                    explanation.classList.add('show');
                    if (answered !== questions.length) return;

                    if (score >= FORMS_PASS_MARK) {
                        store[url] = { completed: true, passed: true, passedAt: new Date().toISOString() };
                        writeStore(store);
                        api()?.setDone(url, true);
                        result.textContent = 'Passed — ' + score + ' of ' + questions.length + ' correct. The next lesson is open.';
                        result.classList.add('pass');
                        success.hidden = false;
                        success.textContent = next ? 'Great work. Your next Forms Mastery lesson is unlocked.' : 'You finished Forms Mastery. Great work!';
                        nextLink.hidden = false;
                        complete.hidden = true;
                        title.textContent = 'Lesson passed';
                        intro.textContent = 'Your result is saved. You can review this lesson whenever you like.';
                        test.hidden = true;
                        refreshPage();
                    } else {
                        result.textContent = 'You got ' + score + ' of ' + questions.length + '. Review the explanations and try again. You need ' + FORMS_PASS_MARK + ' correct.';
                        result.classList.add('fail');
                        retry.hidden = false;
                    }
                });
                options.appendChild(option);
            });
            question.append(options, explanation);
            test.appendChild(question);
        });

        retry.addEventListener('click', resetTest);
        complete.addEventListener('click', () => {
            store[url] = { ...(store[url] || {}), completed: true, passed: false };
            writeStore(store);
            complete.hidden = true;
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
        const wrap = el('div', 'container razor-course-page');
        const panel = el('section', 'razor-locked-panel');
        const icon = el('i', 'fas fa-lock');
        icon.setAttribute('aria-hidden', 'true');
        panel.append(icon, el('h1', '', 'This Forms Mastery lesson is locked'), el('p', '', 'Finish the lesson before this one and pass its check to continue.'));
        const back = el('a', '', 'Go to the previous lesson: ' + previous.title);
        back.href = previous.url;
        panel.appendChild(back);
        wrap.appendChild(panel);
        main.appendChild(wrap);
    }

    function refreshPage() {
        const progress = api();
        const topic = progress?.catalog?.byTopic?.[TOPIC];
        if (!topic) return;
        const store = readStore();
        syncProgress(store, topic);
        if (normalize(window.location.pathname) === '/FormsMastery') {
            updateOverview(topic, store);
        }

        const currentUrl = normalize(window.location.pathname);
        const current = progress.catalog.byUrl[currentUrl];
        if (!current || current.topicSlug !== TOPIC) return;
        const main = document.querySelector('main.main-content');
        if (!main) return;

        if (main.dataset.formsGateRendered !== 'true') {
            main.dataset.formsGateRendered = 'true';
            if (current.lessonIndex > 0) {
                const previous = topic.lessons[current.lessonIndex - 1];
                if (!isPassed(store, previous.url)) {
                    showLocked(main, previous);
                    return;
                }
            }
            buildLessonCheck(main, topic, current, store);
        }

        main.querySelectorAll('a[href^="/FormsMastery/"]').forEach(link => {
            const url = normalize(link.getAttribute('href'));
            const index = topic.lessons.findIndex(lesson => normalize(lesson.url) === url);
            if (index < 0) return;
            const unlocked = index === 0 || isPassed(store, topic.lessons[index - 1].url);
            link.setAttribute('aria-disabled', unlocked ? 'false' : 'true');
            link.tabIndex = unlocked ? 0 : -1;
            link.classList.toggle('razor-link-locked', !unlocked);
        });
    }

    function blockLockedLinks() {
        document.addEventListener('click', event => {
            const link = event.target.closest('a[href^="/FormsMastery/"]');
            if (!link || link.getAttribute('aria-disabled') !== 'true') return;
            event.preventDefault();
        });
    }

    document.addEventListener('DOMContentLoaded', () => {
        blockLockedLinks();
        refreshPage();
    });
    document.addEventListener('cmh:progresschange', refreshPage);
    document.addEventListener('cmh:progressreset', () => {
        try { localStorage.removeItem(FORMS_STORE_KEY); } catch (_) { }
        refreshPage();
    });
})();
