document.addEventListener('DOMContentLoaded', () => {

    const openColetaButtons = document.querySelectorAll('.card .btn-primary');
    const openFeedbackButtons = document.querySelectorAll('.card .btn-secondary');
    const modals = document.querySelectorAll('.modal');

    openColetaButtons.forEach(button => {
        button.addEventListener('click', () => {
            const modal = document.getElementById('coletaModal');
            openModal(modal);
        });
    });

    openFeedbackButtons.forEach(button => {
        button.addEventListener('click', () => {
            const modal = document.getElementById('feedbackModal');
            openModal(modal);
        });
    });
    
    modals.forEach(modal => {
        const closeModalButtons = modal.querySelectorAll('[data-close-modal]');
        closeModalButtons.forEach(button => {
            button.addEventListener('click', () => {
                closeModal(modal);
            });
        });

        modal.addEventListener('click', (event) => {
            if (event.target === modal) {
                closeModal(modal);
            }
        });
    });

    function openModal(modal) {
        if (modal == null) return;
        modal.classList.add('active');
    }

    function closeModal(modal) {
        if (modal == null) return;
        modal.classList.remove('active');
    }
    
    const optionButtons = document.querySelectorAll('.btn-option');
    optionButtons.forEach(button => {
        button.addEventListener('click', () => {
            const parentGroup = button.closest('.btn-group');
            if (parentGroup) {
               parentGroup.querySelectorAll('.btn-option').forEach(btn => btn.classList.remove('selected'));
            }
            
            button.classList.add('selected');
        });
    });
});