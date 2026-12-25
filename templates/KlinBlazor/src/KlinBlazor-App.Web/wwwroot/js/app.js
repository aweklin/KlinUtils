// Runs in the <head>, so the saved theme is in place before the first paint.
(() => {
    const key = 'theme';
    const root = document.documentElement;
    const read = () => { try { return localStorage.getItem(key); } catch { return null; } };
    const system = () => matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    const apply = choice => { root.dataset.theme = choice === 'light' || choice === 'dark' ? choice : system(); };

    apply(read());
    matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => apply(read()));

    window.app = {
        getTheme: () => read() ?? 'system',
        setTheme: choice => {
            try { localStorage.setItem(key, choice); } catch { /* The choice then lasts until the page is reloaded. */ }
            apply(choice);
        },
        toggleTheme: () => window.app.setTheme(root.dataset.theme === 'dark' ? 'light' : 'dark'),
        submitForm: id => document.getElementById(id).requestSubmit()
    };
})();
