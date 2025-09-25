var urlApi = "http://localhost:59515/api";
var urlPost = "http://localhost:59515/";
//var urlApi = "http://cjfwebapp01.cjf.gob.mx/GES/api";
//var urlPost = "http://cjfwebapp01.cjf.gob.mx/GES/";

const apiClient = axios.create({
    baseURL: urlApi,
    withCredentials: true,
    headers: {
        Accept: 'application/json',
        'Content-Type':'application/json'
    }
});


const apiClientPost = axios.create({
    baseURL: urlPost,
    withCredentials: true,
    headers: {
        'Content-Type': 'multipart/form-data'
    }
});