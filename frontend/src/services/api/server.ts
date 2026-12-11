import axios from 'axios';
import { getApiBaseUrl } from '../../helpers/config/apiConfig';

const server = axios.create({
    baseURL: getApiBaseUrl(),
    timeout: 10000,
});

export default server;
