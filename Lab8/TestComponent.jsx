import React, { useState, useCallback } from 'react';
import { TestContext } from '../context/TestContext';
import { WierszComponent } from './WierszComponent';

import { PytanieInput, PytanieTextarea } from '../models/PytanieOtwarte';
import { Pytanie1WRadio, Pytanie1WLista } from '../models/Pytanie1W';
import { PytanieWWLista, PytanieWWCheckbox } from '../models/PytanieWW';

const PYTANIA_DANE = [
    new PytanieInput(
        'Podaj nazwę firmy produkującej procesory Ryzen:',
        'AMD',
        1
    ),
    new PytanieTextarea(
        'Wpisz skrót nazwy pamięci operacyjnej o dostępie swobodnym:',
        'RAM',
        1
    ),
    new Pytanie1WLista(
        'Jaki program uruchamia system operacyjny zaraz po włączeniu płyty głównej komputera?',
        ['UEFI', 'Word', 'Kompilator', 'Sterownik'],
        0,
        1,
        1
    ),
    new Pytanie1WLista(
        'Wskaż protokół zapewniający szyfrowane połączenie ze stronami WWW:',
        ['HTTPS', 'HTTP', 'FTP', 'TELNET'],
        0,
        1,
        4
    ),
    new Pytanie1WRadio(
        'Wskaż symetryczny standard złącza w nowoczesnych laptopach i smartfonach:',
        ['USB-C', 'VGA', 'DVI', 'PS/2'],
        0,
        1
    ),
    new PytanieWWLista(
        'Zaznacz wszystkie technologie matryc ekranowych (Ctrl + klik):',
        ['OLED', 'IPS', 'SATA', 'PCIe'],
        [0, 1],
        2,
        4
    ),
    new PytanieWWCheckbox(
        'Zaznacz podzespoły będące pamięcią masową:',
        ['SSD', 'HDD', 'Zasilacz', 'Radiator'],
        [0, 1],
        2
    ),
    new PytanieWWCheckbox(
        'Zaznacz bezprzewodowe standardy łączności:',
        ['Wi-Fi', 'Bluetooth', 'Ethernet', 'HDMI'],
        [0, 1],
        2
    ),
    new PytanieInput(
        'Co przedstawia poniższy obrazek?',
        'papugę',
        1,
        '/Grafika/obrazek.jpg'
    ),
];

export function TestComponent() {
    const [punktacja, setPunktacja] = useState(0);
    const [czySprawdzono, setCzySprawdzono] = useState(false);
    const [tableKey, setTableKey] = useState(0);

    const zmienPunktacje = useCallback((delta) => {
        setPunktacja((prev) => prev + delta);
    }, []);

    const maksPunktow = PYTANIA_DANE.reduce((suma, pyt) => suma + pyt.punktacja, 0);

    const handlePrzyciskClick = () => {
        if (!czySprawdzono) {
            // Naciśnięcie "Sprawdź" -> odkrywa wynik i zmienia etykietę przycisku na "Ok"
            setCzySprawdzono(true);
        } else {
            // Naciśnięcie "Ok" -> resetuje stan tabeli przez zmianę key, zeruje punkty i ukrywa wynik
            setTableKey((prev) => prev + 1);
            setPunktacja(0);
            setCzySprawdzono(false);
        }
    };

    return (
        <TestContext.Provider value={{ zmienPunktacje }}>
            <div style={{ fontFamily: 'Arial, sans-serif', margin: '20px' }}>
                <h1 style={{ lineHeight: '1.3', fontSize: '28px', marginBottom: '20px' }}>
                    Test wiedzy: Sprzęt i technologie komputerowe
                </h1>

                <table
                    key={tableKey}
                    border="1"
                    cellPadding="8"
                    cellSpacing="0"
                    width="850"
                    style={{ borderCollapse: 'collapse' }}
                >
                    <thead>
                        <tr style={{ backgroundColor: '#E2E2E2' }}>
                            <th width="50" align="center">Lp.</th>
                            <th align="left">Pytanie i pole odpowiedzi</th>
                        </tr>
                    </thead>
                    <tbody>
                        {PYTANIA_DANE.map((pytanie, index) => (
                            <WierszComponent
                                key={index}
                                pytanie={pytanie}
                                numer={index + 1}
                            />
                        ))}
                    </tbody>
                </table>

                <div style={{ marginTop: '20px' }}>
                    <button
                        type="button"
                        onClick={handlePrzyciskClick}
                        style={{ padding: '8px 20px', fontSize: '16px', cursor: 'pointer' }}
                    >
                        {czySprawdzono ? 'Ok' : 'Sprawdź'}
                    </button>

                    {czySprawdzono && (
                        <span style={{ marginLeft: '20px', fontSize: '18px', fontWeight: 'bold' }}>
                            Uzyskana punktacja: {punktacja} / {maksPunktow} pkt
                        </span>
                    )}
                </div>
            </div>
        </TestContext.Provider>
    );
}