import React, { useState, useContext } from 'react';
import { TestContext } from '../context/TestContext';

export function PytanieWWListaComponent({ pytanie }) {
    const [poprawne, setPoprawne] = useState(false);
    const [wybrane, setWybrane] = useState([]);
    const { zmienPunktacje } = useContext(TestContext);

    const sprawdzPoprawnosc = (zaznaczoneIndeksy) => {
        if (zaznaczoneIndeksy.length !== pytanie.nrPoprawnych.length) return false;
        const posortowaneWybrane = [...zaznaczoneIndeksy].sort();
        const posortowanePoprawne = [...pytanie.nrPoprawnych].sort();
        return posortowaneWybrane.every((val, i) => val === posortowanePoprawne[i]);
    };

    const handleChange = (e) => {
        const selectedOptions = Array.from(e.target.selectedOptions, (opt) => Number(opt.value));
        setWybrane(selectedOptions);

        const czyPoprawne = sprawdzPoprawnosc(selectedOptions);
        if (czyPoprawne !== poprawne) {
            setPoprawne(czyPoprawne);
            zmienPunktacje(czyPoprawne ? pytanie.punktacja : -pytanie.punktacja);
        }
    };

    return (
        <div style={{ backgroundColor: poprawne ? 'yellow' : 'white', padding: '10px' }}>
            <p><b>{pytanie.tresc}</b></p>
            <select multiple size={pytanie.rozmiar} value={wybrane} onChange={handleChange}>
                {pytanie.odpowiedzi.map((odp, idx) => (
                    <option key={idx} value={idx}>
                        {odp}
                    </option>
                ))}
            </select>
        </div>
    );
}