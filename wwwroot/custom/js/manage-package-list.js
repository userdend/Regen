/**
 * App Invoice List (js)
 */

'use strict';

document.addEventListener('DOMContentLoaded', function () {
  const dt_package_table = document.querySelector('.package-list-table');

  if (dt_package_table) {
    const dt_package = new DataTable(dt_package_table, {
      displayLength: 10,
      layout: {
        topStart: {
          rowClass: 'row m-3 justify-content-between',
          features: [
            {
              pageLength: {
                menu: [10, 25, 50, 100],
                text: 'Show_MENU_'
              },
              buttons: [
                {
                  text: '<i class="icon-base ri ri-add-line icon-16px me-md-1_5"></i><span class="d-md-inline-block d-none">Create Package</span>',
                  className: 'btn btn-primary',
                  action: function () {
                    window.location = '/Package/Add';
                  }
                }
              ]
            }
          ]
        },
        topEnd: {
          rowClass: 'row mx-2 justify-content-between',
          features: [
            {
              search: {
                placeholder: 'Search Invoice',
                text: '_INPUT_'
              }
            }
          ]
        },
        bottomStart: {
          rowClass: 'row mx-2 justify-content-between',
          features: ['info']
        },
        bottomEnd: 'paging'
      },
      language: {
        paginate: {
          next: '<i class="icon-base ri ri-arrow-right-s-line scaleX-n1-rtl icon-22px"></i>',
          previous: '<i class="icon-base ri ri-arrow-left-s-line scaleX-n1-rtl icon-22px"></i>',
          first: '<i class="icon-base ri ri-skip-back-mini-line scaleX-n1-rtl icon-22px"></i>',
          last: '<i class="icon-base ri ri-skip-forward-mini-line scaleX-n1-rtl icon-22px"></i>'
        }
      },
      responsive: {
        details: {
          display: DataTable.Responsive.display.modal({
            header: function (row) {
              const data = row.data();
              return 'Details of ' + data['client_name'];
            }
          }),
          type: 'column',
          renderer: function (api, rowIdx, columns) {
            const data = columns
              .map(function (col) {
                return col.title !== '' // ? Do not show row in modal popup if title is blank (for check box)
                  ? `<tr data-dt-row="${col.rowIndex}" data-dt-column="${col.columnIndex}">
                    <td>${col.title}:</td>
                    <td>${col.data}</td>
                  </tr>`
                  : '';
              })
              .join('');

            if (data) {
              const div = document.createElement('div');
              div.classList.add('table-responsive');
              const table = document.createElement('table');
              div.appendChild(table);
              table.classList.add('table');
              const tbody = document.createElement('tbody');
              tbody.innerHTML = data;
              table.appendChild(tbody);
              return div;
            }
            return false;
          }
        }
      },
      initComplete: function () {}
    });

    function updatePackageRow(row, isActive) {
      if (!row) return;

      // Update row appearance
      row.classList.toggle('table-secondary', !isActive);

      // Update action button
      const button = row.querySelector('.deactivate-record, .reactivate-record');

      if (!button) return;

      // Update button class
      button.classList.toggle('deactivate-record', isActive);
      button.classList.toggle('reactivate-record', !isActive);

      // Update tooltip
      button.setAttribute('title', isActive ? 'Deactivate Package' : 'Reactivate Package');

      // Update icon
      const icon = button.querySelector('i');

      if (icon) {
        icon.classList.toggle('ri-delete-bin-7-line', isActive);
        icon.classList.toggle('ri-refresh-line', !isActive);
      }
    }

    function deleteRecord(event) {
      const button = event.target.closest('.deactivate-record');

      if (!button) return;

      const id = button.dataset.id;
      const row = button.closest('tr');

      Swal.fire({
        title: 'Are you sure?',
        text: 'This credit package will be deactivated and no longer available for purchase.',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, deactivate it',
        cancelButtonText: 'Cancel',
        customClass: {
          confirmButton: 'btn btn-danger me-3',
          cancelButton: 'btn btn-label-secondary'
        },
        buttonsStyling: false
      }).then(async result => {
        if (!result.isConfirmed) return;

        try {
          Swal.fire({
            title: 'Processing...',
            text: 'Please wait while we deactivate the package.',
            allowOutsideClick: false,
            allowEscapeKey: false,
            showConfirmButton: false,
            didOpen: () => Swal.showLoading()
          });

          const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

          const response = await fetch(window.appUrls.deactivePackage, {
            method: 'POST',
            headers: {
              'Content-Type': 'application/x-www-form-urlencoded',
              RequestVerificationToken: token
            },
            body: new URLSearchParams({ id })
          });

          const data = await response.json().catch(() => ({
            success: false,
            message: 'Invalid server response. Please try again.'
          }));

          if (!response.ok) {
            throw new Error(data.message || 'Failed to deactivate package.');
          }

          updatePackageRow(row, false);

          Swal.fire({
            icon: 'success',
            title: 'Deactivated!',
            text: data.message,
            customClass: {
              confirmButton: 'btn btn-success'
            },
            buttonsStyling: false
          });
        } catch (error) {
          Swal.fire({
            icon: 'error',
            title: 'Oops...',
            text: error.message || 'Something went wrong.',
            customClass: {
              confirmButton: 'btn btn-primary'
            },
            buttonsStyling: false
          });
        }
      });
    }

    function reactivateRecord(event) {
      const button = event.target.closest('.reactivate-record');

      if (!button) return;

      const id = button.dataset.id;
      const row = button.closest('tr');

      Swal.fire({
        title: 'Reactivate package?',
        text: 'This package will become available for purchase again.',
        icon: 'question',
        showCancelButton: true,
        confirmButtonText: 'Yes, reactivate it',
        cancelButtonText: 'Cancel',
        customClass: {
          confirmButton: 'btn btn-success me-3',
          cancelButton: 'btn btn-label-secondary'
        },
        buttonsStyling: false
      }).then(async result => {
        if (!result.isConfirmed) return;

        try {
          Swal.fire({
            title: 'Processing...',
            text: 'Please wait while we reactivate the package.',
            allowOutsideClick: false,
            allowEscapeKey: false,
            showConfirmButton: false,
            didOpen: () => Swal.showLoading()
          });

          const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value;

          const response = await fetch(window.appUrls.reactivatePackage, {
            method: 'POST',
            headers: {
              'Content-Type': 'application/x-www-form-urlencoded',
              RequestVerificationToken: token
            },
            body: new URLSearchParams({ id })
          });

          const data = await response.json().catch(() => ({
            success: false,
            message: 'Invalid server response. Please try again.'
          }));

          if (!response.ok) {
            throw new Error(data.message || 'Failed to reactivate package.');
          }

          updatePackageRow(row, true);

          Swal.fire({
            icon: 'success',
            title: 'Reactivated!',
            text: data.message,
            customClass: {
              confirmButton: 'btn btn-success'
            },
            buttonsStyling: false
          });
        } catch (error) {
          Swal.fire({
            icon: 'error',
            title: 'Oops...',
            text: error.message || 'Something went wrong.',
            customClass: {
              confirmButton: 'btn btn-primary'
            },
            buttonsStyling: false
          });
        }
      });
    }

    // Event delegation
    document.addEventListener('click', function (event) {
      if (event.target.closest('.deactivate-record')) {
        deleteRecord(event);
      } else if (event.target.closest('.reactivate-record')) {
        reactivateRecord(event);
      }
    });

    // Initialize tooltips on each table draw
    dt_package.on('draw', function () {
      const tooltipTriggerList = document.querySelectorAll('[data-bs-toggle="tooltip"]');
      tooltipTriggerList.forEach(tooltipTriggerEl => {
        new bootstrap.Tooltip(tooltipTriggerEl, {
          boundary: document.body
        });
      });
    });
  }

  // Filter form control to default size
  // ? setTimeout used for multilingual table initialization
  setTimeout(() => {
    const elementsToModify = [
      { selector: '.dt-buttons .btn', classToRemove: 'btn-secondary' },
      { selector: '.dt-buttons ', classToAdd: 'd-block mb-0 w-auto', classToRemove: 'flex-wrap' },
      { selector: '.dt-length', classToAdd: 'd-flex align-items-center mx-2 my-md-5 my-0' },
      { selector: '.dt-length .form-select', classToRemove: 'form-select-sm' },
      { selector: '.dt-search', classToAdd: 'me-sm-0 me-4' },
      { selector: '.dt-layout-end .dt-search .form-control', classToRemove: 'form-control-sm' },
      {
        selector: '.dt-layout-end',
        classToRemove: 'justify-content-between ms-auto',
        classToAdd:
          'justify-content-md-between justify-content-center d-flex flex-wrap gap-sm-4 mb-sm-0 mb-5 mt-0 pe-md-3 ps-0'
      },
      {
        selector: '.dt-layout-start',
        classToRemove: 'd-md-flex justify-content-between',
        classToAdd: 'px-3 pe-md-0 mt-0 d-flex justify-content-md-between justify-content-center mt-md-0 mt-5'
      },
      { selector: '.dt-layout-table', classToRemove: 'row mt-2' },
      { selector: '.dt-layout-full', classToRemove: 'col-md col-12', classToAdd: 'table-responsive' }
    ];

    // Delete record
    elementsToModify.forEach(({ selector, classToRemove, classToAdd }) => {
      document.querySelectorAll(selector).forEach(element => {
        if (classToRemove) {
          classToRemove.split(' ').forEach(className => element.classList.remove(className));
        }
        if (classToAdd) {
          classToAdd.split(' ').forEach(className => element.classList.add(className));
        }
      });
    });
  }, 100);
});
