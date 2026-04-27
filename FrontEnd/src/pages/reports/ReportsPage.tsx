import { useMemo, useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { reportService } from '@/services/reportService';
import { academicYearService } from '@/services/academicYearService';
import { Card, CardContent, CardHeader } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { useAcademicYear } from '@/contexts/academic-year-context';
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
import { WebDocumentReportViewer } from '@/pages/reports/WebDocumentReportViewer';

/**
 * Reports screen:
 * - Left: report categories
 * - Right: report filters and preview placeholder
 */
export function ReportsPage() {
  const { selectedBranchId } = useBranchScope();
  const { selectedAcademicYearId } = useAcademicYear();
  const [q, setQ] = useState('');
  const [activeReportId] = useState('student-list');
  const [reportAcademicYearId, setReportAcademicYearId] = useState('');
  const [reportGradeId, setReportGradeId] = useState('all');
  const [reportClassId, setReportClassId] = useState('all');
  const [reportLearningStatus, setReportLearningStatus] = useState('all');
  const [expanded, setExpanded] = useState<string | null>('student');
  const branchFilterId = selectedBranchId || undefined;

  const { data: academicYears = [], isLoading: isAcademicYearsLoading } = useQuery({
    queryKey: ['report-academic-years', branchFilterId],
    queryFn: () => academicYearService.getAcademicYears({ branchId: branchFilterId }),
  });

  const academicYearId = useMemo(() => {
    if (academicYears.length === 0) {
      return '';
    }

    if (reportAcademicYearId && academicYears.some((item) => item.id === reportAcademicYearId)) {
      return reportAcademicYearId;
    }

    return (
      (selectedAcademicYearId && academicYears.some((item) => item.id === selectedAcademicYearId)
        ? selectedAcademicYearId
        : null)
      ?? academicYears.find((item) => item.isCurrent)?.id
      ?? academicYears[0]?.id
      ?? ''
    );
  }, [academicYears, reportAcademicYearId, selectedAcademicYearId]);

  const { data: filterOptions, isLoading: isFiltersLoading } = useQuery({
    queryKey: ['report-student-filters', branchFilterId, academicYearId, reportGradeId, reportClassId],
    queryFn: () =>
      reportService.getStudentFilterOptions({
        branchId: branchFilterId,
        academicYearId: academicYearId || undefined,
        gradeId: reportGradeId !== 'all' ? reportGradeId : undefined,
        classId: reportClassId !== 'all' ? reportClassId : undefined,
      }),
    enabled: Boolean(academicYearId),
  });

  const gradeId = filterOptions?.grades.some((item) => item.id === reportGradeId)
    ? reportGradeId
    : 'all';
  const classId = filterOptions?.classes.some((item) => item.id === reportClassId)
    ? reportClassId
    : 'all';
  const learningStatus = filterOptions?.statuses.some((item) => item.id === reportLearningStatus)
    ? reportLearningStatus
    : 'all';

  const reportUrl = useMemo(() => {
    const params = new URLSearchParams();
    if (branchFilterId) params.set('branchId', branchFilterId);
    if (academicYearId) params.set('academicYearId', academicYearId);
    if (gradeId !== 'all') params.set('gradeId', gradeId);
    if (classId !== 'all') params.set('classId', classId);
    if (learningStatus !== 'all') params.set('status', learningStatus);
    const query = params.toString();
    return query ? `StudentList?${query}` : 'StudentList';
  }, [branchFilterId, academicYearId, gradeId, classId, learningStatus]);

  const isInitialLoading = isAcademicYearsLoading || (Boolean(academicYearId) && isFiltersLoading);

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
              <div className="flex items-center">
                <div className="flex items-center gap-2">
                  <span className="text-sm font-semibold text-black">Bộ lọc điều kiện</span>
                  <span className="text-sm text-gray-400">(DANH SÁCH HỌC SINH)</span>
                </div>
              </div>

              {/* Filters */}
              <div className="grid grid-cols-1 gap-3 md:grid-cols-4">

                {/* Niên khoá */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Niên khoá</div>
                  <Select
                    value={academicYearId}
                    onValueChange={(value) => {
                      setReportAcademicYearId(value);
                      setReportGradeId('all');
                      setReportClassId('all');
                      setReportLearningStatus('all');
                    }}
                  >
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Niên khoá" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      {academicYears.map((item) => (
                        <SelectItem key={item.id} value={item.id}>
                          {item.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Khối */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Khối</div>
                  <Select
                    value={gradeId}
                    onValueChange={(value) => {
                      setReportGradeId(value);
                      setReportClassId('all');
                    }}
                    disabled={!academicYearId || !filterOptions?.grades.length}
                  >
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Khối" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Tất cả khối</SelectItem>
                      {filterOptions?.grades.map((item) => (
                        <SelectItem key={item.id} value={item.id}>
                          {item.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Lớp */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Lớp</div>
                  <Select
                    value={classId}
                    onValueChange={setReportClassId}
                    disabled={!academicYearId || !filterOptions?.classes.length}
                  >
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Lớp" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Tất cả lớp</SelectItem>
                      {filterOptions?.classes.map((item) => (
                        <SelectItem key={item.id} value={item.id}>
                          {item.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Tình trạng học */}
                <div className="min-w-0 space-y-1">
                  <div className="text-xs text-muted-foreground">Tình trạng học</div>
                  <Select
                    value={learningStatus}
                    onValueChange={setReportLearningStatus}
                    disabled={!academicYearId || !filterOptions?.statuses.length}
                  >
                    <SelectTrigger className="h-9 w-full bg-white">
                      <SelectValue placeholder="Tình trạng học" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="all">Tất cả tình trạng</SelectItem>
                      {filterOptions?.statuses.map((item) => (
                        <SelectItem key={item.id} value={item.id}>
                          {item.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

              </div>
            </CardHeader>
          </Card>

          <div className="rounded-md border bg-white shadow-sm">
            <WebDocumentReportViewer
              reportUrl={reportUrl}
              height={920}
              className="bg-white"
            />
          </div>
        </div>
      </div>
    </div>
  );
}
