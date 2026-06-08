
export interface TaskDto {
  id: number
  title: string
  description: string | null
  dueDateUtc: string | null
  isComplete: boolean
  createdAtUtc: string
  updatedAtUtc: string
}

export interface CreateTaskRequest {
  title: string
  description?: string | null
  dueDateUtc?: string | null
}


export interface UpdateTaskRequest {
  title: string
  description: string | null
  dueDateUtc: string | null
  isComplete: boolean
}
