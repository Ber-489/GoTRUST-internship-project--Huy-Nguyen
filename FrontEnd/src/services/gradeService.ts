import { http } from '@/shared/api/http';

export type GradeLevel = {
  id: string;
  schoolId: string;
  name: string;
  description?: string | null;
  status: string;
  academicYearId?: string | null;
};

export type PagedGrades = {
  items: GradeLevel[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
};

export const gradeService = {
  async getGrades(params?: {
    q?: string;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
    academicYearId?: string;
    schoolId?: string;
    branchId?: string;
  }): Promise<PagedGrades> {
    const res = await http.get('/grades', {
      params: {
        search: params?.q,
        status: params?.status,
        pageNumber: params?.pageNumber,
        pageSize: params?.pageSize,
        academicYearId: params?.academicYearId,
        schoolId: params?.schoolId,
        branchId: params?.branchId,
      },
    });
    return res.data;
  },

  async createGrade(body: Partial<GradeLevel> & { academicYearId: string; schoolId?: string; branchId: string }): Promise<GradeLevel> {
    const res = await http.post('/grades', body);
    return res.data;
  },

  async updateGrade(
    id: string,
    body: Partial<GradeLevel> & { academicYearId: string; schoolId?: string; branchId: string },
  ): Promise<GradeLevel> {
    const res = await http.put(`/grades/${id}`, body);
    return res.data;
  },

  async deleteGrade(id: string): Promise<void> {
    await http.delete(`/grades/${id}`);
  },
};
