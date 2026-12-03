import { Pytanie } from './Pytanie';

export class PytanieWW extends Pytanie {
    constructor(tresc, odpowiedzi, nrPoprawnych, punktacja = 1) {
        super(tresc, punktacja);
        this.odpowiedzi = odpowiedzi;
        this.nrPoprawnych = nrPoprawnych;
    }
}

export class PytanieWWLista extends PytanieWW {
    constructor(tresc, odpowiedzi, nrPoprawnych, punktacja = 1, rozmiar = 4) {
        super(tresc, odpowiedzi, nrPoprawnych, punktacja);
        this.rozmiar = rozmiar;
    }
}

export class PytanieWWCheckbox extends PytanieWW { }