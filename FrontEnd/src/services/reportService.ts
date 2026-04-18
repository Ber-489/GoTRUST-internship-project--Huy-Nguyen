import { http } from '@/shared/api/http';

export type ReportItem = {
  id: string;
  name: string;
};

export const reportService = {
  async getReports(): Promise<ReportItem[]> {
    const res = await http.get('/reports');
    return res.data;
  },

  async exportReport(reportId: string, format: 'pdf' | 'excel' | 'word'): Promise<{ message: string }> {
    const res = await http.post('/reports/export', { reportId, format });
    return res.data;
  },
};

