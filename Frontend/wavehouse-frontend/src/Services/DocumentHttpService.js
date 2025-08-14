import axios from 'axios';
import SERVER_URL from './config';


const api = axios.create({
    baseURL: `${SERVER_URL}/Documents`,
    headers: {
        'Content-Type': 'application/json'
    }
});

export default class DocumentHttpService {
    static async getAll() {
        try {
            const response = await api.get("/all");
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    static async getById(id) {
        try {
            const response = await api.get("/document", { params: { id: id } });
            return response.data;
        } catch (error) {
            throw error;
        }
    }
    static async create(documentData) {
        try {
            const response = await api.post("/create", documentData);
            return response.data;
        } catch (error) {
            console.error('API Error:', error);


            const serverMessage = error.response?.data?.message
                || error.response?.data?.title
                || error.response?.data?.errors?.Name?.[0]
                || error.response?.data?.toString()
                || error.message;

            throw new Error(serverMessage);
        }
    }
    static async delete(id) {
        try {
            const response = await api.delete("/delete", {
                data: `"${String(id)}"`,
                headers: {
                    'Content-Type': 'application/json'
                }
            });
            return {
                success: true,
                message: response.data?.message || 'Удаление выполнено успешно'
            };
        } catch (error) {
            throw error;
        }
    }
    static async edit(documentData) {
        try {
            const response = await api.put("/edit", documentData);
            return response.data;
        } catch (error) {
            console.error('API Error:', error);

            const serverMessage = error.response?.data?.message
                || error.response?.data?.title
                || error.response?.data?.errors?.Name?.[0]
                || error.response?.data?.toString()
                || error.message;

            throw new Error(serverMessage);
        }
    }
    static async filter(documents, resources, measureUnits, start, end) {
        try {
          const request = {
            documents: documents || [],
            resources: resources || [],
            measureUnits: measureUnits || [],
            start: start,
            end: end
          };          
          const response = await api.post("/filter", request, {
            headers: { 'Content-Type': 'application/json' }
          });
      
          return response.data;
        } catch (error) {
          console.error("Ошибка фильтрации:", error.message);
          throw error;
        }
      }
}