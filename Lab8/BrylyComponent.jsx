import React, { useState } from 'react';
import './BrylyComponent.css';

const BrylyComponent = () => {
    const [bryla, setBryla] = useState('walec');
    const [promien, setPromien] = useState('');
    const [wysokosc, setWysokosc] = useState('');
    const [obliczPole, setObliczPole] = useState(true);
    const [obliczObjetosc, setObliczObjetosc] = useState(true);

    const [wyniki, setWyniki] = useState([]);
    const [blad, setBlad] = useState('');

    const handleOblicz = (e) => {
        e.preventDefault();
        setBlad('');

        const r = parseFloat(promien);
        const h = parseFloat(wysokosc);

        if (isNaN(r) || r <= 0) {
            setBlad('Podaj poprawną, dodatnią wartość promienia (r).');
            return;
        }

        if (bryla !== 'kula' && (isNaN(h) || h <= 0)) {
            setBlad('Podaj poprawną, dodatnią wartość wysokości (h).');
            return;
        }

        if (!obliczPole && !obliczObjetosc) {
            setBlad('Zaznacz przynajmniej jedną opcję do obliczenia (Pole lub Objętość).');
            return;
        }

        let pole = null;
        let objetosc = null;
        let nazwaBryly = '';

        switch (bryla) {
            case 'walec':
                nazwaBryly = 'Walec';
                if (obliczPole) {
                    pole = 2 * Math.PI * r * (r + h);
                }
                if (obliczObjetosc) {
                    objetosc = Math.PI * Math.pow(r, 2) * h;
                }
                break;

            case 'stozek':
                nazwaBryly = 'Stożek';
                const l = Math.sqrt(Math.pow(r, 2) + Math.pow(h, 2));
                if (obliczPole) {
                    pole = Math.PI * r * (r + l);
                }
                if (obliczObjetosc) {
                    objetosc = (1 / 3) * Math.PI * Math.pow(r, 2) * h;
                }
                break;

            case 'kula':
                nazwaBryly = 'Kula';
                if (obliczPole) {
                    pole = 4 * Math.PI * Math.pow(r, 2);
                }
                if (obliczObjetosc) {
                    objetosc = (4 / 3) * Math.PI * Math.pow(r, 3);
                }
                break;

            default:
                break;
        }

        const nowyWynik = {
            id: Date.now(),
            bryla: nazwaBryly,
            promien: r,
            wysokosc: bryla === 'kula' ? '—' : h,
            pole: pole !== null ? pole.toFixed(2) : 'Nie obliczano',
            objetosc: objetosc !== null ? objetosc.toFixed(2) : 'Nie obliczano',
        };

        setWyniki((prevWyniki) => [...prevWyniki, nowyWynik]);
        setPromien('');
        setWysokosc('');
    };

    const handleBrylaChange = (e) => {
        const wybranaBryla = e.target.value;
        setBryla(wybranaBryla);
        if (wybranaBryla === 'kula') {
            setWysokosc('');
        }
        setBlad('');
    };

    return (
        <div className="bryly-container">
            <h2>Kalkulator Brył Geometrycznych</h2>

            <form onSubmit={handleOblicz} className="bryly-form">
                <div className="form-group">
                    <label htmlFor="bryla-select">Wybierz bryłę:</label>
                    <select id="bryla-select" value={bryla} onChange={handleBrylaChange}>
                        <option value="walec">Walec</option>
                        <option value="stozek">Stożek</option>
                        <option value="kula">Kula</option>
                    </select>
                </div>

                <div className="form-group">
                    <label htmlFor="promien-input">Promień (r):</label>
                    <input
                        id="promien-input"
                        type="number"
                        step="any"
                        placeholder="Wprowadź promień..."
                        value={promien}
                        onChange={(e) => setPromien(e.target.value)}
                    />
                </div>

                {bryla !== 'kula' && (
                    <div className="form-group">
                        <label htmlFor="wysokosc-input">Wysokość (h):</label>
                        <input
                            id="wysokosc-input"
                            type="number"
                            step="any"
                            placeholder="Wprowadź wysokość..."
                            value={wysokosc}
                            onChange={(e) => setWysokosc(e.target.value)}
                        />
                    </div>
                )}

                <div className="checkbox-group">
                    <label>
                        <input
                            type="checkbox"
                            checked={obliczPole}
                            onChange={(e) => setObliczPole(e.target.checked)}
                        />
                        Pole powierzchni całkowitej
                    </label>

                    <label>
                        <input
                            type="checkbox"
                            checked={obliczObjetosc}
                            onChange={(e) => setObliczObjetosc(e.target.checked)}
                        />
                        Objętość
                    </label>
                </div>

                {blad && <p className="error-message">{blad}</p>}

                <button type="submit" className="btn-oblicz">
                    Oblicz
                </button>
            </form>

            {wyniki.length > 0 && (
                <div className="wyniki-section">
                    <h3>Historia obliczeń</h3>
                    <table className="wyniki-table">
                        <thead>
                            <tr>
                                <th>Lp.</th>
                                <th>Bryła</th>
                                <th>Promień (r)</th>
                                <th>Wysokość (h)</th>
                                <th>Pole powierzchni</th>
                                <th>Objętość</th>
                            </tr>
                        </thead>
                        <tbody>
                            {wyniki.map((item, index) => (
                                <tr key={item.id}>
                                    <td>{index + 1}</td>
                                    <td>{item.bryla}</td>
                                    <td>{item.promien}</td>
                                    <td>{item.wysokosc}</td>
                                    <td>{item.pole}</td>
                                    <td>{item.objetosc}</td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            )}
        </div>
    );
};

export default BrylyComponent;