import { useState } from 'react';
import { Laptop } from './Laptop';
import { useShopContext } from './ShopContext';
import { addLaptop } from './serviceAPI';

function NewLaptopComponent() {
    const { state, dispatch } = useShopContext();
    const [laptop, setLaptop] = useState(new Laptop(0, '', '', 16, 0, true));

    if (state.editedRecord) {
        return null;
    }

    async function handleAdd(e) {
        e.preventDefault();
        if (!laptop.producent.trim() || !laptop.model.trim()) {
            alert('Podaj producenta i model laptopa.');
            return;
        }

        try {
            const createdLaptop = await addLaptop(laptop);
            dispatch({
                type: 'ADD_LAPTOP',
                payload: createdLaptop
            });
            setLaptop(new Laptop(0, '', '', 16, 0, true));
        } catch (error) {
            console.error(error);
            alert('Błąd podczas zapisywania nowego laptopa do bazy.');
        }
    }

    return (
        <form onSubmit={handleAdd} style={{ marginTop: '20px' }}>
            <div>
                <label htmlFor="producent">Producent: </label>
                <input
                    type="text"
                    id="producent"
                    value={laptop.producent}
                    onChange={(e) => setLaptop({ ...laptop, producent: e.target.value })}
                />
            </div>
            <div>
                <label htmlFor="model">Model: </label>
                <input
                    type="text"
                    id="model"
                    value={laptop.model}
                    onChange={(e) => setLaptop({ ...laptop, model: e.target.value })}
                />
            </div>
            <div>
                <label htmlFor="ram">Pamięć RAM (GB): </label>
                <input
                    type="number"
                    id="ram"
                    value={laptop.pamiecRamGB}
                    onChange={(e) => setLaptop({ ...laptop, pamiecRamGB: Number(e.target.value) })}
                />
            </div>
            <div>
                <label htmlFor="cena">Cena (zł): </label>
                <input
                    type="number"
                    step="0.01"
                    id="cena"
                    value={laptop.cena}
                    onChange={(e) => setLaptop({ ...laptop, cena: Number(e.target.value) })}
                />
            </div>
            <div>
                <label htmlFor="czyDostepny">Dostępny: </label>
                <input
                    type="checkbox"
                    id="czyDostepny"
                    checked={laptop.czyDostepny}
                    onChange={(e) => setLaptop({ ...laptop, czyDostepny: e.target.checked })}
                />
            </div>
            <button type="submit">Dodaj</button>
        </form>
    );
}

export default NewLaptopComponent;