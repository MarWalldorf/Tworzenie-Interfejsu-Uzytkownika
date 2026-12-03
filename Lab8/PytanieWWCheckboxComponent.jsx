import React, { useState, useContext } from 'react';
import { TestContext } from '../context/TestContext';

export function PytanieWWCheckboxComponent({ pytanie }) {
    const [poprawne, setPoprawne] = useState(false);
    const [wybrane, setWybrane] = useState([]);
    const { zmienPunktacje } = useContext(TestContext);

    const sprawdzPoprawnosc = (zaznaczoneIndeksy) => {
        if (zaznaczoneIndeksy.length !== pytanie.nrPoprawnych.length) return false;
        const posortowaneWybrane = [...zaznaczoneIndeksy].sort();
        const posortowanePoprawne = [...pytanie.nrPoprawnych].sort();
        return posortowaneWybrane.every((val, i) => val === posortowanePoprawne[i]);
    };

    const handleToggle = (idx) => {
        const noweWybrane = wybrane.includes(idx)
            ? wybrane.filter((item) => item !== idx)
            : [...wybrane, idx];

        setWybrane(noweWybrane);

        const czyPoprawne = sprawdzPoprawnosc(noweWybrane);
        if (czyPoprawne !== poprawne) {
            setPoprawne(czyPoprawne);
            zmienPunktacje(czyPoprawne ? pytanie.punktacja : -pytanie.punktacja);
        }
    };

    return (
        <div style={{ backgroundColor: poprawne ? 'yellow' : 'white', padding: '10px' }}>
            <p><b>{pytanie.tresc}</b></p>
            {pytanie.odpowiedzi.map((odp, idx) => (
                <div key={idx}>
                    <label>
                        <input
                            type="checkbox"
                            checked={wybrane.includes(idx)}
                            onChange={() => handleToggle(idx)}
                        />{' '}
                        {odp}
                    </label>
                </div>
            ))}
        </div>
    );
}