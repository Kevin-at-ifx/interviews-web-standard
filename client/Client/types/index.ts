export interface Tag {
  id: string;
  name: string;
}

export interface Task {
  id: string;
  title: string;
  description?: string | null;
  tags?: Tag[];
}

export interface CreateTaskDto {
  title: string;
  description?: string | null;
}

export interface CreateTagDto {
  name: string;
}
