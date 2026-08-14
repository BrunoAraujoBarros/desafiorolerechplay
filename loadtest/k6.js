import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: Number(__ENV.VUS || 10),
  duration: __ENV.DURATION || '30s',
  thresholds: {
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<2000'],
  },
};

const baseUrl = __ENV.BASE_URL || 'http://localhost:5100';
const target = __ENV.TARGET || 'search';

const targets = {
  search: { method: 'GET', path: '/api/incidents/orders/search?customerId=4589' },
  pagination: { method: 'GET', path: '/api/incidents/orders?page=8000&pageSize=50' },
  report: { method: 'GET', path: '/api/incidents/reports/status-summary?take=250000' },
  checkout: { method: 'POST', path: '/api/incidents/checkout?mode=success' },
};

export default function () {
  const selected = targets[target] || targets.search;
  const response = selected.method === 'POST'
    ? http.post(`${baseUrl}${selected.path}`)
    : http.get(`${baseUrl}${selected.path}`);

  check(response, {
    'status is successful': (result) => result.status >= 200 && result.status < 300,
  });
}

