import { http } from '@/shared/api/http';

export type School = {
  id: string;
  name: string;
  code: string;
  schoolType: string;
  level: string;
  address: string;
  phoneNumber: string;
  email: string;
  taxCode: string;
  website: string;
  principalName: string;
  studentCount: number;
  teacherCount: number;
  classCount: number;
};

export type Branch = {
  id: string;
  schoolId: string;
  name: string;
  code: string;
  branchType: string;
  level: string;
  address: string;
  phoneNumber: string;
  email: string;
  taxCode: string;
  studentCount: number;
  teacherCount: number;
  classCount: number;
};

export const schoolService = {
  async getSchoolInfo(params?: { schoolId?: string | null; academicYearId?: string | null }): Promise<{ school: School; branches: Branch[] }> {
    const res = await http.get('/school', {
      params: {
        schoolId: params?.schoolId,
        academicYearId: params?.academicYearId,
      },
    });
    return res.data;
  },

  async updateSchoolInfo(patch: Partial<School>): Promise<School> {
    const res = await http.put('/school', patch);
    return res.data;
  },

  async addBranch(body: Partial<Branch>): Promise<Branch> {
    const res = await http.post('/school/branches', body);
    return res.data;
  },

  async updateBranch(id: string, body: Partial<Branch>): Promise<Branch> {
    const res = await http.put(`/school/branches/${id}`, body);
    return res.data;
  },

  async deleteBranch(id: string): Promise<void> {
    await http.delete(`/school/branches/${id}`);
  },
};
