import axios from 'axios';
import SERVER_URL from './config';


const api = axios.create({
    baseURL: `${SERVER_URL}/Units`,
    headers: {
        'Content-Type': 'application/json'
    }
});


export default class MeasureUnitHttpService{

    static async getAll(){
        try{
            const response = await api.get("/all");
            return response.data;
        }catch(error){
            throw error;
        }
    }
    static async getAllNamesWithId(){
        try{
            const response = await api.get("/all");
            return response.data;
        } catch(error) {
            throw error;
        }
    }

    static async getActive() {
        try {
            const response = await api.get('/active');
            return response.data;
        } catch (error) {
            console.error('API Error:', error);
            throw error;
        }
    }
    static async getArchive(){
        try{
            const response = await api.get('/archive');
            return response.data;
        }
        catch(error){
            console.error('API Error:', error);
            throw error;
        }
    }
    static async create(name) {
        try {
            const unit = { name: name };
            const response = await api.post("/create", unit, {
                headers: {
                    'Content-Type': 'application/json',
                    'Accept': 'application/json'
                },
                validateStatus: function (status) {
                    return status < 500;
                }
            });
            if (response.status === 200) {
                return {
                    status: 200,
                    data: response.data,
                    message: 'Успешно создано'
                };
            } else {
                const errorMessage = response.data?.message 
                    || response.data?.title
                    || response.data?.errors?.Name?.[0]
                    || response.data
                    || response.statusText;
                
                return {
                    status: response.status,
                    message: typeof errorMessage === 'string' 
                        ? errorMessage 
                        : JSON.stringify(errorMessage),
                    details: response.data
                };
            }
        } catch (error) {
            let errorMessage = 'Ошибка сервера';
            if (error.response) {
                errorMessage = error.response.data?.message 
                    || error.response.data?.title
                    || error.response.data
                    || error.message;
            } else if (error.request) {
                errorMessage = 'Нет ответа от сервера';
            }
    
            return {
                status: error.response?.status || 500,
                message: typeof errorMessage === 'string' 
                    ? errorMessage 
                    : JSON.stringify(errorMessage),
                details: error.response?.data
            };
        }
    }
    static async getById(id){
        try{
            const response = await api.get("/unit", {params:{id}});
            return response.data;
        }
        catch(error)
        {
            throw error;
        }
    }
    static async edit(id, newName)
    {
        try{
            const unit = {id:id,name:newName};
            const response = await api.put("/update", unit);
            const message = response.data?.message 
            || response.data?.title
            || response.data?.errors?.Name?.[0]
            || response.data
            || response.statusText;
            return {status: response.statuse, message:message};
        }
        catch(error)
        {
            throw error;
        }
    }
    static async toggleUnitState(id, shouldArchive) {
        try {
            const endpoint = shouldArchive ? "/to-archive" : "/to-active";

            const response = await api.put(
                endpoint,
                String(id)
            );
            
            if (response.status === 200) {
                return {
                    success: true,
                    newState: shouldArchive ? 1 : 0
                };
            }
    
            const serverError = response.data?.message || 
                              response.data?.title || 
                              "Неизвестная ошибка сервера";
            throw new Error(serverError);
    
        } catch (error) {
            console.error(`Error in ${shouldArchive ? 'archiving' : 'activating'} unit:`, error);
            throw error;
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
            console.error('Delete error:', error);
            
            const serverMessage = error.response?.data?.message 
                || error.response?.data?.title
                || error.response?.data?.toString()
                || error.message;
                
            throw new Error(serverMessage);
        }
    }
}