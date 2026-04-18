import { http } from '@/shared/api/http';

export type Student = {
  id: string;
  studentCode: string;
  fullName: string;
  dateOfBirth: string;
  gender: string;
  studentType?: string | null;
  email?: string | null;
  phoneNumber?: string | null;
  address?: string | null;
  parentName?: string | null;
  parentPhone?: string | null;
  classId?: string | null;
  classRoomId?: string | null;
  className?: string | null;
  status: string;
};

export type StudentListParams = {
  q?: string;
  status?: string;
  className?: string;
  academicYearId?: string;
  branchId?: string;
  page?: number;
  pageSize?: number;
};

export type CreateStudentPayload = {
  studentCode: string;
  fullName: string;
  email?: string | null;
  phoneNumber?: string | null;
  gender: string;
  dateOfBirth: string;
  classId: string;
  studentType?: string;
  address?: string | null;
  parentName?: string | null;
  parentPhone?: string | null;
  status?: string;
};

export type PagedStudents = {
  items: Student[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
};

export const studentService = {
  async getStudents(params?: StudentListParams): Promise<PagedStudents> {
    const res = await http.get('/students', {
      params: {
        search: params?.q,
        status: params?.status,
        className: params?.className,
        academicYearId: params?.academicYearId,
        branchId: params?.branchId,
        page: params?.page,
        pageSize: params?.pageSize,
      },
    });
    return res.data;
  },

  async createStudent(body: CreateStudentPayload): Promise<{ id: string }> {
    const res = await http.post('/students', body);
    return res.data;
  },

  async getStudentById(id: string): Promise<Student> {
    const res = await http.get(`/students/${id}`);
    return res.data;
  },

  async updateStudent(
    id: string,
    body: Partial<Student> & {
      classId?: string;
      studentCode?: string;
      dateOfBirth?: string;
      studentType?: string;
      address?: string | null;
      parentName?: string | null;
      parentPhone?: string | null;
    },
  ): Promise<void> {
    await http.put(`/students/${id}`, body);
  },

  async deleteStudent(id: string): Promise<void> {
    await http.delete(`/students/${id}`);
  },

  async importFromExcel(file: File, academicYearId?: string | null, branchId?: string | null): Promise<{ imported: number; message: string }> {
    const form = new FormData();
    form.append('file', file);
    if (academicYearId) {
      form.append('academicYearId', academicYearId);
    }
    if (branchId) {
      form.append('branchId', branchId);
    }
    const res = await http.post('/students/import', form, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
    return res.data;
  },
};
