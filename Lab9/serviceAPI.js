const API_URL = 'https://localhost:5214/api/Laptopy';

export async function getLaptops() {
    const response = await fetch(API_URL);
    if (!response.ok) {
        throw new Error('B³¹d podczas pobierania listy laptopów');
    }
    return await response.json();
}

export async function addLaptop(laptop) {
    const { id, ...laptopData } = laptop;
    const response = await fetch(API_URL, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(laptopData)
    });
    if (!response.ok) {
        throw new Error('B³¹d podczas dodawania laptopa');
    }

    return await response.json();
}

export async function updateLaptop(id, laptop) {
    const response = await fetch(`${API_URL}/${id}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(laptop)
    });
    if (!response.ok) {
        throw new Error('B³¹d podczas aktualizacji laptopa');
    }
}

export async function deleteLaptop(id) {
    const response = await fetch(`${API_URL}/${id}`, {
        method: 'DELETE'
    });
    if (!response.ok) {
        throw new Error('B³¹d podczas usuwania laptopa');
    }
}