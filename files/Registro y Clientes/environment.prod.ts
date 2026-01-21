export const environment = {
  production: true,
  apiUrl: 'https://api.holbill.holzelconsulting.com/api',
  appName: 'HolBill',
  appVersion: '1.0.0',
  tokenKey: 'holbill_token',
  refreshTokenKey: 'holbill_refresh_token',
  userKey: 'holbill_user',
  languageKey: 'holbill_language',
  defaultLanguage: 'es',
  itemsPerPage: 20,
  maxFileSize: 5 * 1024 * 1024, // 5MB
  allowedImageTypes: ['image/jpeg', 'image/png', 'image/gif'],
  allowedDocumentTypes: ['application/pdf', 'application/vnd.ms-excel', 'text/csv'],
  sessionTimeoutMinutes: 60
};
