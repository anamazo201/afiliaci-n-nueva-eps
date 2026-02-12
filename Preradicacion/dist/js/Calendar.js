$(function () {

    var hoy = new Date();
    var mesAtual = hoy.getMonth() + 1;
    var anoFinal = hoy.getFullYear() + 1;

    $('[id$=txtRadicacionIni]').datepicker({
        
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        //yearRange: '2000:2024',
        "maxDate": new Date(anoFinal, mesAtual, 0),
        autoclose: true
    });

    $('[id$=txtRadicacion]').datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        "maxDate": new Date(anoFinal, mesAtual, 0),
        //yearRange: '2000:2024',
        autoclose: true
    });

    $('[id$=txtFTransaccionSAT]').datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        "maxDate": new Date(anoFinal, mesAtual, 0),
        //yearRange: '2000:2024',
        autoclose: true
    });
    
    $('[id$=txtRadicacionFin]').datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
        "maxDate": new Date(anoFinal, mesAtual, 0),
        //yearRange: '2000:2024',
        autoclose: true
    });
   

   $('[id$=txtFProduccionIni]').datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
       "maxDate": new Date(anoFinal, mesAtual, 0),
        //yearRange: '2000:2024',
        autoclose: true
    });

     $('[id$=txtFProduccionFin]').datepicker({
        dateFormat: 'dd/mm/yy',
        changeMonth: true,
        changeYear: true,
         "maxDate": new Date(anoFinal, mesAtual, 0),
        //yearRange: '2000:2023',
        autoclose: true
    });   

    $.datepicker.regional['es'] = {
        closeText: 'Cerrar',
        prevText: '<Ant',
        nextText: 'Sig>',
        currentText: 'Hoy',
        monthNames: ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'],
        monthNamesShort: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'],
        dayNames: ['Domingo', 'Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'],
        dayNamesShort: ['Dom', 'Lun', 'Mar', 'Mié', 'Juv', 'Vie', 'Sáb'],
        dayNamesMin: ['Do', 'Lu', 'Ma', 'Mi', 'Ju', 'Vi', 'Sá'],
        weekHeader: 'Sm',
        dateFormat: 'dd/mm/yy',
        firstDay: 1,
        isRTL: false,
        showMonthAfterYear: false,
        yearSuffix: '',
        beforeShow: function () {
            {
                $('.ui-datepicker').css('font-size', 12)
            }
        }
    };

    $.datepicker.setDefaults($.datepicker.regional['es']);

    //Timepicker
//    $("#time").timepicker({
//        showInputs: false
//    });
    $('[id$=time]').timepicker({
//    $('#time').timepicker({
        timeFormat: 'h:mm',
        showInputs: false
    });

});