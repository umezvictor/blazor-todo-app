window.modalInterop = {
    showModal: function (id) {
        console.log(`Attempting to show modal with ID: ${id}`);
        const el = document.getElementById(id);
        if (!el) return;
        // Use Bootstrap 5 Modal API if available
        if (window.bootstrap && typeof window.bootstrap.Modal === 'function') {
            const modal = new bootstrap.Modal(el);
            modal.show();
            return;
        }
        
    },



    hideModal: function (id) {
        console.log(`Attempting to hide modal with ID: ${id}`);
        const el = document.getElementById(id);
        if (!el) return;
        console.log(`Attempting`);
        // Bootstrap 5 Modal API
        if (window.bootstrap && typeof window.bootstrap.Modal === 'function') {
            // Grab the *existing* instance, then hide
            let modal = bootstrap.Modal.getInstance(el);
            if (!modal) {
                modal = new bootstrap.Modal(el); // fallback, but this usually doesn't help for closing
            }
            modal.hide();
            return;
        }
       
    }
};