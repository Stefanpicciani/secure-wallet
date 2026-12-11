import { parseLocalDate } from './billingCycle';

const fortmatDate = (date: string): string => {
    const dateFormatted = parseLocalDate(date);
    const year = dateFormatted.getFullYear();
    const day = String(dateFormatted.getDate()).padStart(2, '0');
    const month = String(dateFormatted.getMonth() + 1).padStart(2, '0');

    return `${day}/${month}/${year}`;
}

export default fortmatDate;
