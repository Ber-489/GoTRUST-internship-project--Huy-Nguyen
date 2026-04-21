import { http } from '@/shared/api/http';

export type AcademicYear = {
  id: string;
  schoolId: string;
  branchId?: string;
  name: string;
  description?: string | null;
  startDate: string; // yyyy-mm-dd
  endDate: string; // yyyy-mm-dd
  isCurrent: boolean;
};

export const academicYearService = {
  async getAcademicYears(params?: { q?: string; schoolId?: string; branchId?: string }): Promise<AcademicYear[]> {
    const res = await http.get('/academic-years', {
      params: {
        q: params?.q,
        schoolId: params?.schoolId,
        branchId: params?.branchId,
      },
    });
    return res.data;
  },

  async createAcademicYear(
    body: Partial<AcademicYear> & { schoolId?: string; branchId: string },
  ): Promise<AcademicYear> {
    const res = await http.post('/academic-years', body);
    return res.data;
  },

  async updateAcademicYear(
    id: string,
    body: Partial<AcademicYear> & { schoolId?: string; branchId: string },
  ): Promise<AcademicYear> {
    const res = await http.put(`/academic-years/${id}`, body);
    return res.data;
  },

  async deleteAcademicYear(id: string): Promise<void> {
    await http.delete(`/academic-years/${id}`);
  },
};
