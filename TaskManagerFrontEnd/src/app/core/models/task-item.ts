import { TaskStatus } from "./task-status";

export interface TaskItem{
    id:string;
    title:string;
    description:string;
    status:TaskStatus;
    dueDate:Date;
    projectId:string;
}