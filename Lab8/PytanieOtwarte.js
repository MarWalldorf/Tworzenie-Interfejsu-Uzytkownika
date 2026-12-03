import { Pytanie } from './Pytanie';

export class PytanieOtwarte extends Pytanie {
    constructor(tresc, poprawnaOdpowiedz, punktacja = 1, obrazek = null) {
        super(tresc, punktacja, obrazek);
        this.poprawnaOdpowiedz = poprawnaOdpowiedz;
    }
}

export class PytanieInput extends PytanieOtwarte { }

export class PytanieTextarea extends PytanieOtwarte { }