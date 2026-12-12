import axios, { AxiosError, AxiosRequestConfig, AxiosResponse } from 'axios';
import { getApiBaseUrl } from '../../helpers/config/apiConfig';
import ResponseInterface, { ErrorResponseInterface } from '../../interface/response.interface';

export interface ExtendedErrorResponse extends ErrorResponseInterface {
    isNetworkError?: boolean;
}

// ## handle http request response
export const responseBody = (response: AxiosResponse) => {
    return response.data;
};

// ## handle http request error
export const errorResponseBody = (error: AxiosError): ExtendedErrorResponse => {
    if (error.response) {
        const data = error.response.data as Partial<ErrorResponseInterface> & { detail?: string; title?: string };
        const statusCode = data?.code ?? error.response.status;
        if (statusCode === 401) {
            window.userLogOut?.();
        }
        return {
            code: statusCode,
            status: false,
            message: data?.message || data?.detail || data?.title || `Request failed with status ${error.response.status}`,
            isNetworkError: false,
        };
    }

    return {
        code: 0,
        status: false,
        message: 'Cannot connect to the server. Please check if the backend is running on the configured URL.',
        isNetworkError: true,
    };
};

const axiosInstance = axios.create({
    baseURL: getApiBaseUrl(),
    timeout: 15000,
});

const httpRequest = {
    get: <T>(url = '', params = {}) =>
        axiosInstance.get<ResponseInterface<T>>(url, { params }).then(responseBody).catch(errorResponseBody),

    post: <T>(url = '', body = {}, config: AxiosRequestConfig = {}) =>
        axiosInstance.post<ResponseInterface<T>>(url, body, config).then(responseBody).catch(errorResponseBody),

    put: <T>(url = '', body = {}, config: AxiosRequestConfig = {}) =>
        axiosInstance.put<ResponseInterface<T>>(url, body, config).then(responseBody).catch(errorResponseBody),

    patch: <T>(url = '', body = {}, config: AxiosRequestConfig = {}) =>
        axiosInstance.patch<ResponseInterface<T>>(url, body, config).then(responseBody).catch(errorResponseBody),

    delete: <T>(url = '', params = {}, body = {}) =>
        axiosInstance
            .delete<ResponseInterface<T>>(url, {
                data: body,
                params,
            })
            .then(responseBody)
            .catch(errorResponseBody),
};

export default httpRequest;
