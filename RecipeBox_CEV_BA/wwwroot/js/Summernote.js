if (window.jQuery && $.validator) {
    $.validator.setDefaults({
        ignore: ':hidden:not(.summernote)'
    });

    $.validator.addMethod('summernoteText', function (value) {
        var doc = new DOMParser().parseFromString(value || '', 'text/html');
        return doc.body.textContent.trim().length > 0;
    });
}

$(function () {
    $('.summernote').each(function () {
        var $textarea = $(this);

        $textarea.summernote({
            height: 300,
            minHeight: 200,
            tabsize: 2,
            placeholder: 'Modul de preparare...',
            disableDragAndDrop: true,
            styleTags: ['p', 'blockquote', 'h3', 'h4', 'h5'],
            toolbar: [
                ['style', ['style']],
                ['font', ['bold', 'italic', 'underline', 'clear']],
                ['para', ['ul', 'ol']],
                ['insert', ['link']],
                ['misc', ['undo', 'redo']]
            ],
            callbacks: {
                onChange: function (contents) {
                    $textarea.val(contents);
                    if ($textarea.hasClass('input-validation-error')) {
                        $textarea.valid();
                    }
                },
                onBlur: function () {
                    $textarea.valid();
                }
            }
        });

        if ($.validator && $textarea.closest('form').data('validator')) {
            $textarea.rules('add', {
                summernoteText: true,
                messages: {
                    summernoteText: $textarea.data('val-required') || 'Campul este obligatoriu'
                }
            });
        }
    });
});
