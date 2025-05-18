// This is for the sorting columns feature

const originalOrders = {};

function sortTable(tableId, columnIndex, headerId) {
    const table = document.getElementById(tableId);
    let rows;

    if (tableId === 'deviceTable' || tableId === 'statusTable') {
        rows = Array.from(table.querySelectorAll("tr:not(thead tr)"));
    } else {
        rows = Array.from(table.querySelectorAll("div.javascript-marker"));
    }

    // Store original order on first sort
    if (!originalOrders[tableId]) {
        originalOrders[tableId] = rows.map(row => row.cloneNode(true));
    }

    // Get current sort state for this column
    const currentSort = table.getAttribute(`data-sort-col-${columnIndex}`) || null;
    const isAscending = currentSort !== 'asc';

    rows.sort((a, b) => {
        let aCell, bCell;

        if (tableId === 'deviceTable' || tableId === 'statusTable') {
            aCell = a.cells[columnIndex];
            bCell = b.cells[columnIndex];
        }
        else {
            aCell = a.querySelector(`div:nth-child(${columnIndex + 1})`);
            bCell = b.querySelector(`div:nth-child(${columnIndex + 1})`);
        } 

        const aValue = aCell ? aCell.textContent.trim().toLowerCase() : '';
        const bValue = bCell ? bCell.textContent.trim().toLowerCase() : '';

        if (tableId === 'userTable' && columnIndex === 2) {
            // Change this if more roles are added
            const roleOrder = {
                'role: administrator': 1,
                'role: simacadministrator': 2,
                'role: developer': 3,
                'role: reporter': 4
            };

            // Get the priority for each value (default to high number if not found)
            const aPriority = roleOrder[aValue] || 99;
            const bPriority = roleOrder[bValue] || 99;

            console.log(`Role comparison: 
                "${aValue}" (priority ${aPriority}) vs 
                "${bValue}" (priority ${bPriority})`);

            return isAscending ? aPriority - bPriority : bPriority - aPriority;
        }
        else if (tableId === 'historyTable' && columnIndex === 1) {
            // Number filtering
            const aNum = parseFloat(aValue) || 0;
            const bNum = parseFloat(bValue) || 0;
            return isAscending ? aNum - bNum : bNum - aNum;
        }
        else if (tableId === 'historyTable' && columnIndex === 2) {
            // Parse dates in YYYY-MM-DD HH:MM:SS format (database format)
            const parseDate = (dateTimeStr) => {
                // First try to parse as ISO (Database) format
                const isoDate = new Date(dateTimeStr);
                if (!isNaN(isoDate)) return isoDate;
            };

            try {
                const aDate = parseDate(aValue);
                const bDate = parseDate(bValue);
                return isAscending ? aDate - bDate : bDate - aDate;
            } catch (e) {
                console.error('Error parsing dates:', e, 'Value:', aValue);
                return 0;
            }
        }
        else {
            return isAscending ? aValue.localeCompare(bValue) : bValue.localeCompare(aValue);
        }
    });

    // Update sorted state
    rows.forEach(row => table.appendChild(row));
    table.setAttribute(`data-sort-col-${columnIndex}`, isAscending ? 'asc' : 'desc');
    updateSortIndicators(tableId, columnIndex, isAscending);
}

function updateSortIndicators(tableId, sortedColumnIndex, isAscending) {
    let headerRow;

    if (tableId === 'deviceTable' || tableId === 'statusTable') {
        const table = document.getElementById(tableId);
        headerRow = table.closest('table').querySelector('thead tr');
    } else {
        // UserTable and HistoryTable
        headerRow = document.querySelector(`[data-header-for="${tableId}"]`);
    }

    // Remove existing indicators
    headerRow.querySelectorAll('.sort-indicator').forEach(el => el.remove());

    // Find sortable columns (either by onclick or marker class)
    const headerColumns = headerRow.querySelectorAll('[onclick], .sortable-header-col');

    if (headerColumns[sortedColumnIndex]) {
        const indicator = document.createElement('span');
        indicator.className = 'sort-indicator ms-2';
        indicator.innerHTML = isAscending ? '↑' : '↓';
        headerColumns[sortedColumnIndex].appendChild(indicator);
    }
}