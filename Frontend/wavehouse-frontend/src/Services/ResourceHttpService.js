import axios from 'axios';
import SERVER_URL from './config';

const api = axios.create({
    baseURL: `${SERVER_URL}/Resources`,
    headers: {
        'Content-Type': 'application/json'
    }
});

export default class ResourceHttpService {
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
    static async getById(id){
        try{
            const response = await api.get("/resource",{params:{id}});
            return response.data;
        }catch(error){
            throw error;
        }
    }
    static async toggleArchive(id, action) {
        try{
            const response = await api.put(`/${action}`, String(id));
            return response.data;
        } catch(error){
            throw error;
        }
    }
    static async create(name, unitId){
        try{
            const resource = {name: name, measureUnitId:unitId};
            const response = await api.post(`/create`, resource);
            const message = response.data?.message 
            || response.data?.title
            || response.data?.errors?.Name?.[0]
            || response.data
            || response.statusText;
            return {status: response.statuse, message:message};
        } catch(error){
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
    static async edit(id, newName, newUnitId)
    {
        try{
            const resource = {id:id,name:newName, measureUnitId: newUnitId};
            const response = await api.put("/update", resource);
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
    static async getResourcesWithPossibleUnits(){
        try{
            const response = await api.get("/resource-unit");
            return response.data;
        }
        catch(error)
        {
            throw error;
        }
    }

    static async filterByMeasureUnits(measureUnits)
    {
        const request = measureUnits;
        const response = await api.post("/filter", request);
        return response.data;
    } catch(error){
        throw error;
    }
}