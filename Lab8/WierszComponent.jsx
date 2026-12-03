import React from 'react';
import { Pytanie1WRadio, Pytanie1WLista } from '../models/Pytanie1W';
import { PytanieOtwarte } from '../models/PytanieOtwarte';
import { PytanieWWLista, PytanieWWCheckbox } from '../models/PytanieWW';

import { Pytanie1WRadioComponent } from './Pytanie1WRadioComponent';
import { Pytanie1WListaComponent } from './Pytanie1WListaComponent';
import { PytanieOtwarteComponent } from './PytanieOtwarteComponent';
import { PytanieWWListaComponent } from './PytanieWWListaComponent';
import { PytanieWWCheckboxComponent } from './PytanieWWCheckboxComponent';

export function WierszComponent({ pytanie, numer }) {
    const renderujKomponentPytania = () => {
        if (pytanie instanceof Pytanie1WRadio) {
            return <Pytanie1WRadioComponent pytanie={pytanie} numer={numer} />;
        }
        if (pytanie instanceof Pytanie1WLista) {
            return <Pytanie1WListaComponent pytanie={pytanie} />;
        }
        if (pytanie instanceof PytanieOtwarte) {
            return <PytanieOtwarteComponent pytanie={pytanie} />;
        }
        if (pytanie instanceof PytanieWWLista) {
            return <PytanieWWListaComponent pytanie={pytanie} />;
        }
        if (pytanie instanceof PytanieWWCheckbox) {
            return <PytanieWWCheckboxComponent pytanie={pytanie} />;
        }
        return <span>Nieobs³ugiwany typ pytania</span>;
    };

    return (
        <tr>
            <td align="center" width="50">
                <b>{numer}</b>
            </td>
            <td>{renderujKomponentPytania()}</td>
        </tr>
    );
}