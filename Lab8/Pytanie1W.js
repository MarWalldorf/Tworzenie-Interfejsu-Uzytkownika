import { Pytanie } from './Pytanie';

export class Pytanie1W extends Pytanie {
    constructor(tresc, odpowiedzi, nrPoprawnej, punktacja = 1) {
        super(tresc, punktacja);
        this.odpowiedzi = odpowiedzi;
        this.nrPoprawnej = nrPoprawnej;
    }
}

export class Pytanie1WRadio extends Pytanie1W { }

export class Pytanie1WLista extends Pytanie1W {
    constructor(tresc, odpowiedzi, nrPoprawnej, punktacja = 1, rozmiar = 1) {
        super(tresc, odpowiedzi, nrPoprawnej, punktacja);
        this.rozmiar = rozmiar;
    }
}