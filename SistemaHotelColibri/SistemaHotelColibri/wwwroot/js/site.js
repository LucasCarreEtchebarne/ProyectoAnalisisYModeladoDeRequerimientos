// Menú lateral: si hay opciones más abajo de lo que se ve, muestra "Más opciones" para bajar hasta ellas.
(function () {
    const menu = document.getElementById('menuLateral');
    const boton = document.getElementById('sidebarMas');
    if (!menu || !boton) return;

    function revisar() {
        const quedaAbajo = menu.scrollHeight - menu.clientHeight - menu.scrollTop > 24;
        boton.classList.toggle('d-none', !quedaAbajo);
    }

    boton.addEventListener('click', function () {
        menu.scrollTo({ top: menu.scrollHeight, behavior: 'smooth' });
    });
    menu.addEventListener('scroll', revisar, { passive: true });
    window.addEventListener('resize', revisar);

    // La opción de la página actual siempre queda a la vista.
    menu.querySelector('.sidebar-link.active')?.scrollIntoView({ block: 'nearest' });
    revisar();
})();

document.querySelectorAll('table.tabla-datos').forEach(function (tabla) {
    const filasEncabezado = tabla.querySelectorAll('thead tr');
    if (filasEncabezado.length === 0) return;

    const titulos = Array.from(filasEncabezado[filasEncabezado.length - 1].children).map(function (th) {
        return th.textContent.trim();
    });

    tabla.querySelectorAll('tbody tr').forEach(function (fila) {
        Array.from(fila.children).forEach(function (celda, indice) {
            if (celda.hasAttribute('colspan') || !titulos[indice] || titulos[indice] === 'Acciones') return;
            celda.setAttribute('data-label', titulos[indice]);
        });
    });
});

// Los mensajes de éxito se cierran solos después de 5 segundos
document.querySelectorAll('.alert-success.alert-dismissible').forEach(function (alerta) {
    setTimeout(function () {
        bootstrap.Alert.getOrCreateInstance(alerta).close();
    }, 5000);
});

document.querySelectorAll('form[data-procesando]').forEach(function (formulario) {
    formulario.addEventListener('submit', function () {
        if (window.jQuery && jQuery.fn.valid && !jQuery(formulario).valid()) return;
        const boton = formulario.querySelector('button[type="submit"]');
        boton.disabled = true;
        boton.innerHTML = '<span class="spinner-border spinner-border-sm"></span> ' + formulario.dataset.procesando;
    });
});

// Modal de confirmación para formularios con data-confirmar
(function () {
    const modalElemento = document.getElementById('modalConfirmacion');
    if (!modalElemento) return;

    const modal = new bootstrap.Modal(modalElemento);
    const texto = document.getElementById('modalConfirmacionTexto');
    const aceptar = document.getElementById('modalConfirmacionAceptar');
    let formularioPendiente = null;

    document.addEventListener('submit', function (evento) {
        const formulario = evento.target;
        if (!formulario.matches('form[data-confirmar]') || formulario.dataset.confirmado === 'si') return;

        evento.preventDefault();
        formularioPendiente = formulario;
        texto.textContent = formulario.dataset.confirmar;
        aceptar.textContent = formulario.dataset.confirmarBoton || 'Confirmar';
        modal.show();
    });

    aceptar.addEventListener('click', function () {
        if (!formularioPendiente) return;
        formularioPendiente.dataset.confirmado = 'si';
        modal.hide();
        formularioPendiente.submit();
    });
})();
