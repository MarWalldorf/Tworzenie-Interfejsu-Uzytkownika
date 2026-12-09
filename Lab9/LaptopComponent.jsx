import { useState } from 'react';
import { useShopContext } from './ShopContext';
import { deleteLaptop, updateLaptop } from './serviceAPI';

function LaptopComponent({ laptop }) {
    const { state, dispatch } = useShopContext();
    const [isEdited, setIsEdited] = useState(false);
    const [editedLaptop, setEditedLaptop] = useState(laptop);

    async function handleDelete() {
        try {
            await deleteLaptop(laptop.id);
            dispatch({
                type: 'REMOVE_LAPTOP',
                payload: laptop.id
            });
        } catch (error) {
            console.error(error);
            alert('Błąd podczas usuwania rekordu z bazy danych.');
        }
    }

    function handleEditStart() {
        setEditedLaptop(laptop);
        setIsEdited(true);
        dispatch({ type: 'SET_EDITED' });
    }

    async function handleUpdate() {
        try {
            await updateLaptop(laptop.id, editedLaptop);
            dispatch({
                type: 'UPDATE_LAPTOP',
                payload: editedLaptop
            });
            dispatch({ type: 'CLEAR_EDITED' });
            setIsEdited(false);
        } catch (error) {
            console.error(error);
            alert('Błąd podczas aktualizacji rekordu w bazie danych.');
        }
    }

    return !isEdited ? (
        <tr>
            <td>{laptop.id}</td>
            <td>{laptop.producent}</td>
            <td>{laptop.model}</td>
            <td>{laptop.pamiecRamGB} GB</td>
            <td>{laptop.cena} zł</td>
            <td>{laptop.czyDostepny ? 'Dostępny' : 'Brak w magazynie'}</td>
            <td>
                <button onClick={handleDelete} disabled={state.editedRecord}>
                    Usuń
                </button>
            </td>
            <td>
                <button onClick={handleEditStart} disabled={state.editedRecord}>
                    Edytuj
                </button>
            </td>
        </tr>
    ) : (
        <tr>
            <td>{laptop.id}</td>
            <td>
                <input
                    type="text"
                    value={editedLaptop.producent}
                    onChange={(e) => setEditedLaptop({ ...editedLaptop, producent: e.target.value })}
                />
            </td>
            <td>
                <input
                    type="text"
                    value={editedLaptop.model}
                    onChange={(e) => setEditedLaptop({ ...editedLaptop, model: e.target.value })}
                />
            </td>
            <td>
                <input
                    type="number"
                    value={editedLaptop.pamiecRamGB}
                    onChange={(e) => setEditedLaptop({ ...editedLaptop, pamiecRamGB: Number(e.target.value) })}
                />
            </td>
            <td>
                <input
                    type="number"
                    step="0.01"
                    value={editedLaptop.cena}
                    onChange={(e) => setEditedLaptop({ ...editedLaptop, cena: Number(e.target.value) })}
                />
            </td>
            <td>
                <input
                    type="checkbox"
                    checked={editedLaptop.czyDostepny}
                    onChange={(e) => setEditedLaptop({ ...editedLaptop, czyDostepny: e.target.checked })}
                />
            </td>
            <td></td>
            <td>
                <button onClick={handleUpdate}>Zatwierdź</button>
            </td>
        </tr>
    );
}

export default LaptopComponent;