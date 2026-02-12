var ModalAfiliacion = (function () {
    var backdrop = null;
    function init() {
        backdrop = document.querySelector('.miModal-backdrop');
    }
    return {
        show: function () {
            if (!backdrop) init();
            backdrop.style.display = 'flex';
        },
        hide: function () {
            if (!backdrop) init();
            backdrop.style.display = 'none';
        }
    };
})();