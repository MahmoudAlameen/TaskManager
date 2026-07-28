import { Routes } from '@angular/router';

import { ProjectListComponent } from './features/projects/pages/project-list/project-list.component';
import { ProjectDetailsComponent } from './features/projects/pages/project-details/project-details.component';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'projects',
    pathMatch: 'full'
  },

  {
    path: 'projects',
    component: ProjectListComponent
  },

  {
    path: 'projects/:id',
    component: ProjectDetailsComponent
  },

  {
    path: '**',
    redirectTo: 'projects'
  }

];