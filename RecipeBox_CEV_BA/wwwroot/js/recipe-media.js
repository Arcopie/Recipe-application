$(function () {
    function getError(input) {
        var file = input.files[0];
        if (!file) {
            return null;
        }

        var extensions = input.accept.split(',');
        var maxMb = Number($(input).data('max-mb'));
        var name = file.name.toLowerCase();
        var allowed = extensions.some(function (extension) {
            return name.endsWith(extension);
        });

        if (!allowed) {
            return 'Sunt permise doar fisiere de tipul: ' + extensions.join(', ') + '.';
        }

        if (file.size > maxMb * 1024 * 1024) {
            return 'Fisierul nu poate depasi ' + maxMb + ' MB.';
        }

        return null;
    }

    if ($.validator) {
        $.validator.addMethod('recipeMedia', function (value, element) {
            return getError(element) === null;
        }, function (params, element) {
            return getError(element);
        });
    }

    $('.recipe-media-input').each(function () {
        var $input = $(this);
        var $preview = $($input.data('preview'));
        var $media = $preview.find('img, video');
        var hasValidator = $.validator && $input.closest('form').data('validator');
        var objectUrl = null;

        if (hasValidator) {
            $input.rules('add', { recipeMedia: true });
        }

        $input.on('change', function () {
            if (hasValidator) {
                $input.valid();
            }

            var file = this.files[0];
            var showPreview = Boolean(file) && getError(this) === null;
            var oldUrl = objectUrl;

            objectUrl = showPreview ? URL.createObjectURL(file) : null;

            if (showPreview) {
                $media.attr('src', objectUrl);
            } else {
                $media.removeAttr('src');
            }

            if ($media.is('video')) {
                $media[0].load();
            }

            if (oldUrl) {
                URL.revokeObjectURL(oldUrl);
            }

            $preview.toggleClass('d-none', !showPreview);
        });
    });

    var $form = $('.recipe-media-input').closest('form');
    var $submit = $form.find('button[type="submit"]');
    var submitText = $submit.text();

    $form.on('submit', function (event) {
        if (!event.isDefaultPrevented()) {
            $submit.prop('disabled', true).text('Se incarca...');
        }
    });

    $(window).on('pageshow', function () {
        $submit.prop('disabled', false).text(submitText);
    });
});