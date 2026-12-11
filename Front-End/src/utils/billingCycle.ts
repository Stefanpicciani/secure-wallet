/**
 * Ciclo financeiro mensal.
 *
 * O mês financeiro começa no dia do recebimento (CYCLE_START_DAY) do mês anterior
 * e termina na véspera do mesmo dia no mês de referência.
 * Ex.: com início no dia 28, o ciclo de Julho vai de 28/06 até 27/07 (inclusive).
 * Uma despesa de 28/07 já pertence ao ciclo de Agosto.
 */
export const CYCLE_START_DAY = 28;

export interface BillingCycle {
    /** Mês de referência, de 1 a 12 */
    month: number;
    year: number;
}

/**
 * Converte "YYYY-MM-DD" (ou ISO completo) para uma data local, evitando o
 * deslocamento de fuso horário que o `new Date("YYYY-MM-DD")` causa (interpreta como UTC).
 */
export const parseLocalDate = (value: string | Date): Date => {
    if (value instanceof Date) return value;

    const match = /^(\d{4})-(\d{2})-(\d{2})/.exec(value);
    if (match) {
        return new Date(Number(match[1]), Number(match[2]) - 1, Number(match[3]));
    }

    return new Date(value);
};

/** Devolve o ciclo (mês/ano de referência) a que uma data pertence. */
export const getBillingCycle = (value: string | Date, startDay: number = CYCLE_START_DAY): BillingCycle => {
    const date = parseLocalDate(value);
    let month = date.getMonth() + 1;
    let year = date.getFullYear();

    if (date.getDate() >= startDay) {
        month += 1;
        if (month > 12) {
            month = 1;
            year += 1;
        }
    }

    return { month, year };
};

/** Indica se a data pertence ao ciclo do mês/ano informados. */
export const isInBillingCycle = (
    value: string | Date,
    month: number,
    year: number,
    startDay: number = CYCLE_START_DAY
): boolean => {
    const cycle = getBillingCycle(value, startDay);
    return cycle.month === month && cycle.year === year;
};

/** Intervalo do ciclo: início inclusivo e fim exclusivo, em datas locais. */
export const getBillingCycleRange = (
    month: number,
    year: number,
    startDay: number = CYCLE_START_DAY
): { start: Date; end: Date } => ({
    start: new Date(year, month - 2, startDay),
    end: new Date(year, month - 1, startDay),
});
