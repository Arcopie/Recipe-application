$(function () {
    $('.recipe-image-input').each(function () {
        var $input = $(this);
        var $preview = $input.closest('form').find('.recipe-image-preview');
        var $image = $preview.find('img');
        var extensions = $input.attr('accept').split(',');
        var maxMb = Number($input.data('max-mb'));
        var objectUrl = null;

        function getError() {
            var file = $input[0].files[0];
            if (!file) {
                return null;
            }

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

        if ($.validator && $input.closest('form').data('validator')) {
            $.validator.addMethod('recipeImage', function () {
                return getError() === null;
            }, function () {
                return getError();
            });

            $input.rules('add', { recipeImage: true });
        }

        $input.on('change', function () {
            if ($.validator && $input.closest('form').data('validator')) {
                $input.valid();
            }

            if (objectUrl) {
                URL.revokeObjectURL(objectUrl);
                objectUrl = null;
            }

            var file = this.files[0];
            var showPreview = Boolean(file) && getError() === null;

            if (showPreview) {
                objectUrl = URL.createObjectURL(file);
                $image.attr('src', objectUrl);
            } else {
                $image.removeAttr('src');
            }

            $preview.toggleClass('d-none', !showPreview);
        });
    });
});