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

            var requiredMessage = $input.data('required-message');
            if (requiredMessage) {
                $input.rules('add', { required: true, messages: { required: requiredMessage } });
            }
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
    var $sources = $form.find('input[name="VideoSource"]');
    var $sections = $form.find('[data-video-source]');
    var $link = $form.find('#VideoLink');
    var $linkPreview = $form.find('#videoLinkPreview');
    var linkError = null;
    var linkRequest = 0;
    var linkTimer = null;

    function validateLink() {
        if ($form.data('validator')) {
            $link.valid();
        }
    }

    function updateLinkPreview() {
        var link = $link.val().trim();
        var request = ++linkRequest;

        linkError = null;
        $linkPreview.empty();

        if (!link) {
            return;
        }

        $.get($link.data('preview-url'), { link: link })
            .done(function (html) {
                if (request === linkRequest) {
                    $linkPreview.html(html);
                    validateLink();
                }
            })
            .fail(function (xhr) {
                if (request === linkRequest && xhr.status === 400) {
                    linkError = xhr.responseText;
                    validateLink();
                }
            });
    }

    function showVideoSource() {
        var source = $sources.filter(':checked').val();

        $sections.each(function () {
            var active = $(this).data('video-source') === source;
            $(this).toggleClass('d-none', !active).find('input').prop('disabled', !active);
        });
    }

    if ($.validator && $form.data('validator')) {
        $.validator.addMethod('videoLink', function () {
            return linkError === null;
        }, function () {
            return linkError;
        });

        $link.rules('add', {
            required: true,
            videoLink: true,
            messages: { required: 'Adauga link-ul videoclipului' }
        });
    }

    $sources.on('change', showVideoSource);
    $link.on('input', function () {
        clearTimeout(linkTimer);
        linkTimer = setTimeout(updateLinkPreview, 400);
    });

    showVideoSource();
    if ($link.val()) {
        updateLinkPreview();
    }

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