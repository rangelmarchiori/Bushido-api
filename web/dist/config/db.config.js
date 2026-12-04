"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.fonte = exports.dbConfig = void 0;
exports.dbConfig = {
    host: process.env.DB_HOST ?? '127.0.0.1',
    port: Number(process.env.DB_PORT ?? 3306),
    user: process.env.DB_USER ?? 'root',
    password: process.env.DB_PASS ?? '',
    database: process.env.DB_NAME ?? 'bushido',
    dateStrings: true,
    decimalNumbers: true,
    charset: 'utf8mb4',
    waitForConnections: true,
    connectionLimit: 5,
};
exports.fonte = (process.env.FONTE ?? 'db');
