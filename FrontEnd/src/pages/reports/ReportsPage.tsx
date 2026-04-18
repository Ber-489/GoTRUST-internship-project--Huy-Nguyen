import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { reportService } from '@/services/reportService';
import { Card, CardContent, CardHeader } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import {
  FileText,
  Search,
  Settings,
  Users,
  GraduationCap,
  DollarSign,
  ChevronDown,
  ChevronUp,
} from 'lucide-react';
import axios from 'axios';

/**
 * Reports screen:
 * - Left: report categories
 * - Right: report filters and preview placeholder
 */
export function ReportsPage() {
  const [q, setQ] = useState('');
  const [activeReportId] = useState('student-list');
  const [academicYear, setAcademicYear] = useState('2025-2026');
  const [grade, setGrade] = useState('all');
  const [className, setClassName] = useState('all');
  const [learningStatus, setLearningStatus] = useState('all');
  const [expanded, setExpanded] = useState<string | null>('student');

  const { data, isLoading } = useQuery({
    queryKey: ['reports'],
    queryFn: () => reportService.getReports(),
    placeholderData: (prev) => prev,
  });

  const isInitialLoading = isLoading && !data;

  const exportPdf = async () => {
    try {
      const res = await axios.get('/api/reports', {
        params: {
          type: 'student-pdf',
          academicYearId: academicYear,
          gradeId: grade,
          classId: className,
        },
        responseType: 'blob',
      });

      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', 'student-report.pdf');
      document.body.appendChild(link);
      link.click();
    } catch (err) {
      console.error('Export PDF error:', err);
    }
  };

  if (isInitialLoading) return <div>Đang tải...</div>;

  return (
    <div className="space-y-0">
      <Card className="border bg-white shadow-sm rounded-none border-b">
        <CardContent className="space-y-1 px-4 pt-4 pb-3">
        <h2 className="text-2xl font-bold">Báo cáo thống kê</h2>
        <p className="text-sm text-muted-foreground">Xem và quản lý các báo cáo hệ thống</p>
        </CardContent>
      </Card>

      <div className="grid grid-cols-1 gap-0 xl:grid-cols-[200px_minmax(0,1fr)]">
        <Card className="border-x border-b bg-white xl:sticky xl:top-4 min-h-screen rounded-none">
          <CardHeader className="pt-3 pb-2 space-y-3">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                value={q}
                onChange={(e) => setQ(e.target.value)}
                placeholder="Tìm kiếm báo cáo..."
                className="h-9 bg-white pl-9"
              />
            </div>
            <div className="-mx-4 border-t" />
          </CardHeader>
          <CardContent className="space-y-3">
            <div className="space-y-1 text-sm">

              {/* Báo cáo hệ thống */}
              <div className="flex items-center justify-between px-2 py-1.5 text-gray-700">
                <div className="flex items-center gap-2">
                  <Settings className="h-4 w-4" />
                  <span>Báo cáo hệ thống</span>
                  <span className="text-gray-400">(0)</span>
                </div>
              </div>

              {/* Báo cáo học sinh */}
              <div
                className="flex cursor-pointer items-center justify-between px-2 py-1.5 text-gray-700 hover:bg-gray-50"
                onClick={() => setExpanded(expanded === 'student' ? null : 'student')}
              >
                <div className="flex items-center gap-2">
                  <Users className="h-4 w-4" />
                  <span>Báo cáo học sinh</span>
                  <span className="text-gray-400">(1)</span>
                </div>
                {expanded === 'student' ? (
                  <ChevronUp className="h-4 w-4 text-gray-400" />
                ) : (
                  <ChevronDown className="h-4 w-4 text-gray-400" />
                )}
              </div>

              {expanded === 'student' && (
                <div className="ml-6 space-y-1">
                  <div
                    className={[
                      'flex cursor-pointer items-center gap-2 rounded-md px-2 py-1.5',
                      activeReportId === 'student-list'
                        ? 'bg-red-50 text-black border border-red-200'
                        : 'text-gray-700 hover:bg-gray-50',
                    ].join(' ')}
                  >
                    <FileText className="h-4 w-4 text-gray-400" />
                    <span>DANH SÁCH HỌC SINH</span>
                  </div>
                </div>
              )}

              {/* Báo cáo học tập */}
              <div
                className="flex cursor-pointer items-center justify-between px-2 py-1.5 text-gray-700 hover:bg-gray-50"
                onClick={() => setExpanded(expanded === 'learning' ? null : 'learning')}
              >
                <div className="flex items-center gap-2">
                  <GraduationCap className="h-4 w-4" />
                  <span>Báo cáo học tập</span>
                  <span className="text-gray-400">(1)</span>
                </div>
                {expanded === 'learning' ? (
                  <ChevronUp className="h-4 w-4 text-gray-400" />
                ) : (
                  <ChevronDown className="h-4 w-4 text-gray-400" />
                )}
              </div>

              {/* Báo cáo tài chính */}
              <div
                className="flex cursor-pointer items-center justify-between px-2 py-1.5 text-gray-700 hover:bg-gray-50"
                onClick={() => setExpanded(expanded === 'finance' ? null : 'finance')}
              >
                <div className="flex items-center gap-2">
                  <DollarSign className="h-4 w-4" />
                  <span>Báo cáo tài chính</span>
                  <span className="text-gray-400">(4)</span>
                </div>
                {expanded === 'finance' ? (
                  <ChevronUp className="h-4 w-4 text-gray-400" />
                ) : (
                  <ChevronDown className="h-4 w-4 text-gray-400" />
                )}
              </div>

            </div>
          </CardContent>
        </Card>

        <div className="min-w-0 space-y-4 bg-muted/40 p-3 md:p-4">
          <div className="px-1">
            <h2 className="text-xl font-bold">DANH SÁCH HỌC SINH</h2>
          </div>
          <Card className="border bg-white shadow-sm">
            <CardHeader className="space-y-4">
              {/* Header */}
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <span className="text-sm font-semibold text-black">Bộ lọc điều kiện</span>
                  <span className="text-sm text-gray-400">(DANH SÁCH HỌC SINH)</span>
                </div>
                <button
                  onClick={exportPdf}
                  className="rounded-md bg-black px-3 py-1.5 text-xs text-white hover:opacity-90"
                >
                  Xuất PDF
                </button>
              </div>

              {/* Filters */}
              <div className="grid grid-cols-1 gap-3 md:grid-cols-4">

                {/* Niên khoá */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Niên khoá</div>
                  <Select value={academicYear} onValueChange={setAcademicYear}>
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Niên khoá" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="2025-2026">Năm 2025-2026</SelectItem>
                      <SelectItem value="2024-2025">Năm 2024-2025</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Khối */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Khối</div>
                  <Select value={grade} onValueChange={setGrade}>
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Khối" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Khối</SelectItem>
                      <SelectItem value="1">Khối 1</SelectItem>
                      <SelectItem value="2">Khối 2</SelectItem>
                      <SelectItem value="3">Khối 3</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Lớp */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Lớp</div>
                  <Select value={className} onValueChange={setClassName}>
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Lớp" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Lớp</SelectItem>
                      <SelectItem value="1a1">Lớp 1A1</SelectItem>
                      <SelectItem value="1a2">Lớp 1A2</SelectItem>
                      <SelectItem value="2a1">Lớp 2A1</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Tình trạng học */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Tình trạng học</div>
                  <Select value={learningStatus} onValueChange={setLearningStatus}>
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Tình trạng học" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Tình trạng học</SelectItem>
                      <SelectItem value="active">Đang học</SelectItem>
                      <SelectItem value="inactive">Đã nghỉ</SelectItem>
                      <SelectItem value="suspended">Tạm dừng</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

              </div>
            </CardHeader>
          </Card>

          <Card className="border bg-white shadow-sm">
            <CardContent className="p-4 md:p-6">
              <div className="mx-auto flex min-h-[420px] w-full max-w-4xl items-center justify-center rounded-md border-2 border-dashed bg-white p-6 text-center">
                <div className="space-y-2">
                  <div className="text-base font-semibold">Khu vực xem báo cáo (DevExpress)</div>
                  <p className="text-sm text-muted-foreground">
                    Tạm thời hiển thị placeholder. Sẽ tích hợp DevExpress Report Viewer sau khi hoàn tất build extension.
                  </p>
                  <p className="text-xs text-muted-foreground">
                    Bộ lọc hiện tại: {academicYear} / {grade} / {className} / {learningStatus}
                  </p>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
  );
}