/* Visual Studio Dark+ style syntax highlighting for code cards. */
(function () {
    'use strict';

    const KEYWORDS = new Set([
        'using', 'namespace', 'class', 'public', 'private', 'protected', 'internal', 'static',
        'readonly', 'const', 'get', 'set', 'new', 'var', 'void', 'string', 'int', 'decimal',
        'bool', 'double', 'long', 'true', 'false', 'null', 'is', 'not', 'and', 'or',
        'namespace', 'interface', 'record', 'struct', 'enum', 'this', 'base',
        'CREATE', 'DATABASE', 'GO', 'TABLE', 'SELECT', 'FROM', 'WHERE', 'AND', 'INSERT', 'INTO',
        'VALUES', 'UPDATE', 'DELETE', 'ORDER', 'BY', 'AS', 'ON', 'PRIMARY', 'KEY'
    ]);

    const CONTROL = new Set([
        'async', 'await', 'return', 'if', 'else', 'foreach', 'for', 'while', 'in',
        'try', 'catch', 'switch', 'case', 'break', 'continue', 'throw'
    ]);

    const TYPES = new Set([
        'DbContext', 'DbContextOptions', 'DbSet', 'PageModel', 'IActionResult', 'ActionResult',
        'Task', 'List', 'SelectList', 'IFormFile', 'IWebHostEnvironment', 'ModelBuilder',
        'ModelState', 'TempData', 'User', 'DateOnly', 'TimeOnly', 'DateTime', 'Employee',
        'CompanySuiteDbContext', 'LeaveRequest', 'TimeEntry', 'JobOpening', 'Candidate',
        'CompanyAsset', 'PurchaseRequest', 'PolicyDocument', 'WorkOrder', 'InventoryItem',
        'WorkOrderPart', 'AuditEvent', 'DashboardSummary'
    ]);

    function escapeHtml(value) {
        return String(value).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
    }

    function span(className, text) {
        return '<span class="tok-' + className + '">' + escapeHtml(text) + '</span>';
    }

    function detectLanguage(codeEl, text) {
        const card = codeEl.closest('.razor-code-card');
        const declared = card && card.getAttribute('data-lang');
        if (declared) return declared;
        if (/^\s*(CREATE|SELECT|INSERT|UPDATE|DELETE|GO)\b/im.test(text)) return 'sql';
        if (/@page|@model|asp-for|asp-page|<\/?[A-Za-z]/.test(text)) return 'razor';
        if (/^\s*(dotnet|cd\s|mkdir\s)/im.test(text)) return 'shell';
        return 'csharp';
    }

    const TOKEN = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/|--[^\n]*)|("(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|@"(?:""|[^"])*")|(@[A-Za-z_][A-Za-z0-9_]*)|(<\/?[A-Za-z][A-Za-z0-9-]*|\/?>)|(\b\d+(?:\.\d+)?[mM]?\b)|([A-Za-z_][A-Za-z0-9_-]*)|([{}()[\];:=,+\-*\/&!?.<>|]+)/g;

    function highlight(text, lang) {
        let result = '';
        let last = 0;
        let match;
        TOKEN.lastIndex = 0;
        while ((match = TOKEN.exec(text)) !== null) {
            if (match.index > last) result += escapeHtml(text.slice(last, match.index));
            const token = match[0];
            const before = text.slice(0, match.index);
            const after = text.slice(TOKEN.lastIndex);
            const insideTag = lang === 'razor' && before.lastIndexOf('<') > before.lastIndexOf('>');
            const lineStart = before.slice(before.lastIndexOf('\n') + 1).trim() === '';
            let kind = '';

            if (match[1]) {
                if (lang === 'sql' || !token.startsWith('--')) kind = 'comment';
            } else if (match[2]) {
                kind = 'string';
            } else if (match[3]) {
                kind = 'razor';
            } else if (match[4]) {
                kind = 'tag';
            } else if (match[5]) {
                kind = 'number';
            } else if (match[6]) {
                if (insideTag && /^\s*=/.test(after)) kind = 'attr';
                else if (lang === 'shell' && lineStart) kind = 'cmd';
                else if (lang === 'shell' && token.startsWith('-')) kind = 'attr';
                else if (CONTROL.has(token)) kind = 'control';
                else if (KEYWORDS.has(token) || (lang === 'sql' && KEYWORDS.has(token.toUpperCase()))) kind = 'keyword';
                else if (TYPES.has(token) || /^[A-Z][A-Za-z0-9_]*$/.test(token)) kind = 'type';
                else if (/^\s*\(/.test(after)) kind = 'method';
            } else if (match[7]) {
                kind = 'op';
            }

            result += kind ? span(kind, token) : escapeHtml(token);
            last = TOKEN.lastIndex;
        }
        if (last < text.length) result += escapeHtml(text.slice(last));
        return result;
    }

    function run(root) {
        const scope = root || document;
        scope.querySelectorAll('.razor-code-card pre code').forEach(codeEl => {
            if (codeEl.dataset.cmhHighlighted === 'true') return;
            const text = codeEl.textContent;
            if (!text || !text.trim()) return;
            codeEl.innerHTML = highlight(text, detectLanguage(codeEl, text));
            codeEl.dataset.cmhHighlighted = 'true';
        });
    }

    window.CMHHighlight = { run: run, highlight: highlight };
    document.addEventListener('DOMContentLoaded', () => run(document));
})();
