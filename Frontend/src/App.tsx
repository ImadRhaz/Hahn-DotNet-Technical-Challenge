// src/App.tsx

import React, { useState, useEffect } from 'react';
import { Task } from './types/Task';
import * as taskApi from './services/taskApi';
import { AddTaskForm } from './components/AddTaskForm';
import { TaskItem } from './components/TaskItem';
import { Footer } from './components/Footer'; // N'oubliez pas l'import
import './App.css';

function App() {
    const [tasks, setTasks] = useState<Task[]>([]);

    // Fonction pour charger les tâches depuis l'API
    const fetchTasks = async () => {
        try {
            const tasksFromApi = await taskApi.getTasks();
            setTasks(tasksFromApi);
        } catch (error) {
            console.error("Failed to fetch tasks:", error);
            // Optionnel : afficher un message d'erreur à l'utilisateur
        }
    };

    // useEffect est utilisé pour exécuter une action au chargement du composant
    useEffect(() => {
        fetchTasks();
    }, []); // Le tableau vide [] signifie que cela ne s'exécute qu'une seule fois

    const handleAddTask = async (title: string) => {
        try {
            await taskApi.createTask(title);
            fetchTasks(); // Recharge la liste pour voir la nouvelle tâche
        } catch (error) {
            console.error("Failed to add task:", error);
        }
    };

    const handleToggleComplete = async (id: string) => {
        try {
            await taskApi.markTaskAsCompleted(id);
            // Met à jour l'état local pour une réactivité instantanée
            setTasks(tasks.map(task => 
                task.id === id ? { ...task, isCompleted: true } : task
            ));
        } catch (error) {
            console.error("Failed to mark task as complete:", error);
        }
    };

    const handleDeleteTask = async (id: string) => {
        try {
            await taskApi.deleteTask(id);
            // Met à jour l'état local
            setTasks(tasks.filter(task => task.id !== id));
        } catch (error) {
            console.error("Failed to delete task:", error);
        }
    };

    return (
        <div className="App">
            <header>
                <h1>Task Manager</h1>
            </header>
            <main>
                <AddTaskForm onAddTask={handleAddTask} />
                <div className="task-list">
                    {tasks.map(task => (
                        <TaskItem
                            key={task.id}
                            task={task}
                            onToggleComplete={handleToggleComplete}
                            onDelete={handleDeleteTask}
                        />
                    ))}
                </div>
            </main>
            {/* Le Footer est ajouté ici, à l'intérieur du conteneur principal */}
            <Footer />
        </div>
    );
}

export default App;