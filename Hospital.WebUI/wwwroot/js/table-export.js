// table-export.js
(function($){
    "use strict";

    // Clone table and optionally filter selected rows
    function getFilteredTable(tableSelector) {
        let tableClone = $(tableSelector).clone();
        let selectedRows = tableClone.find('tbody tr').filter(function () {
            return $(this).find('td:first-child input[type="checkbox"]').is(':checked');
        });
        if (selectedRows.length > 0) {
            tableClone.find('tbody').empty().append(selectedRows);
        }
        // Remove first and last column if needed
        tableClone.find('th:first-child, td:first-child').remove();
        tableClone.find('th:last-child, td:last-child').remove();
        return tableClone;
    }

    // Export table to PDF
    function exportPDF(tableSelector, title = "Table") {
        const { jsPDF } = window.jspdf;
        const pdf = new jsPDF({ orientation: 'landscape', unit: 'mm', format: 'a4' });
        pdf.text(title, 10, 10);
        let tableClone = getFilteredTable(tableSelector);
        pdf.autoTable({ html: tableClone[0], startY: 20 });
        pdf.save(`${title.replace(/\s+/g,'_').toLowerCase()}.pdf`);
    }

    // Export table to Excel
    function exportExcel(tableSelector, filename = "table.xlsx") {
        let tableClone = getFilteredTable(tableSelector);
        let workbook = XLSX.utils.table_to_book(tableClone[0], { sheet: "Sheet1" });
        XLSX.writeFile(workbook, filename);
    }

    // Print table
    function printTable(tableSelector, title = "Table") {
        let tableClone = getFilteredTable(tableSelector);
        let printContent = tableClone.prop('outerHTML');
        let styles = `
            <style>
                body { font-family: Arial, sans-serif; margin: 20px; }
                h1 { text-align: center; margin-bottom: 20px; }
                table { width: 100%; border-collapse: collapse; margin: 0 auto; }
                th, td { border: 1px solid #000; padding: 8px; text-align: left; }
                th { background-color: #f2f2f2; }
                table tr:nth-child(even) { background-color: #f9f9f9; }
                table tr:hover { background-color: #f1f1f1; }
            </style>
        `;
        let newWin = window.open("", "_blank");
        newWin.document.open();
        newWin.document.write(`
            <html>
            <head>
                <title>${title}</title>
                ${styles}
            </head>
            <body>
                <h1>${title}</h1>
                ${printContent}
            </body>
            </html>
        `);
        newWin.document.close();
        newWin.print();
    }

    // Event bindings for buttons
    $(document).ready(function() {
        $(document).on('click', '.btn-pdf', function(e){
            e.preventDefault();
            let tableSelector = $(this).data('table');
            let title = $(this).data('title') || "Table";
            if (tableSelector) exportPDF(tableSelector, title);
        });

        $(document).on('click', '.btn-excel', function(e){
            e.preventDefault();
            let tableSelector = $(this).data('table');
            let filename = $(this).data('filename') || "table.xlsx";
            if (tableSelector) exportExcel(tableSelector, filename);
        });

        $(document).on('click', '.btn-print', function(e){
            e.preventDefault();
            let tableSelector = $(this).data('table');
            let title = $(this).data('title') || "Table";
            if (tableSelector) printTable(tableSelector, title);
        });
    });

    // Expose globally
    window.TableExport = { exportPDF, exportExcel, printTable };

})(jQuery);
