"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.dateTimeFormat = exports.timeFormat = exports.dateFormat = void 0;
const dateFormat = (value, options = { day: '2-digit', month: '2-digit', year: 'numeric' }, locale = 'pt-BR') => {
    if (value === null || value === undefined || value === '')
        return '';
    if (typeof value === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(value)) {
        const [a, m, d] = value.split('-');
        return `${d}/${m}/${a}`;
    }
    const date = value instanceof Date ? value : new Date(value);
    if (isNaN(date.getTime()))
        return '';
    return date.toLocaleDateString(locale, options);
};
exports.dateFormat = dateFormat;
const timeFormat = (value) => {
    if (!value)
        return '';
    const m = /(\d{2}):(\d{2})/.exec(value);
    return m ? `${m[1]}:${m[2]}` : '';
};
exports.timeFormat = timeFormat;
const dateTimeFormat = (value, locale = 'pt-BR') => {
    const d = (0, exports.dateFormat)(value, undefined, locale);
    const t = typeof value === 'string' && value.includes('T') ? (0, exports.timeFormat)(value.split('T')[1]) : '';
    return t ? `${d} ${t}` : d;
};
exports.dateTimeFormat = dateTimeFormat;
