const API_URL = 'https://barsac-oms-api-production.up.railway.app/api/producto';

$(document).ready(function () {
    // Inicializar DataTables básico vacío
    $('#dataTableProductos').DataTable();

    // Cargar los productos reales desde el backend
    obtenerProductos();
});

// 1. TRAER Y MAPEAR PRODUCTOS EN LA TABLA
async function obtenerProductos() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error('Error en la respuesta del servidor');

        const productos = await response.json();

        // Ordenar alfabéticamente por nombre
        productos.sort((a, b) => a.nombre.localeCompare(b.nombre, 'es', { sensitivity: 'base' }));

        let filas = '';

        productos.forEach(prod => {
            filas += `
                <tr>
                    <td>${prod.id}</td>
                    <td class="font-weight-bold ">${prod.nombre}</td>
                    <td>$ ${prod.precioAdultoEfectivo.toLocaleString('es-AR', { minimumFractionDigits: 2 })}</td>
                    <td>$ ${prod.precioAdultoTransf.toLocaleString('es-AR', { minimumFractionDigits: 2 })}</td>
                    <td>$ ${prod.precioNinoEfectivo.toLocaleString('es-AR', { minimumFractionDigits: 2 })}</td>
                    <td>$ ${prod.precioNinoTransf.toLocaleString('es-AR', { minimumFractionDigits: 2 })}</td>
                    <td>
                        <button class="btn btn-primary btn-sm btn-circle" title="Editar" onclick="abrirModalEditar(${prod.id})"><i class="fas fa-pen"></i></button>
                        <button class="btn btn-danger btn-sm btn-circle" title="Eliminar" onclick="eliminarProducto(${prod.id})"><i class="fas fa-trash"></i></button>
                    </td>
                </tr>
            `;
        });

        // Destruimos la tabla vieja para renderizar el nuevo html limpio de forma fluida
        $('#dataTableProductos').DataTable().destroy();
        $('#productosBody').html(filas);
        $('#dataTableProductos').DataTable();

    } catch (error) {
        console.error('Error al obtener productos:', error);
    }
}

// 2. PREPARAR FORMULARIO PARA UN NUEVO PRODUCTO
function abrirModalNuevo() {
    $('#modalProductoTitle').html('<i class="fas fa-box text-info mr-2"></i> Nuevo Producto');
    $('#productoId').val('');
    $('#formProducto')[0].reset();
    $('#modalAgregarProducto').modal('show');
}

// 3. EDITAR: BUSCAR DATOS ACTUALES Y CARGARLOS EN EL MODAL
async function abrirModalEditar(id) {
    try {
        const response = await fetch(`${API_URL}/${id}`);
        if (!response.ok) throw new Error('No se pudo traer el producto');

        const prod = await response.json();
        console.log("Datos recibidos del backend:", prod);

        // Cambiamos el título
        $('#modalProductoTitle').html('<i class="fas fa-pen text-info mr-2"></i> Editar Producto / Precios');

        // Metemos los datos dentro de las cajas correspondientes
        $('#productoId').val(prod.id);
        $('#prodNombre').val(prod.nombre);
        $('#precioAdultoEfectivo').val(prod.precioAdultoEfectivo);
        $('#precioAdultoTransf').val(prod.precioAdultoTransf);
        $('#precioNinoEfectivo').val(prod.precioNinoEfectivo);
        $('#precioNinoTransf').val(prod.precioNinoTransf);

        // Abrimos el modal manualmente sin riesgo de que se resetee
        $('#modalAgregarProducto').modal('show');
    } catch (error) {
        console.error('Error al editar:', error);
    }
}

// 4. ACCIÓN DE GUARDAR (ALTA O MODIFICACIÓN)
$('#formProducto').on('submit', async function (e) {
    e.preventDefault();

    const id = $('#productoId').val();

    const productoData = {
        nombre: $('#prodNombre').val(),
        precioAdultoEfectivo: parseFloat($('#precioAdultoEfectivo').val()),
        precioAdultoTransf: parseFloat($('#precioAdultoTransf').val()),
        precioNinoEfectivo: parseFloat($('#precioNinoNinoEfectivo')?.val() || $('#precioNinoEfectivo').val()),
        precioNinoTransf: parseFloat($('#precioNinoTransf').val())
    };

    try {
        let response;
        if (id) {
            // Modificación (PUT)
            response = await fetch(`${API_URL}/${id}`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ id: parseInt(id), ...productoData })
            });
        } else {
            // Alta (POST)
            response = await fetch(API_URL, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(productoData)
            });
        }

        if (response.ok) {
            $('#modalAgregarProducto').modal('hide');
            obtenerProductos(); // Recargar tabla
        } else {
            const motivo = response.status === 400 ? await response.text() : '';
            alert(motivo || 'Hubo un problema al procesar la solicitud en el servidor.');
        }
    } catch (error) {
        console.error('Error en la petición fetch:', error);
    }
});

// 5. ELIMINAR PRODUCTO
async function eliminarProducto(id) {
    if (confirm('¿Querés eliminar este producto? Se borrarán sus registros de precios asociados.')) {
        try {
            const response = await fetch(`${API_URL}/${id}`, {
                method: 'DELETE'
            });

            if (response.ok) {
                obtenerProductos();
            } else {
                const motivo = await response.text();
                alert(response.status === 400 && motivo ? motivo : 'No se pudo eliminar el producto de la base de datos.');
            }
        } catch (error) {
            console.error('Error al intentar eliminar:', error);
        }
    }
}

// 6. IMPRIMIR LISTA DE PRECIOS — con la estética del Manual de Marca Barsac
//    Paleta: Neon Mint #36ECDE (solo acentos, nunca texto sobre blanco), Core Navy #00203F,
//    negro y blanco (fondo de impresos). Títulos: Magmawave Caps (si está en fonts/, si no
//    Fira Sans), textos: Fira Sans. Recursos: bloque navy cortado a 12° con filete mint y
//    franjas de velocidad inclinadas a 12°.
async function imprimirListaPrecios() {
    try {
        const response = await fetch(API_URL);
        if (!response.ok) throw new Error('Error al obtener productos para imprimir');
        const productos = await response.json();

        // Ordenar alfabéticamente
        productos.sort((a, b) => a.nombre.localeCompare(b.nombre, 'es', { sensitivity: 'base' }));

        const fechaActual = new Date();
        const meses = ["ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO", "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE"];
        const mesAnio = `${meses[fechaActual.getMonth()]} ${fechaActual.getFullYear()}`;
        const fechaEmision = fechaActual.toLocaleDateString('es-AR');

        const precio = (n) => n ? `$ ${Number(n).toLocaleString('es-AR', { minimumFractionDigits: 0, maximumFractionDigits: 0 })}` : '—';
        const escapar = (t) => String(t ?? '').replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));

        const filas = productos.map(p => `
                <tr>
                    <td class="articulo">${escapar(p.nombre)}</td>
                    <td class="num">${precio(p.precioAdultoEfectivo)}</td>
                    <td class="num">${precio(p.precioAdultoTransf)}</td>
                    <td class="num grupo">${precio(p.precioNinoEfectivo)}</td>
                    <td class="num">${precio(p.precioNinoTransf)}</td>
                </tr>`).join('');

        const ventanaImpresion = window.open('', '_blank');
        ventanaImpresion.document.write(`<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="UTF-8">
    <base href="${location.origin}/">
    <title>Lista de precios · ${mesAnio} · Barsac</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=Fira+Sans:wght@300;400;600;700&display=swap" rel="stylesheet">
    <style>
        /* Tipografía de títulos del manual. Si se sube el archivo a wwwroot/fonts/, se usa sola. */
        @font-face {
            font-family: 'Magmawave Caps';
            src: url('fonts/MagmawaveCaps.woff2') format('woff2'), url('fonts/MagmawaveCaps.otf') format('opentype'), url('fonts/MagmawaveCaps.ttf') format('truetype');
            font-display: swap;
        }
        :root {
            --mint: #36ECDE;
            --navy: #00203F;
            --negro: #000000;
            --blanco: #FFFFFF;
            --gris: #F1F3F6;
            --linea: #D9DEE5;
            --texto-suave: #5B6B7D;
        }
        @page { size: A4 portrait; margin: 12mm 12mm 16mm; }
        * { box-sizing: border-box; }
        html, body { margin: 0; padding: 0; }
        body {
            font-family: 'Fira Sans', Arial, sans-serif;
            color: var(--navy);
            background: var(--blanco);
            -webkit-print-color-adjust: exact;
            print-color-adjust: exact;
        }
        .titulo-marca {
            font-family: 'Magmawave Caps', 'Fira Sans', Arial, sans-serif;
            text-transform: uppercase;
            font-weight: 700;
            letter-spacing: .04em;
        }

        /* ===== Encabezado: bloque navy cortado a 12° con filete mint ===== */
        .encabezado {
            position: relative;
            height: 118px;
            background: var(--negro);
            border-radius: 6px;
            overflow: hidden;
            margin-bottom: 14px;
        }
        .encabezado .bloque {
            position: absolute; inset: 0;
            background: var(--navy);
            clip-path: polygon(0 0, 78% 0, calc(78% - 25px) 100%, 0 100%); /* corte a ~12° */
        }
        .encabezado .filete {
            position: absolute; top: 0; bottom: 0;
            left: calc(78% + 6px); width: 7px;
            background: var(--mint);
            transform: skewX(-12deg);
            transform-origin: top;
        }
        .encabezado .logo {
            position: absolute; left: 22px; top: 50%;
            transform: translateY(-50%);
            height: 58px; /* isologotipo principal en blanco (mín. 120 px de ancho: acá ~177 px) */
        }
        .encabezado .titulos {
            position: absolute; left: 236px; top: 50%;
            transform: translateY(-50%);
            color: var(--blanco);
        }
        .rotulo {
            font-size: 9.5px; font-weight: 600;
            letter-spacing: .28em; text-transform: uppercase;
            color: var(--mint); /* mint sobre navy: permitido */
            margin-bottom: 4px;
        }
        .encabezado h1 { margin: 0; font-size: 30px; line-height: 1; color: var(--blanco); }
        .encabezado .emision { margin-top: 6px; font-size: 10px; color: #B8C4D2; letter-spacing: .06em; }
        /* Franjas de velocidad: 4, en mint, inclinadas a 12°, de mayor a menor */
        .franjas { position: absolute; right: 30px; bottom: 22px; display: flex; align-items: flex-end; gap: 9px; }
        .franjas span { display: block; width: 6px; background: var(--mint); transform: skewX(-12deg); }
        .franjas span:nth-child(1) { height: 64px; }
        .franjas span:nth-child(2) { height: 50px; }
        .franjas span:nth-child(3) { height: 36px; }
        .franjas span:nth-child(4) { height: 22px; }

        /* ===== Condiciones ===== */
        .condiciones {
            display: flex; flex-wrap: wrap; gap: 6px 18px;
            font-size: 9.5px; font-weight: 600; letter-spacing: .14em; text-transform: uppercase;
            color: var(--navy);
            padding: 0 2px 10px;
            border-bottom: 2px solid var(--navy);
            margin-bottom: 0;
        }
        .condiciones span::before {
            content: ''; display: inline-block; width: 4px; height: 10px; margin-right: 7px;
            background: var(--mint); transform: skewX(-12deg); vertical-align: -1px;
        }

        /* ===== Tabla ===== */
        table { width: 100%; border-collapse: collapse; font-size: 11.5px; }
        thead { display: table-header-group; } /* se repite en cada hoja */
        thead th {
            background: var(--navy); color: var(--blanco);
            font-weight: 600; font-size: 9.5px; letter-spacing: .16em; text-transform: uppercase;
            padding: 7px 10px;
        }
        thead tr.grupos th { font-size: 11px; letter-spacing: .2em; padding-top: 9px; padding-bottom: 3px; }
        thead tr.grupos th.grupo-titulo { border-bottom: 2px solid var(--mint); }
        thead tr.medios th { color: #C9D3DF; font-weight: 400; padding-top: 4px; }
        thead th.articulo-titulo { text-align: left; vertical-align: bottom; width: 40%; }
        thead th.sep { border-left: 3px solid var(--blanco); }
        tbody tr { page-break-inside: avoid; break-inside: avoid; }
        tbody tr:nth-child(even) td { background: var(--gris); }
        tbody td { padding: 5px 10px; border-bottom: 1px solid var(--linea); }
        td.articulo { font-weight: 600; }
        td.num { text-align: right; font-variant-numeric: tabular-nums; width: 15%; white-space: nowrap; }
        td.grupo { border-left: 3px solid var(--blanco); }

        /* ===== Pie: va en el tfoot, así se repite al final de cada hoja ===== */
        tfoot { display: table-footer-group; }
        tfoot td { padding: 10px 0 0; border: 0; background: transparent !important; }
        .pie {
            display: flex; justify-content: space-between; align-items: center;
            font-size: 8.5px; font-weight: 600; letter-spacing: .24em; text-transform: uppercase;
            color: var(--texto-suave);
            border-top: 1px solid var(--linea);
            padding-top: 5px;
        }
        .pie .marca { color: var(--navy); }
        .pie .marca::before {
            content: ''; display: inline-block; width: 18px; height: 3px; margin-right: 8px;
            background: var(--mint); transform: skewX(-12deg); vertical-align: 2px;
        }
        @media screen {
            body { max-width: 210mm; margin: 16px auto; padding: 0 12mm 30mm; }
        }
    </style>
</head>
<body>
    <header class="encabezado">
        <div class="bloque"></div>
        <div class="filete"></div>
        <img class="logo" src="img/isologotipo-blanco.png" alt="Barsac">
        <div class="titulos">
            <div class="rotulo">Lista de precios</div>
            <h1 class="titulo-marca">${mesAnio}</h1>
            <div class="emision">Emitida el ${fechaEmision}</div>
        </div>
        <div class="franjas"><span></span><span></span><span></span><span></span></div>
    </header>

    <div class="condiciones">
        <span>Precios sin IVA</span>
        <span>Válidos por 7 días</span>
        <span>Se congelan con la seña del trabajo</span>
    </div>

    <table>
        <thead>
            <tr class="grupos">
                <th rowspan="2" class="articulo-titulo">Artículo</th>
                <th colspan="2" class="grupo-titulo">Adultos</th>
                <th colspan="2" class="grupo-titulo sep">Niños</th>
            </tr>
            <tr class="medios">
                <th>Efectivo</th>
                <th>Transferencia</th>
                <th class="sep">Efectivo</th>
                <th>Transferencia</th>
            </tr>
        </thead>
        <tbody>${filas}
        </tbody>
        <tfoot>
            <tr><td colspan="5">
                <div class="pie">
                    <span class="marca">Barsac · Indumentaria deportiva</span>
                    <span>Rafaela · Santa Fe</span>
                </div>
            </td></tr>
        </tfoot>
    </table>
</body>
</html>`);
        ventanaImpresion.document.close();
        ventanaImpresion.focus();

        // Esperar a que carguen el logo y las tipografías antes de imprimir
        const listo = async () => {
            try {
                const img = ventanaImpresion.document.querySelector('.logo');
                if (img && !img.complete) await new Promise(r => { img.onload = img.onerror = r; });
                if (ventanaImpresion.document.fonts) await ventanaImpresion.document.fonts.ready;
            } catch { /* si algo falla, se imprime igual */ }
            ventanaImpresion.print();
            ventanaImpresion.close();
        };
        setTimeout(listo, 300);

    } catch (error) {
        console.error('Error al generar la impresión:', error);
        alert('No se pudo generar la lista para imprimir.');
    }
}
