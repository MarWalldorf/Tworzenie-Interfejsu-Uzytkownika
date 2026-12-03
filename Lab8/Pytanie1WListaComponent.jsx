import React, { useState, useContext } from 'react';
import { TestContext } from '../context/TestContext';

export function Pytanie1WListaComponent({ pytanie }) {
    const [poprawne, setPoprawne] = useState(false);
    const [wybrana, setWybrana] = useState('');
    const { zmienPunktacje } = useContext(TestContext);

    const handleChange = (e) => {
        const val = e.target.value;
        setWybrana(val);

        const czyPoprawne = val !== '' && Number(val) === pytanie.nrPoprawnej;
        if (czyPoprawne !== poprawne) {
            setPoprawne(czyPoprawne);
            zmienPunktacje(czyPoprawne ? pytanie.punktacja : -pytanie.punktacja);
        }
    };

    return (
        <div style={{ backgroundColor: poprawne ? 'yellow' : 'white', padding: '10px' }}>
            <p><b>{pytanie.tresc}</b></p>
            <select value={wybrana} size={pytanie.rozmiar} onChange={handleChange}>
                {pytanie.rozmiar === 1 && (
                    <option value="" disabled>-- Wybierz odpowiedź --</option>
                )}
                {pytanie.odpowiedzi.map((odp, idx) => (
                    <option key={idx} value={idx}>
                        {odp}
                    </option>
                ))}
            </select>
        </div>
    );
}