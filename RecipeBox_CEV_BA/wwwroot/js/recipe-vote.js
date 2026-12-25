$(function () {
    $('.recipe-vote-form').on('submit', function (event) {
        event.preventDefault();

        var $form = $(this);
        var $button = $form.find('button');
        var $error = $form.find('.vote-error').empty();

        $button.prop('disabled', true);

        $.post($form.attr('action'), $form.serialize())
            .done(function (result) {
                $button
                    .attr('aria-pressed', String(result.voted))
                    .attr('title', result.voted ? 'Anuleaza votul' : 'Voteaza reteta');
                $form.find('.vote-heart').text(result.voted ? '\u2665' : '\u2661');
                $form.find('.vote-count').text(result.count === 1 ? '1 vot' : result.count + ' voturi');
            })
            .fail(function (xhr) {
                if (xhr.status === 401) {
                    window.location.href = $form.data('login-url');
                    return;
                }

                $error.text('Votul nu a putut fi salvat. Reincarca pagina si incearca din nou.');
            })
            .always(function () {
                $button.prop('disabled', false).trigger('focus');
            });
    });
});