import React, { useState, useContext } from 'react';
import { TestContext } from '../context/TestContext';

export function Pytanie1WRadioComponent({ pytanie, numer }) {
    const [poprawne, setPoprawne] = useState(false);
    const [wybrana, setWybrana] = useState(null);
    const { zmienPunktacje } = useContext(TestContext);

    const handleChange = (index) => {
        setWybrana(index);
        const czyPoprawne = index === pytanie.nrPoprawnej;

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
                            type="radio"
                            name={`pyt_${numer}`}
                            checked={wybrana === idx}
                            onChange={() => handleChange(idx)}
                        />{' '}
                        {odp}
                    </label>
                </div>
            ))}
        </div>
    );
}