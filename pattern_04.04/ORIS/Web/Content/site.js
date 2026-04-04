(function () {
  'use strict';

  // ——— Плавный скролл по якорям ———
  function initSmoothScroll() {
    document.querySelectorAll('a[href^="#"]').forEach(function (link) {
      var href = link.getAttribute('href');
      if (href === '#') return;
      var target = document.querySelector(href);
      if (!target) return;
      link.addEventListener('click', function (e) {
        e.preventDefault();
        target.scrollIntoView({ behavior: 'smooth', block: 'start' });
      });
    });
  }

  // ——— WYSIWYG (Quill) для поля «Описание» ———
  function initDescriptionEditor() {
    var editorEl = document.getElementById('description-editor');
    var textarea = document.getElementById('Description');
    if (!editorEl || !textarea) return;

    if (typeof Quill === 'undefined') {
      // Без Quill показываем обычный textarea, чтобы можно было писать описание
      editorEl.style.display = 'none';
      textarea.style.display = '';
      textarea.removeAttribute('aria-hidden');
      return;
    }

    var quill = new Quill(editorEl, {
      theme: 'snow',
      placeholder: 'Введите описание тура…',
      modules: {
        toolbar: [
          [{ header: [1, 2, 3, false] }],
          ['bold', 'italic', 'underline'],
          [{ list: 'ordered' }, { list: 'bullet' }],
          ['link'],
          ['clean']
        ]
      }
    });

    quill.root.innerHTML = textarea.value || '';
    editorEl.style.display = '';
    textarea.style.display = 'none';
    textarea.setAttribute('aria-hidden', 'true');

    var form = textarea.closest('form');
    if (form) {
      form.addEventListener('submit', function () {
        textarea.value = quill.root.innerHTML;
      });
    }
  }

  // ——— AJAX-удаление тура (без перезагрузки) ———
  function initAjaxDelete() {
    document.querySelectorAll('.js-ajax-delete').forEach(function (btn) {
      btn.addEventListener('click', function (e) {
        e.preventDefault();
        var id = btn.getAttribute('data-tour-id');
        if (!id) return;
        if (!confirm('Точно удалить тур?')) return;

        var card = btn.closest('.card');
        var url = '/tours/' + id + '/delete';

        fetch(url, {
          method: 'POST',
          redirect: 'manual',
          headers: { 'X-Requested-With': 'XMLHttpRequest' }
        })
          .then(function (response) {
            if (response.ok || response.status === 302 || response.type === 'opaqueredirect') {
              if (card && card.parentNode) card.remove();
            } else {
              alert('Ошибка при удалении тура. Попробуйте удалить через кнопку «Удалить».');
            }
          })
          .catch(function () {
            alert('Ошибка сети. Проверьте подключение и попробуйте снова.');
          });
      });
    });
  }

  // ——— Валидация форм (регулярные выражения: e-mail, телефон) ———
  var emailRegex = /^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
  var phoneRegex = /^[\+]?[\d\s\-\(\)]{10,25}$/;

  function showFieldError(fieldId, message) {
    var el = document.getElementById(fieldId + '-error');
    if (el) { el.textContent = message || ''; el.style.display = message ? 'block' : 'none'; }
  }

  function initBookingValidation() {
    var form = document.getElementById('booking-form');
    if (!form) return;

    form.addEventListener('submit', function (e) {
      var name = (form.ClientName && form.ClientName.value || '').trim();
      var email = (form.ClientEmail && form.ClientEmail.value || '').trim();
      var phone = (form.ClientPhone && form.ClientPhone.value || '').trim();
      var valid = true;

      showFieldError('ClientName', '');
      showFieldError('ClientEmail', '');
      showFieldError('ClientPhone', '');

      if (name.length < 2) {
        showFieldError('ClientName', 'Укажите имя (не менее 2 символов).');
        valid = false;
      }
      if (!emailRegex.test(email)) {
        showFieldError('ClientEmail', 'Укажите корректный e-mail (например, name@example.com).');
        valid = false;
      }
      if (!phoneRegex.test(phone)) {
        showFieldError('ClientPhone', 'Укажите телефон: от 10 до 25 символов (например, +7 999 123-45-67).');
        valid = false;
      }

      if (!valid) e.preventDefault();
    });
  }

  // ——— Запуск после загрузки DOM ———
  function init() {
    initSmoothScroll();
    initDescriptionEditor();
    initAjaxDelete();
    initBookingValidation();
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }
})();
