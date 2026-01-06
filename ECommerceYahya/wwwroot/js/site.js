// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Theme toggle: persists in localStorage and applies Bootstrap data-bs-theme
(function () {
	const key = 'theme';
	const saved = localStorage.getItem(key) || 'light';
	document.documentElement.setAttribute('data-bs-theme', saved);

	const btn = document.getElementById('themeToggle');
	if (btn) {
		btn.addEventListener('click', function () {
			const current = document.documentElement.getAttribute('data-bs-theme') || 'light';
			const next = current === 'light' ? 'dark' : 'light';
			document.documentElement.setAttribute('data-bs-theme', next);
			localStorage.setItem(key, next);
		});
	}
})();
