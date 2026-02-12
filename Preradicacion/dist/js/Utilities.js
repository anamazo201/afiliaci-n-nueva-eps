
/**************************************************************
Máscara de entrada. Script creado por Tunait! (21/12/2004)
Si quieres usar este script en tu sitio eres libre de hacerlo con la condición de que permanezcan intactas estas líneas, osea, los créditos.
No autorizo a distribuír el código en sitios de script sin previa autorización
Si quieres distribuírlo, por favor, contacta conmigo.
Ver condiciones de uso en http://javascript.tunait.com/
tunait@yahoo.com 
****************************************************************/
var patron = new Array(2, 2, 4)
var patron2 = new Array(1, 3, 3, 3, 3)
function mascara(d, sep, pat, nums) {
    if (d.valant != d.value) {
        val = d.value
        largo = val.length
        val = val.split(sep)
        val2 = ''
        for (r = 0; r < val.length; r++) {
            val2 += val[r]
        }
        if (nums) {
            for (z = 0; z < val2.length; z++) {
                if (isNaN(val2.charAt(z))) {
                    letra = new RegExp(val2.charAt(z), "g")
                    val2 = val2.replace(letra, "")
                }
            }
        }
        val = ''
        val3 = new Array()
        for (s = 0; s < pat.length; s++) {
            val3[s] = val2.substring(0, pat[s])
            val2 = val2.substr(pat[s])
        }
        for (q = 0; q < val3.length; q++) {
            if (q == 0) {
                val = val3[q]
            }
            else {
                if (val3[q] != "") {
                    val += sep + val3[q]
                }
            }
        }
        d.value = val
        d.valant = val
    }
}

//Función que permite solo escribir números
function ValorNum() {
    if ((event.keyCode < 48) || (event.keyCode > 57)) event.returnValue = false;
}

function SoloTexto() {
    // e.value = e.value.toUpperCase();
    if ((event.keyCode != 32) && (event.keyCode < 65) || (event.keyCode > 90) && (event.keyCode < 97) &&
        (event.keyCode > 122) && (event.keyCode != 164) && (event.keyCode != 165)) {
        event.returnValue = false;
    }
}

var nav4 = window.Event ? true : false;
function acceptNum(evt) {
    // NOTE: Backspace = 8, Enter = 13, '0' = 48, '9' = 57 
    var key = nav4 ? evt.which : evt.keyCode;
    return (key <= 13 || (key >= 48 && key <= 57)); // || key == 46));
}

function TextoNumero(evt) {
    //var key = nav4 ? evt.which : evt.keyCode;
    //return (key <= 32 || key == 95 || (key >= 48 && key <= 57) || (key >= 65 && key <= 90) || (key >= 97 && key <= 122));
    if ((event.keyCode == 45) && (event.keyCode != 32) && (event.keyCode < 48) || (event.keyCode > 57) && (event.keyCode < 65) || (event.keyCode > 90) && (event.keyCode < 97) || (event.keyCode > 122))
        event.returnValue = false;
}

function Direccion(evt) {
    //var key = nav4 ? evt.which : evt.keyCode;
    //return (key <= 32 || key == 95 || (key >= 48 && key <= 57) || (key >= 65 && key <= 90) || (key >= 97 && key <= 122));
    if ((event.keyCode != 32) && (event.keyCode < 48) || (event.keyCode > 57) && (event.keyCode < 65) || (event.keyCode > 90) && (event.keyCode < 97) || (event.keyCode > 122))
        event.returnValue = false;
}


//Valida Solo Numeros y punto
function ValorNumeroPunto() {
    //if ((event.keyCode < 48) || (event.keyCode > 57) && (event.keyCode != 46)) event.returnValue = false;
    if ((event.keyCode < 48) || (event.keyCode > 57)) {
        if (event.keyCode == 46)
            event.returnValue = true;
        else
            event.returnValue = false;
    }
}


//Valida Solo Numeros y punto
function BloquearControl() {
    event.returnValue = false;
    //if ((event.keyCode > 0)) {        

    //}
}

function validar(obj) {
    num = obj.value.charAt(0);
    if (obj.value.length = 1) {
        if (num == '0') {
            //alert('Debe empezar por 6, 8 ó 9');
            obj.value = '';
            obj.focus();
        }
    }
}



//function format(input) {
//    var num = input.value.replace(/\./g, '');
//    if (!isNaN(num)) {
//        num = num.toString().split('').reverse().join('').replace(/(?=\d*\.?)(\d{3})/g, '$2.');
//        num = num.split('').reverse().join('').replace(/^[\.]/, '');
//        input.value = num;
//    }

//    else {
//        alert('Solo se permiten numeros');
//        input.value = input.value.replace(/[^\d\.]*/g, '');
//    }
//}

function Texto(evt) {
    var key = nav4 ? evt.which : evt.keyCode;
    return (key <= 32 || key == 83 || key == 115) || (key == 78 || key == 110);
    //    var key = nav4 ? evt.which : evt.keyCode;
    //    return (key >= 65 && key <= 90) || (key >= 97 && key <= 122);
    //     if ((event.keyCode != 32) && (event.keyCode < 65) || (event.keyCode > 90) && (event.keyCode < 97) || (event.keyCode > 122))
    //		event.returnValue = false;
}

function ValorFecha() {
    if (((event.keyCode < 48) || (event.keyCode > 57)) &&  //Números
		event.keyCode != 45 && // -
		event.keyCode != 47)  // /
        event.returnValue = false;
}



/* ==========================================================
   Validaciones de Número de Documento
   ASP.NET WebForms 4.0 / Bootstrap
   ========================================================== */

// IdTipo que permiten ALFANUMÉRICO (según BD)
const TIPOS_ALFANUM = [1, 4, 6, 7]; // AS, CE, ME, PA

// Obtiene el IdTipo del DropDownList dentro de la misma fila (.row)
function obtenerTipoDocumento(txt) {

    if (!txt) return 0;

    // Subimos hasta la fila Bootstrap
    const fila = txt.closest('.row');
    if (!fila) return 0;

    // Buscamos el dropdown de tipo documento
    const ddl = fila.querySelector('.ddlTipoDoc');
    if (!ddl || !ddl.value) return 0;

    return parseInt(ddl.value, 10);
}

// Evento keypress: controla lo que se puede escribir
function validarNoDocumento(evt, txt) {

    const idTipo = obtenerTipoDocumento(txt);
    const key = evt.key;
    const code = evt.keyCode || evt.which;

    // Teclas de control permitidas
    if (
        code === 8 ||  // Backspace
        code === 9 ||  // Tab
        code === 13 || // Enter
        code === 37 || // Flecha izquierda
        code === 39 || // Flecha derecha
        code === 46 || // Delete
        evt.ctrlKey || evt.metaKey
    ) {
        return true;
    }

    // Tipos que permiten letras + números
    if (TIPOS_ALFANUM.includes(idTipo)) {
        return /^[a-zA-Z0-9]$/.test(key);
    }

    // Resto: solo números
    return /^[0-9]$/.test(key);
}

// Evento input: limpia lo pegado o escrito inválido
function limpiarNoDocumento(txt) {

    const idTipo = obtenerTipoDocumento(txt);
    if (!txt) return;

    if (TIPOS_ALFANUM.includes(idTipo)) {
        txt.value = txt.value.replace(/[^a-zA-Z0-9]/g, '').toUpperCase();
    } else {
        txt.value = txt.value.replace(/[^0-9]/g, '');
    }
}


function onChangeTipoDocumento(ddl) {
    if (!ddl) return;

    const fila = ddl.closest('.row');
    if (!fila) return;

    const txt = fila.querySelector('input[type="text"]');
    if (!txt) return;

    const idTipo = parseInt(ddl.value, 10);

    // Si NO permite alfanumérico → limpiar completamente
    if (!TIPOS_ALFANUM.includes(idTipo)) {
        txt.value = '';
    } else {
        // Si permite alfanumérico, solo limpia caracteres inválidos
        txt.value = txt.value.replace(/[^a-zA-Z0-9]/g, '').toUpperCase();
    }
    txt.focus();
}