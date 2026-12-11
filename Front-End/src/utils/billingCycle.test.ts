import { getBillingCycle, getBillingCycleRange, isInBillingCycle } from './billingCycle';

describe('getBillingCycle', () => {
    it('coloca o dia 28 no ciclo do mês seguinte', () => {
        expect(getBillingCycle('2026-06-28')).toEqual({ month: 7, year: 2026 });
    });

    it('mantém dias antes do 28 no próprio mês', () => {
        expect(getBillingCycle('2026-07-27')).toEqual({ month: 7, year: 2026 });
        expect(getBillingCycle('2026-07-01')).toEqual({ month: 7, year: 2026 });
    });

    it('o dia 28 do mês de referência já abre o ciclo seguinte', () => {
        expect(getBillingCycle('2026-07-28')).toEqual({ month: 8, year: 2026 });
    });

    it('vira o ano a partir de 28 de dezembro', () => {
        expect(getBillingCycle('2026-12-28')).toEqual({ month: 1, year: 2027 });
        expect(getBillingCycle('2026-12-31')).toEqual({ month: 1, year: 2027 });
    });

    it('trata fevereiro e o dia 29 de anos bissextos', () => {
        expect(getBillingCycle('2024-02-29')).toEqual({ month: 3, year: 2024 });
        expect(getBillingCycle('2024-01-28')).toEqual({ month: 2, year: 2024 });
    });

    it('aceita objeto Date', () => {
        expect(getBillingCycle(new Date(2026, 5, 28))).toEqual({ month: 7, year: 2026 });
    });
});

describe('isInBillingCycle', () => {
    it('28/06 aparece em Julho e não em Junho', () => {
        expect(isInBillingCycle('2026-06-28', 7, 2026)).toBe(true);
        expect(isInBillingCycle('2026-06-28', 6, 2026)).toBe(false);
    });
});

describe('getBillingCycleRange', () => {
    it('Julho vai de 28/06 a 28/07 (fim exclusivo)', () => {
        const { start, end } = getBillingCycleRange(7, 2026);
        expect(start).toEqual(new Date(2026, 5, 28));
        expect(end).toEqual(new Date(2026, 6, 28));
    });

    it('Janeiro começa em 28/12 do ano anterior', () => {
        expect(getBillingCycleRange(1, 2027).start).toEqual(new Date(2026, 11, 28));
    });
});
