$(function () {
    $('#datePicker').daterangepicker({
        singleDatePicker: true,
        showDropdowns: true,
        autoApply: true,
        timePicker: false,
        locale: {
            format: 'MM/DD/YYYY'
        }
    });
});