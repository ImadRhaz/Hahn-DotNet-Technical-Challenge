
import axios from 'axios';
import { Task } from '../types/Task';

const API_BASE_URL = 'http://localhost:8080/api';
export const getTasks = async (): Promise<Task[]> => {
    const response = await axios.get(`${API_BASE_URL}/Tasks`);
    return response.data;
};

export const createTask = async (title: string): Promise<string> => {
    const response = await axios.post(`${API_BASE_URL}/Tasks`, { title });
    return response.data;
};

export const markTaskAsCompleted = async (id: string): Promise<void> => {
    await axios.put(`${API_BASE_URL}/Tasks/${id}/complete`);
};

export const deleteTask = async (id: string): Promise<void> => {
    await axios.delete(`${API_BASE_URL}/Tasks/${id}`);
};