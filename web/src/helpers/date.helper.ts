export const dateFormat = (
  value: string | Date | number | null | undefined,
  options: Intl.DateTimeFormatOptions = { day: '2-digit', month: '2-digit', year: 'numeric' },
  locale = 'pt-BR',
): string => {
  if (value === null || value === undefined || value === '') return '';

  if (typeof value === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(value)) {
    const [a, m, d] = value.split('-');
    return `${d}/${m}/${a}`;
  }

  const date = value instanceof Date ? value : new Date(value);
  if (isNaN(date.getTime())) return '';
  return date.toLocaleDateString(locale, options);
};

export const timeFormat = (value: string | null | undefined): string => {
  if (!value) return '';
  const m = /(\d{2}):(\d{2})/.exec(value);
  return m ? `${m[1]}:${m[2]}` : '';
};

export const dateTimeFormat = (
  value: string | Date | null | undefined,
  locale = 'pt-BR',
): string => {
  const d = dateFormat(value, undefined, locale);
  const t = typeof value === 'string' && value.includes('T') ? timeFormat(value.split('T')[1]) : '';
  return t ? `${d} ${t}` : d;
};
