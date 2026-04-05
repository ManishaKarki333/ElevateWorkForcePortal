// Save Job functionality
$(document).ready(function () {
    $('.save-job-btn').click(function () {
        var btn = $(this);
        var jobId = btn.data('job-id');

        $.post('/Job/SaveJob', { jobId: jobId }, function (response) {
            if (response.success) {
                if (btn.find('i').hasClass('far')) {
                    btn.html('<i class="fas fa-bookmark"></i> Saved');
                    btn.removeClass('btn-outline-warning').addClass('btn-warning');
                } else {
                    btn.html('<i class="far fa-bookmark"></i> Save for Later');
                    btn.removeClass('btn-warning').addClass('btn-outline-warning');
                }
            }
        });
    });
});