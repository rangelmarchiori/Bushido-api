import { Application } from 'express';
import { dateFormat, timeFormat, dateTimeFormat } from './date.helper';

const helpers: Record<string, unknown> = {
  dateFormat,
  timeFormat,
  dateTimeFormat,
};

export const registerHelpers = (app: Application): void => {
  Object.assign(app.locals, helpers);
};
