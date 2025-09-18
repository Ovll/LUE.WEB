// wwwroot/js/app.js
// Ensure this import path is absolute from the server root.
// This helps the browser correctly identify api.js as a module.
import * as api from '/wwwroot/js/api.js';

document.addEventListener('DOMContentLoaded', () => {
    const contentArea = document.getElementById('content-area');
    const navButtons = document.querySelectorAll('.nav-button');

    // --- Global Application Object ---
    // Initialize window.app early so its properties are available.
    window.app = {};

    // --- Utility Functions ---
    // Displays a message to the user (e.g., success, error, info).
    // Uses Tailwind classes for basic styling.
    function showMessage(message, type = 'info') {
        const messageDiv = document.createElement('div');
        messageDiv.className = `alert alert-${type} mb-4 rounded-md p-3`;
        messageDiv.textContent = message;
        contentArea.prepend(messageDiv);
        // Automatically remove the message after 5 seconds
        setTimeout(() => messageDiv.remove(), 5000);
    }

    // Clears the main content area.
    function clearContentArea() {
        contentArea.innerHTML = '';
    }

    // --- Navigation Handler ---
    // Manages routing within the single-page application.
    // Clears content, shows loading, then renders the requested page.
    window.app.navigateTo = async (page, params = {}) => {
        clearContentArea();
        contentArea.innerHTML = '<p class="text-center text-gray-500">Loading...</p>';

        try {
            switch (page) {
                case 'products':
                    // Renders the product list with optional sorting and filtering.
                    // filterTypes is now expected to be an array of strings.
                    await renderProductList(params.sortBy, params.sortOrder, params.filterTypes);
                    break;
                case 'product-create':
                    // Renders the form for creating a new product.
                    await renderProductCreateForm();
                    break;
                case 'product-details':
                    // Renders details for a specific product by SKU.
                    await renderProductDetails(params.sku);
                    break;
                case 'product-edit':
                    // Renders the form for editing an existing product by SKU.
                    await renderProductEditForm(params.sku);
                    break;
                case 'product-add-quantity':
                    // Renders the form for adding quantity to an existing product.
                    await renderAddQuantityForm(params.sku);
                    break;
                case 'orders':
                    // Renders the list of sales orders with optional status filtering.
                    await renderOrderList(params.paymentStatus, params.deliveryStatus);
                    break;
                case 'order-place':
                    // Renders the form for placing a new order.
                    await renderPlaceOrderForm();
                    break;
                case 'order-details':
                    // Renders details for a specific order by ID.
                    await renderOrderDetails(params.id);
                    break;
                case 'clients':
                    // Renders the list of clients.
                    await renderClientList();
                    break;
                case 'client-create':
                    // Renders the form for creating a new client.
                    await renderClientCreateForm();
                    break;
                case 'client-details':
                    // Renders details for a specific client by ID.
                    await renderClientDetails(params.id);
                    break;
                case 'client-edit':
                    // Renders details for a specific client by ID.
                    await renderClientEditForm(params.id);
                    break;
                default:
                    // Default landing page content.
                    contentArea.innerHTML = '<h2 class="text-xl font-bold">Welcome to LUE Management System!</h2><p>Please select an option from the navigation menu.</p>';
                    break;
            }
        } catch (error) {
            // Centralized error handling for navigation.
            console.error('Navigation error:', error);
            showMessage(`Error loading page: ${error.message}`, 'danger');
        } finally {
            // Remove active class from all nav buttons
            navButtons.forEach(button => button.classList.remove('bg-blue-700'));
            // Add active class to the current nav button
            const currentNavButton = document.querySelector(`.nav-button[data-page="${page}"]`);
            if (currentNavButton) {
                currentNavButton.classList.add('bg-blue-700');
            }
        }
    };

    // --- Print Product Table Function ---
    // Clones the product table, removes the 'Actions' column, and opens a print-friendly window.
    window.app.printProductTable = () => {
        const productTable = document.getElementById('product-table');
        if (!productTable) {
            showMessage('Product table not found for printing.', 'danger');
            return;
        }

        // Clone the table to avoid modifying the live DOM
        const clonedTable = productTable.cloneNode(true);

        // Remove the 'Actions' column from the cloned table's header
        const headerRow = clonedTable.querySelector('thead tr');
        if (headerRow) {
            const actionHeader = headerRow.querySelector('th:last-child');
            if (actionHeader && actionHeader.textContent.trim() === 'Actions') {
                actionHeader.remove();
            }
        }

        // Remove the 'Actions' column from each row in the cloned table's body
        const bodyRows = clonedTable.querySelectorAll('tbody tr');
        bodyRows.forEach(row => {
            const actionCell = row.querySelector('td:last-child');
            // Check for a button to confirm it's an action cell, preventing accidental removal of data
            if (actionCell && actionCell.querySelector('button')) {
                actionCell.remove();
            }
        });

        // Open a new window for printing with basic print styles.
        const printWindow = window.open('', '', 'height=600,width=800');
        printWindow.document.write(`
            <html>
            <head>
                <title>Product Inventory Report</title>
                <style>
                    body { font-family: Arial, sans-serif; margin: 20px; }
                    h1 { text-align: center; margin-bottom: 20px; }
                    table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }
                    th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                    th { background-color: #f2f2f2; }
                    /* Hide links and buttons in print view */
                    a { text-decoration: none; color: inherit; }
                    button { display: none; }
                </style>
            </head>
            <body>
                <h1>Product Inventory Report</h1>
                ${clonedTable.outerHTML}
                <p>Report generated on: ${new Date().toLocaleString()}</p>
            </body>
            </html>
        `);
        printWindow.document.close();

        // Focus and print the new window once loaded.
        printWindow.onload = function () {
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        };
    };

    // --- Print Order Details Function ---
    // Generates a print-friendly view of a specific order.
    window.app.printOrderDetails = (order) => {
        if (!order) {
            showMessage('Order details not available for printing.', 'danger');
            return;
        }

        const printWindow = window.open('', '', 'height=600,width=800');
        printWindow.document.write(`
            <html>
            <head>
                <title>Order ${order.id}</title>
                <style>
                    body { font-family: Arial, sans-serif; margin: 20px; }
                    h1 { text-align: center; margin-bottom: 20px; }
                    h2 { margin-top: 20px; margin-bottom: 10px; }
                    div { margin-bottom: 10px; }
                    strong { font-weight: bold; }
                    table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }
                    th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                    th { background-color: #f2f2f2; }
                    /* Hide links and buttons in print view */
                    a { text-decoration: none; color: inherit; }
                    button { display: none; }
                </style>
            </head>
            <body>
                <h1>Order Details: ${order.id.substring(0, 11)}</h1>
                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px;">
                    <div><strong>Order Number:</strong> ${order.id.substring(0, 11)}</div>
                    <div><strong>Client Name:</strong> ${order.clientName}</div>
                    <div><strong>Order Date:</strong> ${new Date(order.orderDate).toLocaleString()}</div>
                    <div><strong>Payment Status:</strong> ${order.paymentStatus}</div>
                    <div><strong>Delivery Status:</strong> ${order.deliveryStatus}</div>
                    <div><strong>Total Price:</strong> $${order.totalPrice.toFixed(2)}</div>
                </div>

                <h2>Order Items:</h2>
                <table>
                    <thead>
                        <tr>
                            <th>SKU</th>
                            <th>Product Name</th>
                            <th>Quantity</th>
                            <th>Unit Price</th>
                            <th>Line Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${order.items.map(item => `
                            <tr>
                                <td>${item.productSKU}</td>
                                <td>${item.productName}</td>
                                <td>${item.quantity}</td>
                                <td>$${item.unitPrice.toFixed(2)}</td>
                                <td>$${(item.quantity * item.unitPrice).toFixed(2)}</td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
                <p>Report generated on: ${new Date().toLocaleString()}</p>
            </body>
            </html>
        `);
        printWindow.document.close();

        printWindow.onload = function () {
            printWindow.focus();
            printWindow.print();
            printWindow.close();
        };
    };


    // --- Delete Product (via custom confirmation) ---
    // Prompts the user for confirmation before deleting a product.
    window.app.deleteProduct = async (sku) => {
        const confirmed = await showConfirmationDialog(`Are you sure you want to delete product with SKU: ${sku}? This action cannot be undone.`);
        if (confirmed) {
            try {
                await api.deleteProduct(sku);
                showMessage('Product deleted successfully!', 'success');
                window.app.navigateTo('products'); // Refresh product list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        }
    };

    // --- Export Current Table to CSV ---
    // Fetches product data with current filters/sort and exports it as a CSV file.
    window.app.exportCurrentTableToCsv = async () => {
        try {
            // Get current sort and filter parameters from the UI.
            const sortBy = document.getElementById('sortBy')?.value || '';
            const sortOrder = document.getElementById('sortOrder')?.value || '';
            // For export, we still use the current filter values from navigation state
            // or re-read them from the checkboxes if the page is currently on products.
            const filterTypeCheckboxes = document.querySelectorAll('input[name="filterType"]:checked');
            const filterTypes = Array.from(filterTypeCheckboxes).map(cb => cb.value);

            const blob = await api.exportProductsToCsv(sortBy, sortOrder, filterTypes);
            // Create a URL for the Blob and trigger a download.
            const url = window.URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = 'lue_products.csv';
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(url); // Clean up the Blob URL.
            showMessage('Products exported to CSV successfully!', 'success');
        } catch (error) {
            showMessage(error.message, 'danger');
        }
    };

    // --- Update Order Status Form ---
    // Renders a form to update the payment and/or delivery status of an order.
    window.app.renderUpdateOrderStatusForm = async (orderId) => {
        const order = await api.fetchOrderById(orderId);
        if (!order) {
            showMessage('Order not found.', 'danger');
            window.app.navigateTo('orders');
            return;
        }

        // Define available statuses (should match backend enums).
        const paymentStatuses = ['Pending', 'Paid'];
        const deliveryStatuses = ['InProcess', 'Fulfilled'];

        let html = `
            <h2 class="text-2xl font-bold mb-4">Update Order Status: ${order.id.substring(0, 11)}...</h2>
            <p class="mb-4">Client: ${order.clientName}</p>
            <p class="mb-4">Current Payment Status: ${order.paymentStatus}</p>
            <p class="mb-4">Current Delivery Status: ${order.deliveryStatus}</p>
            <form id="updateOrderStatusForm" class="space-y-4">
                <div class="form-group">
                    <label for="paymentStatus" class="form-label">Payment Status:</label>
                    <select id="paymentStatus" name="paymentStatus" class="form-select">
                        <option value="">-- Select --</option>
                        ${paymentStatuses.map(status => `<option value="${status}" ${order.paymentStatus === status ? 'selected' : ''}>${status}</option>`).join('')}
                    </select>
                </div>
                <div class="form-group">
                    <label for="deliveryStatus" class="form-label">Delivery Status:</label>
                    <select id="deliveryStatus" name="deliveryStatus" class="form-select">
                        <option value="">-- Select --</option>
                        ${deliveryStatuses.map(status => `<option value="${status}" ${order.deliveryStatus === status ? 'selected' : ''}>${status}</option>`).join('')}
                    </select>
                </div>
                <button type="submit" class="btn btn-success">Update Status</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('order-details', { id: '${order.id}' })">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle form submission for status update.
        document.getElementById('updateOrderStatusForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const paymentStatus = document.getElementById('paymentStatus').value;
            const deliveryStatus = document.getElementById('deliveryStatus').value;

            const updateData = {};
            if (paymentStatus) updateData.paymentStatus = paymentStatus;
            if (deliveryStatus) updateData.deliveryStatus = deliveryStatus;

            if (Object.keys(updateData).length === 0) {
                showMessage('No status selected for update.', 'info');
                return;
            }

            try {
                await api.updateOrderStatus(orderId, updateData);
                showMessage('Order status updated successfully!', 'success');
                window.app.navigateTo('order-details', { id: orderId }); // Navigate back to order details
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    };

    // --- Delete Order (via custom confirmation) ---
    // Prompts the user for confirmation before deleting an order.
    window.app.deleteOrder = async (id) => {
        const confirmed = await showConfirmationDialog(`Are you sure you want to delete order with ID: ${id}? This action cannot be undone.`);
        if (confirmed) {
            try {
                await api.deleteOrder(id);
                showMessage('Order deleted successfully!', 'success');
                window.app.navigateTo('orders'); // Refresh order list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        }
    };

    // --- Delete Client (via custom confirmation) ---
    // Prompts the user for confirmation before deleting a client.
    window.app.deleteClient = async (id) => {
        const confirmed = await showConfirmationDialog(`Are you sure you want to delete client with ID: ${id}? This action cannot be undone.`);
        if (confirmed) {
            try {
                await api.deleteClient(id);
                showMessage('Client deleted successfully!', 'success');
                window.app.navigateTo('clients'); // Refresh client list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        }
    };

    // --- Custom Confirmation Dialog (replaces window.confirm) ---
    // Provides a custom modal-style confirmation dialog for user actions.
    function showConfirmationDialog(message) {
        return new Promise(resolve => {
            const dialogHtml = `
                <div id="customConfirmDialog" class="fixed inset-0 bg-gray-600 bg-opacity-50 flex items-center justify-center z-50">
                    <div class="bg-white p-6 rounded-lg shadow-xl max-w-sm w-full">
                        <p class="text-lg font-semibold mb-4">${message}</p>
                        <div class="flex justify-end gap-3">
                            <button id="confirmCancelBtn" class="btn btn-secondary">Cancel</button>
                            <button id="confirmOkBtn" class="btn btn-danger">OK</button>
                        </div>
                    </div>
                </div>
            `;
            document.body.insertAdjacentHTML('beforeend', dialogHtml);

            const dialog = document.getElementById('customConfirmDialog');
            document.getElementById('confirmOkBtn').addEventListener('click', () => {
                dialog.remove();
                resolve(true);
            });
            document.getElementById('confirmCancelBtn').addEventListener('click', () => {
                dialog.remove();
                resolve(false);
            });
        });
    }


    // --- Navigation Handlers (remain as function declarations as they are called by window.app.navigateTo) ---
    // Attaches click listeners to main navigation buttons.
    navButtons.forEach(button => {
        button.addEventListener('click', (e) => {
            const page = e.target.dataset.page;
            window.app.navigateTo(page);
        });
    });

    // --- Render Functions (remain as function declarations) ---
    // Renders the product list page, including sorting, filtering, and actions.
    async function renderProductList(sortBy = 'model', sortOrder = 'asc', filterTypes = []) {
        // Ensure filterTypes is an array, even if initially undefined or a single string from URL params
        const currentFilterTypes = Array.isArray(filterTypes) ? filterTypes : (filterTypes ? [filterTypes] : []);

        // Fetch available product types (enum names) from the backend
        const allProductTypeNames = await api.fetchProductTypeNames(); // This now directly returns string array

        const products = await api.fetchProducts(sortBy, sortOrder, currentFilterTypes); // Fetch products based on current criteria

        // Calculate total quantity of products currently displayed
        const totalQuantity = products.reduce((sum, p) => sum + p.quantity, 0);

        let html = `
            <h2 class="text-2xl font-bold mb-4">Product Inventory</h2>

            <div class="flex flex-wrap gap-4 mb-6">
                <button class="btn btn-primary" onclick="window.app.navigateTo('product-create')">Create New Product</button>
                <button class="btn btn-info" id="exportCurrentTableToCsvBtn">Export to CSV</button>
                <button class="btn btn-info" id="printProductTableBtn">Print Current Table</button>
            </div>

            <div class="flex flex-wrap gap-4 mb-6 p-4 bg-gray-50 rounded-lg shadow-sm">
                <div class="form-group">
                    <label for="sortBy" class="form-label">Sort By:</label>
                    <select id="sortBy" class="form-select">
                        <option value="sku" ${sortBy === 'sku' ? 'selected' : ''}>SKU</option>
                        <option value="model" ${sortBy === 'model' ? 'selected' : ''}>Model</option>
                        <option value="price" ${sortBy === 'price' ? 'selected' : ''}>Price</option>
                        <option value="quantity" ${sortBy === 'quantity' ? 'selected' : ''}>Quantity</option>
                        <option value="enginetype" ${sortBy === 'enginetype' ? 'selected' : ''}>Engine Type</option>
                    </select>
                </div>
                <div class="form-group">
                    <label for="sortOrder" class="form-label">Order:</label>
                    <select id="sortOrder" class="form-select">
                        <option value="asc" ${sortOrder === 'asc' ? 'selected' : ''}>Ascending</option>
                        <option value="desc" ${sortOrder === 'desc' ? 'selected' : ''}>Descending</option>
                    </select>
                </div>
                <div class="form-group">
                    <label class="form-label">Filter Types:</label>
                    <div id="filterTypeCheckboxes" class="flex flex-wrap gap-2">
                        ${allProductTypeNames.map(typeName => `
                            <label class="inline-flex items-center">
                                <input type="checkbox" name="filterType" value="${typeName}" class="form-checkbox h-5 w-5 text-blue-600 rounded-md" ${currentFilterTypes.includes(typeName) ? 'checked' : ''}>
                                <span class="ml-2 text-gray-700">${typeName}</span>
                            </label>
                        `).join('')}
                    </div>
                </div>
            </div>

            <p class="text-lg font-bold mb-4">Total Qty: ${totalQuantity}</p>

            <div class="overflow-x-auto">
                <table id="product-table" class="table-auto w-full border-collapse">
                    <thead>
                        <tr>
                            <th class="px-4 py-2">#</th>
                            <th class="px-4 py-2">SKU</th>
                            <th class="px-4 py-2">Model</th>
                            <th class="px-4 py-2">Price</th>
                            <th class="px-4 py-2">Year</th>
                            <th class="px-4 py-2">Quantity</th>
                            <th class="px-4 py-2">Product Type</th>
                            <th class="px-4 py-2">Engine Type</th>
                            <th class="px-4 py-2">HP</th>
                            <th class="px-4 py-2">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${products.length > 0 ? products.map((p, index) => `
                            <tr>
                                <td class="px-4 py-2">${index + 1}</td>
                                <td class="px-4 py-2"><a href="#" onclick="window.app.navigateTo('product-details', { sku: '${p.sku}' })" class="text-blue-600 hover:underline">${p.sku}</a></td>
                                <td class="px-4 py-2">${p.model}</td>
                                <td class="px-4 py-2">$${p.price.toFixed(2)}</td>
                                <td class="px-4 py-2">${p.monthAndYearTimestamp ? p.monthAndYearTimestamp.split('/')[1] : 'N/A'}</td>
                                <td class="px-4 py-2">${p.quantity}</td>
                                <td class="px-4 py-2">${p.type}</td>
                                <td class="px-4 py-2">${p.engineType}</td>
                                <td class="px-4 py-2">${p.horsePower}</td>
                                <td class="px-4 py-2">
                                    <button class="btn btn-sm btn-info" onclick="window.app.navigateTo('product-add-quantity', { sku: '${p.sku}' })">Add Qty</button>
                                    <button class="btn btn-sm btn-primary" onclick="window.app.navigateTo('product-edit', { sku: '${p.sku}' })">Edit</button>
                                    <button class="btn btn-sm btn-danger" onclick="window.app.deleteProduct('${p.sku}')">Delete</button>
                                </td>
                            </tr>
                        `).join('') : `<tr><td colspan="8" class="text-center py-4">No products found.</td></tr>`}
                    </tbody>
                </table>
            </div>
        `;
        contentArea.innerHTML = html;

        // Function to get currently selected filter types from checkboxes
        const getSelectedFilterTypes = () => {
            const checkedCheckboxes = document.querySelectorAll('input[name="filterType"]:checked');
            return Array.from(checkedCheckboxes).map(cb => cb.value);
        };

        document.getElementById('sortBy').addEventListener('change', (e) => window.app.navigateTo('products', { sortBy: e.target.value, sortOrder: document.getElementById('sortOrder').value, filterTypes: getSelectedFilterTypes() }));
        document.getElementById('sortOrder').addEventListener('change', (e) => window.app.navigateTo('products', { sortBy: document.getElementById('sortBy').value, sortOrder: e.target.value, filterTypes: getSelectedFilterTypes() }));

        document.querySelectorAll('input[name="filterType"]').forEach(checkbox => {
            checkbox.addEventListener('change', () => {
                window.app.navigateTo('products', { sortBy: document.getElementById('sortBy').value, sortOrder: document.getElementById('sortOrder').value, filterTypes: getSelectedFilterTypes() });
            });
        });

        document.getElementById('printProductTableBtn').addEventListener('click', window.app.printProductTable);
        document.getElementById('exportCurrentTableToCsvBtn').addEventListener('click', window.app.exportCurrentTableToCsv);
    }

    // Renders the form for creating a new product.
    async function renderProductCreateForm() {
        const allProductTypeNames = await api.fetchProductTypeNames(); // Fetch product types for the dropdown.

        // Fetch engine types from the backend
        const engineTypeNames = await api.fetchEngineTypeNames();

        let html = `
            <h2 class="text-2xl font-bold mb-4">Create New Product</h2>
            <form id="productCreateForm" class="space-y-4">
                <div class="form-group">
                    <label for="sku" class="form-label">SKU (ID):</label>
                    <input type="text" id="sku" name="sku" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="model" class="form-label">Model:</label>
                    <input type="text" id="model" name="model" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="horsePower" class="form-label">HorsePower:</label>
                    <input type="number" id="horsePower" name="horsePower" min="1" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="price" class="form-label">Price:</label>
                    <input type="number" id="price" name="price" step="0.01" min="0.01" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="quantity" class="form-label">Initial Quantity:</label>
                    <input type="number" id="quantity" name="quantity" min="0" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="deliveryUnitQuantity" class="form-label">Delivery Unit Quantity:</label>
                    <input type="number" id="deliveryUnitQuantity" name="deliveryUnitQuantity" min="1" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="salesUnitQuantity" class="form-label">Sales Unit Quantity:</label>
                    <input type="number" id="salesUnitQuantity" name="salesUnitQuantity" min="1" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="type" class="form-label">Product Type:</label>
                    <select id="type" name="type" class="form-select" required>
                        ${allProductTypeNames.map(typeName => `<option value="${typeName}">${typeName}</option>`).join('')}
                    </select>
                </div>
                <div class="form-group">
                    <label for="engineType" class="form-label">Engine Type:</label>
                    <select id="engineType" name="engineType" class="form-select" required>
                        ${engineTypeNames.map(typeName => `<option value="${typeName}">${typeName}</option>`).join('')}
                    </select>
                </div>
                <button type="submit" class="btn btn-success">Create Product</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('products')">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle new product form submission.
        document.getElementById('productCreateForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            // Generate current month and year timestamp.
            const now = new Date();
            const month = (now.getMonth() + 1).toString().padStart(2, '0'); // Month is 0-indexed
            const year = now.getFullYear().toString();
            const monthAndYearTimestamp = `${month}/${year}`;

            const productData = {
                sku: document.getElementById('sku').value,
                model: document.getElementById('model').value,
                horsePower: parseInt(document.getElementById('horsePower').value),
                price: parseFloat(document.getElementById('price').value),
                quantity: parseInt(document.getElementById('quantity').value),
                deliveryUnitQuantity: parseInt(document.getElementById('deliveryUnitQuantity').value),
                salesUnitQuantity: parseInt(document.getElementById('salesUnitQuantity').value),
                type: document.getElementById('type').value,
                engineType: document.getElementById('engineType').value,
                monthAndYearTimestamp: monthAndYearTimestamp
            };
            try {
                await api.createProduct(productData);
                showMessage('Product created successfully!', 'success');
                window.app.navigateTo('products'); // Navigate back to product list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Renders the details page for a specific product.
    async function renderProductDetails(sku) {
        const product = await api.fetchProductBySku(sku);
        if (!product) {
            showMessage('Product not found.', 'danger');
            window.app.navigateTo('products');
            return;
        }

        let html = `
            <h2 class="text-2xl font-bold mb-4">Product Details: ${product.model}</h2>
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div><strong>SKU:</strong> ${product.sku}</div>
                <div><strong>Model:</strong> ${product.model}</div>
                <div><strong>HorsePower:</strong> ${product.horsePower} HP</div>
                <div><strong>Price:</strong> $${product.price.toFixed(2)}</div>
                <div><strong>Current Quantity:</strong> ${product.quantity}</div>
                <div><strong>Delivery Unit Quantity:</strong> ${product.deliveryUnitQuantity}</div>
                <div><strong>Sales Unit Quantity:</strong> ${product.salesUnitQuantity}</div>
                <div><strong>Type:</strong> ${product.type}</div>
                <div><strong>Engine Type:</strong> ${product.engineType}</div>
                <div><strong>Created On:</strong> ${product.monthAndYearTimestamp}</div>
            </div>
            <div class="mt-6">
                <button class="btn btn-primary" onclick="window.app.navigateTo('product-edit', { sku: '${product.sku}' })">Edit Product</button>
                <button class="btn btn-info ml-2" onclick="window.app.navigateTo('product-add-quantity', { sku: '${product.sku}' })">Add Production Quantity</button>
                <button class="btn btn-secondary ml-2" onclick="window.app.navigateTo('products')">Back to List</button>
            </div>
        `;
        contentArea.innerHTML = html;
    }

    // Renders the form for editing an existing product.
    async function renderProductEditForm(sku) {
        const product = await api.fetchProductBySku(sku);
        if (!product) {
            showMessage('Product not found.', 'danger');
            window.app.navigateTo('products');
            return;
        }
        const allProductTypeNames = await api.fetchProductTypeNames(); // Fetch product types for the dropdown.

        // Fetch engine types from the backend
        const engineTypeNames = await api.fetchEngineTypeNames();

        let html = `
            <h2 class="text-2xl font-bold mb-4">Edit Product: ${product.model}</h2>
            <form id="productEditForm" class="space-y-4">
                <div class="form-group">
                    <label for="sku" class="form-label">SKU (ID):</label>
                    <input type="text" id="sku" name="sku" class="form-input" value="${product.sku}" readonly>
                </div>
                <div class="form-group">
                    <label for="model" class="form-label">Model:</label>
                    <input type="text" id="model" name="model" class="form-input" value="${product.model}" required>
                </div>
                <div class="form-group">
                    <label for="horsePower" class="form-label">HorsePower:</label>
                    <input type="number" id="horsePower" name="horsePower" min="1" class="form-input" value="${product.horsePower}" required>
                </div>
                <div class="form-group">
                    <label for="price" class="form-label">Price:</label>
                    <input type="number" id="price" name="price" step="0.01" min="0.01" class="form-input" value="${product.price}" required>
                </div>
                <div class="form-group">
                    <label for="deliveryUnitQuantity" class="form-label">Delivery Unit Quantity:</label>
                    <input type="number" id="deliveryUnitQuantity" name="deliveryUnitQuantity" min="1" class="form-input" value="${product.deliveryUnitQuantity}" required>
                </div>
                <div class="form-group">
                    <label for="salesUnitQuantity" class="form-label">Sales Unit Quantity:</label>
                    <input type="number" id="salesUnitQuantity" name="salesUnitQuantity" min="1" class="form-input" value="${product.salesUnitQuantity}" required>
                </div>
                <div class="form-group">
                    <label for="type" class="form-label">Product Type:</label>
                    <select id="type" name="type" class="form-select" required>
                        ${allProductTypeNames.map(typeName => `<option value="${typeName}" ${product.type === typeName ? 'selected' : ''}>${typeName}</option>`).join('')}
                    </select>
                </div>
                <div class="form-group">
                    <label for="engineType" class="form-label">Engine Type:</label>
                    <select id="engineType" name="engineType" class="form-select" required>
                        ${engineTypeNames.map(typeName => `<option value="${typeName}" ${product.engineType === typeName ? 'selected' : ''}>${typeName}</option>`).join('')}
                    </select>
                </div>
                <button type="submit" class="btn btn-success">Update Product</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('products')">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle product edit form submission.
        document.getElementById('productEditForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const productData = {
                model: document.getElementById('model').value,
                horsePower: parseInt(document.getElementById('horsePower').value),
                price: parseFloat(document.getElementById('price').value),
                deliveryUnitQuantity: parseInt(document.getElementById('deliveryUnitQuantity').value),
                salesUnitQuantity: parseInt(document.getElementById('salesUnitQuantity').value),
                type: document.getElementById('type').value,
                engineType: document.getElementById('engineType').value
            };
            try {
                await api.updateProductDetails(sku, productData);
                showMessage('Product updated successfully!', 'success');
                window.app.navigateTo('products'); // Navigate back to product list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Renders the form for adding quantity to a product.
    async function renderAddQuantityForm(sku) {
        const product = await api.fetchProductBySku(sku);
        if (!product) {
            showMessage('Product not found.', 'danger');
            window.app.navigateTo('products');
            return;
        }

        let html = `
            <h2 class="text-2xl font-bold mb-4">Add Quantity for: ${product.model} (SKU: ${product.sku})</h2>
            <p class="mb-4">Current Quantity: ${product.quantity}</p>
            <form id="addQuantityForm" class="space-y-4">
                <div class="form-group">
                    <label for="quantityToAdd" class="form-label">Quantity to Add from Production:</label>
                    <input type="number" id="quantityToAdd" name="quantityToAdd" min="1" class="form-input" required>
                </div>
                <button type="submit" class="btn btn-success">Add Quantity</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('products')">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle quantity addition form submission.
        document.getElementById('addQuantityForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const quantityToAdd = parseInt(document.getElementById('quantityToAdd').value);
            try {
                await api.updateProductQuantity(sku, quantityToAdd);
                showMessage('Quantity added successfully!', 'success');
                window.app.navigateTo('products'); // Navigate back to product list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Renders the list of sales orders.
    async function renderOrderList(paymentStatus = '', deliveryStatus = '') {
        const orders = await api.fetchOrders(paymentStatus, deliveryStatus); // Fetch orders based on filters.
        const totalSales = orders.reduce((sum, o) => sum + (o.paymentStatus === 'Paid' ? o.totalPrice : 0), 0);
        // Define available statuses for filter dropdowns.
        const paymentStatuses = ['Pending', 'Paid'];
        const deliveryStatuses = ['InProcess', 'Fulfilled'];

        let html = `
            <h2 class="text-2xl font-bold mb-4">Sales Orders</h2>

            <div class="flex flex-wrap gap-4 mb-6">
                <button class="btn btn-primary" onclick="window.app.navigateTo('order-place')">Place New Order</button>
            </div>

            <div class="flex flex-wrap gap-4 mb-6 p-4 bg-gray-50 rounded-lg shadow-sm">
                <div class="form-group">
                    <label for="filterPaymentStatus" class="form-label">Payment Status:</label>
                    <select id="filterPaymentStatus" class="form-select">
                        <option value="">All</option>
                        ${paymentStatuses.map(status => `<option value="${status}" ${paymentStatus === status ? 'selected' : ''}>${status}</option>`).join('')}
                    </select>
                </div>
                <div class="form-group">
                    <label for="filterDeliveryStatus" class="form-label">Delivery Status:</label>
                    <select id="filterDeliveryStatus" class="form-select">
                        <option value="">All</option>
                        ${deliveryStatuses.map(status => `<option value="${status}" ${deliveryStatus === status ? 'selected' : ''}>${status}</option>`).join('')}
                    </select>
                </div>
            </div>

            <p class="text-lg font-bold mb-4">Total Sales: $${totalSales.toFixed(2)}</p>

            <div class="overflow-x-auto">
                <table class="table-auto w-full border-collapse">
                    <thead>
                        <tr>
                            <th class="px-4 py-2">Order #</th>
                            <th class="px-4 py-2">Client Name</th>
                            <th class="px-4 py-2">Order Date</th>
                            <th class="px-4 py-2">Payment Status</th>
                            <th class="px-4 py-2">Delivery Status</th>
                            <th class="px-4 py-2">Total Price</th>
                            <th class="px-4 py-2">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${orders.length > 0 ? orders.map(o => `
                            <tr>
                                <td class="px-4 py-2"><a href="#" onclick="window.app.navigateTo('order-details', { id: '${o.id}' })" class="text-blue-600 hover:underline">${o.id.substring(0, 11)}</a></td>
                                <td class="px-4 py-2"><a href="#" onclick="window.app.navigateTo('client-details', { id: '${o.clientId}' })" class="text-blue-600 hover:underline">${o.clientName}</a></td>
                                <td class="px-4 py-2">${new Date(o.orderDate).toLocaleString()}</td>
                                <td class="px-4 py-2">${o.paymentStatus}</td>
                                <td class="px-4 py-2">${o.deliveryStatus}</td>
                                <td class="px-4 py-2">$${o.totalPrice.toFixed(2)}</td>
                                <td class="px-4 py-2">
                                    <button class="btn btn-sm btn-primary" onclick="window.app.navigateTo('order-details', { id: '${o.id}' })">View</button>
                                    <button class="btn btn-sm btn-info ml-2" onclick="window.app.renderUpdateOrderStatusForm('${o.id}')">Update Status</button>
                                    <button class="btn btn-sm btn-danger ml-2" onclick="window.app.deleteOrder('${o.id}')">Delete</button>
                                </td>
                            </tr>
                        `).join('') : `<tr><td colspan="7" class="text-center py-4">No orders found.</td></tr>`}
                    </tbody>
                </table>
            </div>
        `;
        contentArea.innerHTML = html;

        document.getElementById('filterPaymentStatus').addEventListener('change', (e) => window.app.navigateTo('orders', { paymentStatus: e.target.value, deliveryStatus: document.getElementById('filterDeliveryStatus').value }));
        document.getElementById('filterDeliveryStatus').addEventListener('change', (e) => window.app.navigateTo('orders', { paymentStatus: document.getElementById('filterPaymentStatus').value, deliveryStatus: e.target.value }));
    }

    // Renders the details page for a specific order.
    async function renderOrderDetails(id) {
        const order = await api.fetchOrderById(id);
        if (!order) {
            showMessage('Order not found.', 'danger');
            window.app.navigateTo('orders');
            return;
        }

        let html = `
            <h2 class="text-2xl font-bold mb-4">Order Details: ${order.id.substring(0, 11)}</h2>
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div><strong>Order Number:</strong> ${order.id.substring(0, 11)}</div>
                <div><strong>Client Name:</strong> <a href="#" onclick="window.app.navigateTo('client-details', { id: '${order.clientId}' })" class="text-blue-600 hover:underline">${order.clientName}</a></div>
                <div><strong>Order Date:</strong> ${new Date(order.orderDate).toLocaleString()}</div>
                <div><strong>Payment Status:</strong> ${order.paymentStatus}</div>
                <div><strong>Delivery Status:</strong> ${order.deliveryStatus}</div>
                <div><strong>Total Price:</strong> $${order.totalPrice.toFixed(2)}</div>
            </div>

            <h3 class="text-xl font-bold mt-6 mb-3">Order Items:</h3>
            <div class="overflow-x-auto">
                <table id="order-items-table" class="table-auto w-full border-collapse">
                    <thead>
                        <tr>
                            <th>SKU</th>
                            <th>Product Name</th>
                            <th>Quantity</th>
                            <th>Unit Price</th>
                            <th>Line Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${order.items.map(item => `
                            <tr>
                                <td><a href="#" onclick="window.app.navigateTo('product-details', { sku: '${item.productSKU}' })" class="text-blue-600 hover:underline">${item.productSKU}</a></td>
                                <td>${item.productName}</td>
                                <td>${item.quantity}</td>
                                <td>$${item.unitPrice.toFixed(2)}</td>
                                <td>$${(item.quantity * item.unitPrice).toFixed(2)}</td>
                            </tr>
                        `).join('')}
                    </tbody>
                </table>
            </div>

            <div class="mt-6">
                <button class="btn btn-primary" onclick="window.app.printOrderDetails(${JSON.stringify(order).replace(/"/g, '&quot;')})">Print Order</button>
                <button class="btn btn-info ml-2" onclick="window.app.renderUpdateOrderStatusForm('${order.id}')">Update Status</button>
                <button class="btn btn-secondary ml-2" onclick="window.app.navigateTo('orders')">Back to Orders</button>
            </div>
        `;
        contentArea.innerHTML = html;
    }

    // Renders the form for placing a new order.
    async function renderPlaceOrderForm() {
        const clients = await api.fetchClients(); // Fetch clients for client selection.
        const products = await api.fetchProducts(); // Fetch products for order items selection.

        let html = `
            <h2 class="text-2xl font-bold mb-4">Place New Order</h2>
            <form id="placeOrderForm" class="space-y-4">
                <div class="form-group">
                    <label for="clientId" class="form-label">Select Client:</label>
                    <select id="clientId" name="clientId" class="form-select" required>
                        <option value="">-- Select a Client --</option>
                        ${clients.map(c => `<option value="${c.id}">${c.name}</option>`).join('')}
                    </select>
                </div>

                <h3 class="text-xl font-bold mt-6 mb-3">Order Items:</h3>
                <div id="orderItemsContainer" class="space-y-3">
                    <div class="flex gap-2 items-end order-item-row">
                        <div class="form-group flex-grow">
                            <label for="productSku_0" class="form-label">Product SKU:</label>
                            <select id="productSku_0" name="productSku" class="form-select product-sku-select" data-index="0" required>
                                <option value="">-- Select Product --</option>
                                ${products.map(p => `<option value="${p.sku}" data-price="${p.price}">${p.model} (SKU: ${p.sku}, Price: $${p.price.toFixed(2)})</option>`).join('')}
                            </select>
                        </div>
                        <div class="form-group w-24">
                            <label for="quantity_0" class="form-label">Quantity:</label>
                            <input type="number" id="quantity_0" name="quantity" min="1" value="1" class="form-input order-item-quantity" data-index="0" required>
                        </div>
                        <button type="button" class="btn btn-danger remove-item-btn" style="height: fit-content;">Remove</button>
                    </div>
                </div>
                <button type="button" id="addOrderItemBtn" class="btn btn-info mt-4">Add Another Item</button>

                <div class="mt-6">
                    <button type="submit" class="btn btn-success">Place Order</button>
                    <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('orders')">Cancel</button>
                </div>
            </form>
        `;
        contentArea.innerHTML = html;

        let itemIndex = 0; // Counter for unique IDs for dynamically added order items.

        // Function to add a new order item row to the form.
        function addOrderItemRow() {
            itemIndex++;
            const newItemRow = document.createElement('div');
            newItemRow.className = 'flex gap-2 items-end order-item-row';
            newItemRow.innerHTML = `
                <div class="form-group flex-grow">
                    <label for="productSku_${itemIndex}" class="form-label">Product SKU:</label>
                    <select id="productSku_${itemIndex}" name="productSku" class="form-select product-sku-select" data-index="${itemIndex}" required>
                                <option value="">-- Select Product --</option>
                                ${products.map(p => `<option value="${p.sku}" data-price="${p.price}">${p.model} (SKU: ${p.sku}, Price: $${p.price.toFixed(2)})</option>`).join('')}
                            </select>
                        </div>
                        <div class="form-group w-24">
                            <label for="quantity_${itemIndex}" class="form-label">Quantity:</label>
                            <input type="number" id="quantity_${itemIndex}" name="quantity" min="1" value="1" class="form-input order-item-quantity" data-index="${itemIndex}" required>
                        </div>
                        <button type="button" class="btn btn-danger remove-item-btn" style="height: fit-content;">Remove</button>
                    </div>
                `;
            document.getElementById('orderItemsContainer').appendChild(newItemRow);
            // Attach event listener for the new "Remove" button.
            newItemRow.querySelector('.remove-item-btn').addEventListener('click', (e) => e.target.closest('.order-item-row').remove());
        }

        // Attach event listener for the "Add Another Item" button.
        document.getElementById('addOrderItemBtn').addEventListener('click', addOrderItemRow);
        // Attach event listener for the initial "Remove" button (if present).
        const initialRemoveBtn = document.querySelector('.order-item-row .remove-item-btn');
        if (initialRemoveBtn) {
            initialRemoveBtn.addEventListener('click', (e) => e.target.closest('.order-item-row').remove());
        }

        // Handle place order form submission.
        document.getElementById('placeOrderForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const clientId = document.getElementById('clientId').value;
            const orderItemRows = document.querySelectorAll('.order-item-row');
            const items = [];

            // Collect all order items from the dynamically added rows.
            orderItemRows.forEach(row => {
                const sku = row.querySelector('[name="productSku"]').value;
                const quantity = parseInt(row.querySelector('[name="quantity"]').value);
                if (sku && quantity > 0) {
                    items.push({ productSKU: sku, quantity: quantity });
                }
            });

            if (items.length === 0) {
                showMessage('Order must contain at least one item.', 'danger');
                return;
            }

            const orderData = { clientId, items };

            try {
                await api.placeOrder(orderData);
                showMessage('Order placed successfully!', 'success');
                window.app.navigateTo('orders'); // Navigate back to order list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Renders the list of clients.
    async function renderClientList() {
        const clients = await api.fetchClients(); // Fetch all clients.

        let html = `
            <h2 class="text-2xl font-bold mb-4">Clients</h2>

            <div class="flex flex-wrap gap-4 mb-6">
                <button class="btn btn-primary" onclick="window.app.navigateTo('client-create')">Create New Client</button>
            </div>

            <div class="overflow-x-auto">
                <table class="table-auto w-full border-collapse">
                    <thead>
                        <tr>
                            <th class="px-4 py-2">#</th>
                            <th class="px-4 py-2">ID</th>
                            <th class="px-4 py-2">Name</th>
                            <th class="px-4 py-2">Address</th>
                            <th class="px-4 py-2">Phone Number</th>
                            <th class="px-4 py-2">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        ${clients.length > 0 ? clients.map((c, index) => `
                            <tr>
                                <td class="px-4 py-2">${index + 1}</td>
                                <td class="px-4 py-2"><a href="#" onclick="window.app.navigateTo('client-details', { id: '${c.id}' })" class="text-blue-600 hover:underline">${c.id.substring(0, 8)}</a></td>
                                <td class="px-4 py-2">${c.name}</td>
                                <td class="px-4 py-2">${c.address}</td>
                                <td class="px-4 py-2">${c.phoneNumber}</td>
                                <td class="px-4 py-2">
                                    <button class="btn btn-sm btn-primary" onclick="window.app.navigateTo('client-edit', { id: '${c.id}' })">Edit</button>
                                    <button class="btn btn-sm btn-danger ml-2" onclick="window.app.deleteClient('${c.id}')">Delete</button>
                                </td>
                            </tr>
                        `).join('') : `<tr><td colspan="6" class="text-center py-4">No clients found.</td></tr>`}
                    </tbody>
                </table>
            </div>
        `;
        contentArea.innerHTML = html;
    }

    // Renders the details page for a specific client.
    async function renderClientDetails(id) {
        const client = await api.fetchClientById(id);
        if (!client) {
            showMessage('Client not found.', 'danger');
            window.app.navigateTo('clients');
            return;
        }

        let html = `
            <h2 class="text-2xl font-bold mb-4">Client Details: ${client.name}</h2>
            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div><strong>Client ID:</strong> ${client.id}</div>
                <div><strong>Name:</strong> ${client.name}</div>
                <div><strong>Address:</strong> ${client.address}</div>
                <div><strong>Phone Number:</strong> ${client.phoneNumber}</div>
            </div>
            <div class="mt-6">
                <button class="btn btn-primary" onclick="window.app.navigateTo('client-edit', { id: '${client.id}' })">Edit Client</button>
                <button class="btn btn-secondary ml-2" onclick="window.app.navigateTo('clients')">Back to List</button>
            </div>
        `;
        contentArea.innerHTML = html;
    }

    // Renders the form for creating a new client.
    async function renderClientCreateForm() {
        let html = `
            <h2 class="text-2xl font-bold mb-4">Create New Client</h2>
            <form id="clientCreateForm" class="space-y-4">
                <div class="form-group">
                    <label for="name" class="form-label">Client Name:</label>
                    <input type="text" id="name" name="name" class="form-input" required>
                </div>
                <div class="form-group">
                    <label for="address" class="form-label">Address:</label>
                    <input type="text" id="address" name="address" class="form-input">
                </div>
                <div class="form-group">
                    <label for="phoneNumber" class="form-label">Phone Number:</label>
                    <input type="text" id="phoneNumber" name="phoneNumber" class="form-input">
                </div>
                <button type="submit" class="btn btn-success">Create Client</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('clients')">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle client creation form submission.
        document.getElementById('clientCreateForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const clientData = {
                name: document.getElementById('name').value,
                address: document.getElementById('address').value,
                phoneNumber: document.getElementById('phoneNumber').value
            };
            try {
                await api.createClient(clientData);
                showMessage('Client created successfully!', 'success');
                window.app.navigateTo('clients'); // Navigate back to client list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Renders the form for editing an existing client.
    async function renderClientEditForm(id) {
        const client = await api.fetchClientById(id);
        if (!client) {
            showMessage('Client not found.', 'danger');
            window.app.navigateTo('clients');
            return;
        }

        let html = `
            <h2 class="text-2xl font-bold mb-4">Edit Client: ${client.name}</h2>
            <form id="clientEditForm" class="space-y-4">
                <div class="form-group">
                    <label for="id" class="form-label">Client ID:</label>
                    <input type="text" id="id" name="id" class="form-input" value="${client.id}" readonly>
                </div>
                <div class="form-group">
                    <label for="name" class="form-label">Client Name:</label>
                    <input type="text" id="name" name="name" class="form-input" value="${client.name}" required>
                </div>
                <div class="form-group">
                    <label for="address" class="form-label">Address:</label>
                    <input type="text" id="address" name="address" class="form-input" value="${client.address}">
                </div>
                <div class="form-group">
                    <label for="phoneNumber" class="form-label">Phone Number:</label>
                    <input type="text" id="phoneNumber" name="phoneNumber" class="form-input" value="${client.phoneNumber}">
                </div>
                <button type="submit" class="btn btn-success">Update Client</button>
                <button type="button" class="btn btn-secondary ml-2" onclick="window.app.navigateTo('clients')">Cancel</button>
            </form>
        `;
        contentArea.innerHTML = html;

        // Handle client edit form submission.
        document.getElementById('clientEditForm').addEventListener('submit', async (e) => {
            e.preventDefault();
            const clientData = {
                name: document.getElementById('name').value,
                address: document.getElementById('address').value,
                phoneNumber: document.getElementById('phoneNumber').value
            };
            try {
                await api.updateClient(id, clientData);
                showMessage('Client updated successfully!', 'success');
                window.app.navigateTo('clients'); // Navigate back to client list
            } catch (error) {
                showMessage(error.message, 'danger');
            }
        });
    }

    // Initial page load: navigate to the products list when the DOM is ready.
    window.app.navigateTo('products');
});
