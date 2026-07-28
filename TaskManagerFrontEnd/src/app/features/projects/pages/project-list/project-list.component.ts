import { AfterViewInit, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { ProjectService } from '../../../../core/services/project.service';
import { Project } from '../../../../core/models/project';
import Swal from 'sweetalert2';

declare var bootstrap: any;

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [    
    CommonModule,
    FormsModule],
  templateUrl: './project-list.component.html',
  styleUrl: './project-list.component.scss'
})
export class ProjectListComponent implements OnInit, AfterViewInit {

 projects: Project[] = [];

  project: Project = this.createEmptyProject();

  isEditMode = false;

  modal: any;

  constructor(
    private readonly projectService: ProjectService,
    private readonly router: Router
  ) { }

  ngOnInit(): void {

    this.loadProjects();
  }

  ngAfterViewInit(): void {

    const element = document.getElementById('projectModal');

    this.modal = new bootstrap.Modal(element);

}

  //#region Load Projects

  loadProjects(): void {

    this.projectService
      .getAll()
      .subscribe({

        next: (response) => {

          this.projects = response;

        },

        error: (error) => {

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: error.error?.detail ?? 'Something went wrong.'
            });
        }

      });

  }

  //#endregion

  //#region Add Project

  openAddModal(): void {

    this.isEditMode = false;

    this.project = this.createEmptyProject();

    this.showModal();

  }

  //#endregion

  //#region Edit Project

  openEditModal(project: Project): void {

    this.isEditMode = true;

    this.project = {
      ...project
    };

    this.showModal();

  }

  //#endregion

  //#region Save

  saveProject(): void {

    if (this.isEditMode) {

      this.updateProject();

    }
    else {

      this.createProject();

    }

  }

  //#endregion

  //#region Create

  private createProject(): void {

    this.projectService
      .create(this.project)
      .subscribe({

        next: () => {

          this.loadProjects();

          this.closeModal();

          Swal.fire({
              icon: 'success',
              title: 'Project created successfully.',
              timer: 1500,
              showConfirmButton: false
          });

        },

        error: (error) => {

            Swal.fire({
                icon: 'error',
                title: 'Error',
                text: error.error?.detail ?? 'Something went wrong.'
            });
        }

      });

  }

  //#endregion

  //#region Update

  private updateProject(): void {

    this.projectService
      .update(this.project.id, this.project)
      .subscribe({

        next: () => {

          this.loadProjects();

          this.closeModal();
          Swal.fire({
              icon: 'success',
              title: 'Project updated successfully.',
              timer: 1500,
              showConfirmButton: false
            });

        },

        error: (error) => {

           Swal.fire({
               icon: 'error',
               title: 'Error',
               text: error.error?.detail ?? 'Something went wrong.'
           });
        }

      });

  }

  //#endregion

  //#region Delete

  deleteProject(id: string): void {

    const confirmed = confirm('Are you sure you want to delete this project?');

    if (!confirmed)
      return;

    this.projectService
      .delete(id)
      .subscribe({

        next: () => {

          this.loadProjects();
          Swal.fire({
              icon: 'success',
               title: 'Project deleted successfully.',
               timer: 1500,
               showConfirmButton: false
             });
        },

        error: (error) => {

           Swal.fire({
               icon: 'error',
               title: 'Error',
               text: error.error?.detail ?? 'Something went wrong.'
           });
        }

      });

  }

  //#endregion

  //#region Details

  openProject(projectId: string): void {

    this.router.navigate(['/projects', projectId]);

  }

  //#endregion

  //#region Modal

private showModal(): void {

    this.modal.show();

}

 closeModal(): void {

    this.project = this.createEmptyProject();

    if (this.modal) {

        this.modal.hide();

    }

}

  //#endregion

  //#region Helpers

  private createEmptyProject(): Project {

    return {

      id: '',

      name: '',

      description: '',

      createdAt: new Date()

    };

  }

  //#endregion
}
