export class Pytanie {
    constructor(tresc, punktacja = 1, obrazek = null) {
        this.tresc = tresc;
        this.punktacja = punktacja;
        this.obrazek = obrazek;
    }
}