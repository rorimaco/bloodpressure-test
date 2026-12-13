import { check, sleep } from 'k6'; 
import http from 'k6/http';

const baseURL = __ENV.BASE_URL || 'http://localhost:8080';

export const options = {
    stages: [
        { duration: '10s', target: 50 },
        { duration: '20s', target: 10 },
        { duration: '10s', target: 0 }
    ],

    thresholds: {
        http_req_duration: ['p(95)<1000'],
        http_req_failed: ['rate<0.01'],
        checks: ['rate>0.99']
    }
};

export default function () {
    const response = http.get(baseURL);
    check(response, {
        'is status 200': (r) => r.status === 200,
        'Systolic input field is present': (r) => r.body.includes('id="BP_Systolic"'), 
        'Diastolic input field is present': (r) => r.body.includes('id="BP_Diastolic"'), 
    });
    sleep(1);
}
