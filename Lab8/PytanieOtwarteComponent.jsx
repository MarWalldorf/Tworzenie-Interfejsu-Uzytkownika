import React, { useState, useContext } from 'react';
import { TestContext } from '../context/TestContext';
import { PytanieTextarea } from '../models/PytanieOtwarte';

export function PytanieOtwarteComponent({ pytanie }) {
    const [poprawne, setPoprawne] = useState(false);
    const [tekst, setTekst] = useState('');
    const { zmienPunktacje } = useContext(TestContext);

    const handleChange = (e) => {
        const val = e.target.value;
        setTekst(val);

        const czyPoprawne =
            val.trim().toLowerCase() === pytanie.poprawnaOdpowiedz.trim().toLowerCase();

        if (czyPoprawne !== poprawne) {
            setPoprawne(czyPoprawne);
            zmienPunktacje(czyPoprawne ? pytanie.punktacja : -pytanie.punktacja);
        }
    };

    const isTextarea = pytanie instanceof PytanieTextarea;

    return (
        <div style={{ backgroundColor: poprawne ? 'yellow' : 'white', padding: '10px' }}>
            <p><b>{pytanie.tresc}</b></p>
            {pytanie.obrazek && (
                <div style={{ marginBottom: '10px' }}>
                    <img src={pytanie.obrazek} alt="Grafika pomocnicza" width="250" />
                </div>
            )}
            {isTextarea ? (
                <textarea
                    rows={2}
                    cols={25}
                    placeholder="Wpisz skrót..."
                    value={tekst}
                    onChange={handleChange}
                />
            ) : (
                <input
                    type="text"
                    size={30}
                    placeholder="Wpisz odpowiedź..."
                    value={tekst}
                    onChange={handleChange}
                />
            )}
        </div>
    );
}