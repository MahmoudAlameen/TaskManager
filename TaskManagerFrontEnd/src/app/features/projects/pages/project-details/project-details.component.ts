import { CommonModule } from '@angular/common';
import { Component, OnInit, AfterViewInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { Project } from '../../../../core/models/project';
import { TaskItem } from '../../../../core/models/task-item';
import { TaskStatus } from '../../../../core/models/task-status';

import { ProjectService } from '../../../../core/services/project.service';
import { TaskItemService } from '../../../../core/services/task-item.service';
import Swal from 'sweetalert2';

declare var bootstrap: any;
@Component({
  selector: 'app-project-details',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule
  ],  templateUrl: './project-details.component.html',
  styleUrl: './project-details.component.scss'
})
export class ProjectDetailsComponent {
  
  projectId!: string;

  project!: Project;

  tasks: TaskItem[] = [];

  isEditMode = false;

  modal: any;

  task: TaskItem = this.createEmptyTask();

  taskDueDate = '';

  statuses = [
    { value: TaskStatus.ToDo, text: 'To Do' },
    { value: TaskStatus.InProgress, text: 'In Progress' },
    { value: TaskStatus.Done, text: 'Done' }
  ];

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly projectService: ProjectService,
    private readonly taskItemService: TaskItemService
  ) {
  }

  ngOnInit(): void {

    this.projectId = String(this.route.snapshot.paramMap.get('id'));

    this.loadProject();

    this.loadTasks();

  }

  ngAfterViewInit(): void {

    const element = document.getElementById('taskModal');

    if (element) {
      this.modal = new bootstrap.Modal(element);
    }

  }

  //#region Load Data

  loadProject(): void {

    this.projectService
      .getById(this.projectId)
      .subscribe({

        next: (response) => {

          this.project = response;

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

  loadTasks(): void {

    this.taskItemService
      .getByProject(this.projectId)
      .subscribe({

        next: (response) => {

          this.tasks = response;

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

  //#region Modal

  openAddModal(): void {

    this.isEditMode = false;

    this.task = this.createEmptyTask();

    this.task.projectId = this.projectId;

    this.taskDueDate = '';

    this.showModal();

  }

  openEditModal(task: TaskItem): void {

    this.isEditMode = true;

    this.task = {
      ...task
    };

    this.taskDueDate = this.formatDate(task.dueDate);

    this.showModal();

  }

  showModal(): void {

    if (this.modal) {
      this.modal.show();
    }

  }

  closeModal(): void {

    this.task = this.createEmptyTask();

    this.taskDueDate = '';

    if (this.modal) {
      this.modal.hide();
    }

  }

  //#endregion

  //#region Save

  saveTask(): void {

    this.task.projectId = this.projectId;

    this.task.dueDate = new Date(this.taskDueDate);

    if (this.isEditMode) {

      this.updateTask();

    }
    else {

      this.createTask();

    }

  }

  private createTask(): void {

    this.taskItemService
      .create(this.task)
      .subscribe({

        next: () => {

          this.loadTasks();

          this.closeModal();

          Swal.fire({
              icon: 'success',
              title: 'Task created successfully.',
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

  private updateTask(): void {

    this.taskItemService
      .update(this.task.id, this.task)
      .subscribe({

        next: () => {

          this.loadTasks();

          this.closeModal();
          Swal.fire({
              icon: 'success',
              title: 'Task updated successfully.',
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

  async deleteTask(id: string): Promise<void> {

const result = await Swal.fire({
    title: 'Delete Task?',
    text: 'This action cannot be undone.',
    icon: 'warning',
    showCancelButton: true,
    confirmButtonColor: '#dc3545',
    confirmButtonText: 'Delete'
});

if (!result.isConfirmed)
    return;

    this.taskItemService
      .delete(id)
      .subscribe({

        next: () => {

          this.loadTasks();
          Swal.fire({
              icon: 'success',
              title: 'Task deleted successfully.',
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

  //#region Status

  changeStatus(task: TaskItem): void {

    this.taskItemService
      .update(task.id, task)
      .subscribe({

        next: () => {

          Swal.fire({
              icon: 'success',
              title: 'Status updated.',
              timer: 1000,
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

  //#region Navigation

  back(): void {

    this.router.navigate(['/projects']);

  }

  //#endregion

  //#region Helpers

  private createEmptyTask(): TaskItem {

    return {

      id: '',

      title: '',

      description: '',

      status: TaskStatus.ToDo,

      dueDate: new Date(),

      projectId: this.projectId

    };

  }

  private formatDate(date: Date | string): string {

    if (!date)
      return '';

    return new Date(date)
      .toISOString()
      .split('T')[0];

  }

  //#endregion

}
