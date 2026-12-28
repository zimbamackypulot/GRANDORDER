// No inline scripts are allowed by the security policy, so the two small behaviours live here.
document.addEventListener("submit", function (e) {
    var message = e.target.getAttribute("data-confirm");
    if (message && !window.confirm(message)) e.preventDefault();
});
document.addEventListener("click", function (e) {
    if (e.target.hasAttribute("data-print")) window.print();
});
