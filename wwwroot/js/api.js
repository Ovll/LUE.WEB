// wwwroot/js/api.js

const BASE_URL = 'http://localhost:5181/api'; // ACTUAL BACKEND URL

// --- Utility function for API calls ---
async function fetchData(endpoint, options = {}) {
    const url = `${BASE_URL}/${endpoint}`;
    try {
        const response = await fetch(url, options);
        if (!response.ok) {
            const errorBody = await response.json().catch(() => ({ message: response.statusText }));
            throw new Error(errorBody.message || `HTTP error! Status: ${response.status}`);
        }
        // Check if the response has content before parsing as JSON
        const contentType = response.headers.get("content-type");
        if (contentType && contentType.includes("application/json")) {
            return await response.json();
        }
        // For 204 No Content or other non-JSON responses, return null or handle as needed
        return null;
    } catch (error) {
        console.error('API call error:', error);
        throw error;
    }
}

// --- Product API Calls ---

// Fetches all products with optional sorting and multiple filter types.
export async function fetchProducts(sortBy = '', sortOrder = '', filterTypes = []) {
    let query = `Products?`;
    if (sortBy) query += `sortBy=${sortBy}&`;
    if (sortOrder) query += `sortOrder=${sortOrder}&`;
    // Append multiple filterType parameters for each selected type
    // The backend expects multiple 'filterTypes' query parameters, not a JSON string.
    if (filterTypes && filterTypes.length > 0) {
        filterTypes.forEach(type => {
            query += `filterTypes=${encodeURIComponent(type)}&`;
        });
    }
    return fetchData(query);
}

// Fetches a single product by its SKU.
export async function fetchProductBySku(sku) {
    return fetchData(`Products/${sku}`);
}

// Creates a new product.
export async function createProduct(productData) {
    return fetchData('Products', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(productData),
    });
}

// Updates an existing product's details.
export async function updateProductDetails(sku, productData) {
    return fetchData(`Products/${sku}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(productData),
    });
}

// Updates the quantity of an existing product.
export async function updateProductQuantity(sku, quantityToAdd) {
    return fetchData(`Products/${sku}/quantity`, {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ quantityToAdd }),
    });
}

// Deletes a product by its SKU.
export async function deleteProduct(sku) {
    return fetchData(`Products/${sku}`, {
        method: 'DELETE',
    });
}

// Exports product data to a CSV file.
export async function exportProductsToCsv(sortBy = '', sortOrder = '', filterTypes = []) {
    let query = `Products/export-csv?`;
    if (sortBy) query += `sortBy=${sortBy}&`;
    if (sortOrder) query += `sortOrder=${sortOrder}&`;
    // Append multiple filterType parameters for each selected type
    if (filterTypes && filterTypes.length > 0) {
        filterTypes.forEach(type => {
            query += `filterTypes=${encodeURIComponent(type)}&`;
        });
    }

    const url = `${BASE_URL}/${query}`;
    try {
        const response = await fetch(url);
        if (!response.ok) {
            const errorBody = await response.text();
            throw new Error(`HTTP error! Status: ${response.status}, Message: ${errorBody}`);
        }
        return await response.blob();
    } catch (error) {
        console.error('API call error for CSV export:', error);
        throw error;
    }
}


// --- Order API Calls ---

// Fetches all orders with optional payment and delivery status filters.
export async function fetchOrders(paymentStatus = '', deliveryStatus = '') {
    let query = `Orders?`;
    if (paymentStatus) query += `paymentStatus=${paymentStatus}&`;
    if (deliveryStatus) query += `deliveryStatus=${deliveryStatus}&`;
    return fetchData(query);
}

// Fetches a single order by its ID.
export async function fetchOrderById(id) {
    return fetchData(`Orders/${id}`);
}

// Places a new order.
export async function placeOrder(orderData) {
    return fetchData('Orders', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(orderData),
    });
}

// Updates the status of an order (paymentStatus, deliveryStatus).
export async function updateOrderStatus(id, statusUpdateData) {
    return fetchData(`Orders/${id}/status`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(statusUpdateData),
    });
}

// Deletes an order by its ID.
export async function deleteOrder(id) {
    return fetchData(`Orders/${id}`, {
        method: 'DELETE',
    });
}

// --- Client API Calls ---

// Fetches all clients.
export async function fetchClients() {
    return fetchData('Clients');
}

// Fetches a single client by its ID.
export async function fetchClientById(id) {
    return fetchData(`Clients/${id}`);
}

// Creates a new client.
export async function createClient(clientData) {
    return fetchData('Clients', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(clientData),
    });
}

// Updates an existing client's details.
export async function updateClient(id, clientData) {
    return fetchData(`Clients/${id}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(clientData),
    });
}

// Deletes a client by its ID.
export async function deleteClient(id) {
    return fetchData(`Clients/${id}`, {
        method: 'DELETE',
    });
}

// --- Product Type API Calls (Fixed Enum Types) ---

// Fetches all available product type names from the backend (e.g., from the ProductType enum).
// This assumes a backend endpoint like /api/ProductTypes that returns an array of strings.
export async function fetchProductTypeNames() {
    // Expecting an array of strings like ["ConstructionEquipment", "Sedan", ...]
    return fetchData('ProductTypes');
}

// --- Engine Type API Calls (Fixed Enum Types) ---
// This assumes a backend endpoint like /api/EngineTypes that returns an array of strings.
export async function fetchEngineTypeNames() {
    // Expecting an array of strings like ["Diesel", "Gasoline", ...]
    return fetchData('EngineTypes');
}
