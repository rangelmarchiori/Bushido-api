"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.registerHelpers = void 0;
const date_helper_1 = require("./date.helper");
const helpers = {
    dateFormat: date_helper_1.dateFormat,
    timeFormat: date_helper_1.timeFormat,
    dateTimeFormat: date_helper_1.dateTimeFormat,
};
const registerHelpers = (app) => {
    Object.assign(app.locals, helpers);
};
exports.registerHelpers = registerHelpers;
