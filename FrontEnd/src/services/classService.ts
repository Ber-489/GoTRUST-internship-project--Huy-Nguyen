import { http } from '@/shared/api/http';

export type ClassRoom = {
  id: string;
  name: string;
  code: string;
  grade: number;
  branchId: string;
  branchName?: string | null;
  homeroomTeacherId?: string | null;
  homeroomTeacherName?: string | null;
  studentCount: number;
};

export type PagedClasses = {
  items: ClassRoom[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
};

export type BulkCreateClassesPayload = {
  academicYearId: string;
  gradeId: string;
  branchId: string;
  startLetter: string;
  endLetter: string;
  startNumber: number;
  endNumber: number;
};

export type BulkCreateClassesResult = {
  createdCount: number;
  classNames: string[];
};

export const classService = {
  async getClasses(params?: {
    q?: string;
    gradeId?: string;
    academicYearId?: string;
    branchId?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Promise<PagedClasses> {
    const res = await http.get('/classes', {
      params: {
        search: params?.q,
        gradeId: params?.gradeId,
        academicYearId: params?.academicYearId,
        branchId: params?.branchId,
        pageNumber: params?.pageNumber,
        pageSize: params?.pageSize,
      },
    });
    return res.data;
  },

  async createClass(body: {
    name: string;
    code: string;
    grade: number;
    branchId: string;
    homeroomTeacherId?: string | null;
  }): Promise<{ id: string }> {
    const res = await http.post('/classes', body);
    return res.data;
  },

  async createClassesBulk(body: BulkCreateClassesPayload): Promise<BulkCreateClassesResult> {
    const res = await http.post('/classes/bulk', body);
    return res.data;
  },

  async getClassById(id: string): Promise<ClassRoom> {
    const res = await http.get(`/classes/${id}`);
    return res.data;
  },

  async updateClass(
    id: string,
    body: {
      name: string;
      code: string;
      grade: number;
      branchId: string;
      homeroomTeacherId?: string | null;
    },
  ): Promise<boolean> {
    const res = await http.put(`/classes/${id}`, body);
    return res.data;
  },

  async deleteClass(id: string): Promise<void> {
    await http.delete(`/classes/${id}`);
  },

  async importFromCSV(file: File, branchId?: string, academicYearId?: string): Promise<{ imported: number; message: string }> {
    const form = new FormData();
    form.append('file', file);
    if (branchId) {
      form.append('branchId', branchId);
    }
    if (academicYearId) {
      form.append('academicYearId', academicYearId);
    }
    const res = await http.post('/classes/import-csv', form, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
    return res.data;
  },
};
