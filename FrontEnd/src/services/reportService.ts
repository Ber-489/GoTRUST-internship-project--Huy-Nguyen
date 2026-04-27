import { http } from '@/shared/api/http';

export type ReportItem = {
  id: string;
  name: string;
};

export type ReportFilterOption = {
  id: string;
  name: string;
};

export type StudentReportFilterOptions = {
  grades: ReportFilterOption[];
  classes: ReportFilterOption[];
  statuses: ReportFilterOption[];
};

export const reportService = {
  async getReports(): Promise<ReportItem[]> {
    const res = await http.get('/reports');
    return res.data;
  },

  async getStudentFilterOptions(params: {
    branchId?: string;
    academicYearId?: string;
    gradeId?: string;
    classId?: string;
  }): Promise<StudentReportFilterOptions> {
    const res = await http.get('/reports/student-filters', {
      params: {
        branchId: params.branchId,
        academicYearId: params.academicYearId,
        gradeId: params.gradeId,
        classId: params.classId,
      },
    });
    return res.data;
  },

  async exportReport(reportId: string, format: 'pdf' | 'excel' | 'word'): Promise<{ message: string }> {
    const res = await http.post('/reports/export', { reportId, format });
    return res.data;
  },
};
