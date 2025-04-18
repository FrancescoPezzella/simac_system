// This is for the sorting columns feature

const originalOrders = {};

function sortTable(tableId, columnIndex, headerId) {
    const table = document.getElementById(tableId);
    const rows = Array.from(table.querySelectorAll("div.row.border-bottom.py-2"));

    // Store original order on first sort
    if (!originalOrders[tableId]) {
        originalOrders[tableId] = rows.map(row => row.cloneNode(true));
    }

    // Get current sort state for this column
    const currentSort = table.getAttribute(`data-sort-col-${columnIndex}`) || null;
    const isAscending = currentSort !== 'asc';

    rows.sort((a, b) => {
        const aCell = a.querySelector(`div:nth-child(${columnIndex + 1})`);
        const bCell = b.querySelector(`div:nth-child(${columnIndex + 1})`);
        const aValue = aCell ? aCell.textContent.trim().toLowerCase() : '';
        const bValue = bCell ? bCell.textContent.trim().toLowerCase() : '';

        return isAscending ? aValue.localeCompare(bValue) : bValue.localeCompare(aValue);
    });

    // Update sorted state
    rows.forEach(row => table.appendChild(row));
    table.setAttribute(`data-sort-col-${columnIndex}`, isAscending ? 'asc' : 'desc');
    updateSortIndicators(tableId, columnIndex, isAscending);
}

function updateSortIndicators(tableId, sortedColumnIndex, isAscending) {
    // Get the indicator
    const headerRow = document.querySelector(`#${tableId}`).previousElementSibling;
    headerRow.querySelectorAll('.sort-indicator').forEach(el => el.remove());

    const headerColumns = headerRow.querySelectorAll('div[onclick]');

    if (headerColumns[sortedColumnIndex]) {
        const indicator = document.createElement('span');
        indicator.className = 'sort-indicator ms-2';
        indicator.innerHTML = isAscending ? '↑' : '↓';
        headerColumns[sortedColumnIndex].appendChild(indicator);
    }
}