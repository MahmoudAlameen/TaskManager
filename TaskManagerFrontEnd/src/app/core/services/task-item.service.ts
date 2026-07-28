import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TaskItem } from '../models/task-item';
import { ApiEndpoints } from '../constants/api-endpoints';
import { TaskStatus } from '../models/task-status';

@Injectable({
  providedIn: 'root'
})
export class TaskItemService {

  constructor(private http: HttpClient) { }

  getAll(){

   return this.http.get<TaskItem[]>(ApiEndpoints.taskItems);

}

getByProject(projectId:string){

   return this.http.get<TaskItem[]>(
      `${ApiEndpoints.projects}/${projectId}/tasks`
   );

}

getByStatus(status:TaskStatus){

   return this.http.get<TaskItem[]>(
      `${ApiEndpoints.taskItems}/status/${status}`
   );

}

create(task:TaskItem){

   return this.http.post<TaskItem>(
      ApiEndpoints.taskItems,
      task
   );

}

update(id:string,task:TaskItem){

   return this.http.put(
      `${ApiEndpoints.taskItems}/${id}`,
      task
   );

}

delete(id:string){

   return this.http.delete(
      `${ApiEndpoints.taskItems}/${id}`
   );

}
}
