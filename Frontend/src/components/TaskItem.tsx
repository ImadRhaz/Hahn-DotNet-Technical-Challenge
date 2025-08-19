
import React from 'react';
import { Task } from '../types/Task';

interface TaskItemProps {
    task: Task;
    onToggleComplete: (id: string) => void;
    onDelete: (id: string) => void;
}

export const TaskItem: React.FC<TaskItemProps> = ({ task, onToggleComplete, onDelete }) => {
    return (
<div className={`task-item ${task.isCompleted ? 'task-item-completed' : ''}`}>
                <span>{task.title}</span>
            <div>
                <button onClick={() => onToggleComplete(task.id)}>Done</button>
                <button onClick={() => onDelete(task.id)}>Delete</button>
            </div>
        </div>
    );
};