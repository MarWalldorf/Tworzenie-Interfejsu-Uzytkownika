import { useEffect } from 'react';
import { useShopContext } from './ShopContext';
import { getLaptops } from './serviceAPI';
import './LaptopListComponent.css';
import LaptopComponent from './LaptopComponent';

function LaptopListComponent() {
    const { state, dispatch } = useShopContext();

    useEffect(() => {
        async function fetchInitialData() {
            try {
                const data = await getLaptops();
                dispatch({ type: 'SET_LAPTOPS', payload: data });
            } catch (error) {
                console.error(error);
                alert('Nie uda³o siê pobraæ danych z API.');
            }
        }
        fetchInitialData();
    }, [dispatch]);

    return (
        <table>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Producent</th>
                    <th>Model</th>
                    <th>RAM (GB)</th>
                    <th>Cena</th>
                    <th>Status</th>
                    <th>Usuwanie</th>
                    <th>Edycja</th>
                </tr>
            </thead>
            <tbody>
                {state.laptops.map((laptop) => (
                    <LaptopComponent key={laptop.id} laptop={laptop} />
                ))}
            </tbody>
        </table>
    );
}

export default LaptopListComponent;