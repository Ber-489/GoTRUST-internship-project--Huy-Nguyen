import { http } from '@/shared/api/http';

export type Teacher = {
  id: string;
  teacherCode: string;
  fullName: string;
  email: string;
  phoneNumber?: string | null;
  schoolId: string;
  branchId: string;
  department?: string | null;
  status: string;
  academicYearId?: string | null;
};

export const teacherService = {
  async getTeachers(params?: { q?: string; academicYearId?: string; schoolId?: string; branchId?: string; status?: string; department?: string }): Promise<Teacher[]> {
    const res = await http.get('/teachers', {
      params: {
        q: params?.q,
        academicYearId: params?.academicYearId,
        schoolId: params?.schoolId,
        branchId: params?.branchId,
        status: params?.status,
        department: params?.department,
      },
    });
    return res.data;
  },

  async getTeacherById(id: string): Promise<Teacher> {
    const res = await http.get(`/teachers/${id}`);
    return res.data;
  },

  async createTeacher(body: Partial<Teacher> & { academicYearId: string; branchId: string }): Promise<Teacher> {
    const res = await http.post('/teachers', body);
    return res.data;
  },

  async updateTeacher(id: string, body: Partial<Teacher> & { academicYearId: string; branchId: string }): Promise<Teacher> {
    const res = await http.put(`/teachers/${id}`, body);
    return res.data;
  },

  async deleteTeacher(id: string): Promise<void> {
    await http.delete(`/teachers/${id}`);
  },
};
