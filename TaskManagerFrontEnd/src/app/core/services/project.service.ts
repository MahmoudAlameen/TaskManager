import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ApiEndpoints } from '../constants/api-endpoints';
import { Project } from '../models/project';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {

  constructor(private http: HttpClient ) { }

  getAll(){
   return this.http.get<Project[]>(ApiEndpoints.projects);
  }

getById(id:string){
   return this.http.get<Project>(`${ApiEndpoints.projects}/${id}`);
}

create(project:Project){

   return this.http.post<Project>(ApiEndpoints.projects,project);

}

update(id:string,project:Project){

   return this.http.put(`${ApiEndpoints.projects}/${id}`,project);

}

delete(id:string){

   return this.http.delete(`${ApiEndpoints.projects}/${id}`);

}
}
