// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Ajax-запросы для пейджера
$(document).ready(function () {
    // Подписка на событие click для всех ссылок пейджера (элементы с классом page-link)
    $(document).on('click', '.page-link', function (e) {
        e.preventDefault();
        
        var url = $(this).attr('href');
        if (url && url !== '#') {
            // Загрузка частичного представления через Ajax используя метод load()
            $('#productListContainer').load(url);
        }
    });
});