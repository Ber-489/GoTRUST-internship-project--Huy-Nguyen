import { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useMutation, useQuery } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { classService } from '@/services/classService';
import { gradeService } from '@/services/gradeService';
import { academicYearService } from '@/services/academicYearService';
import { schoolService } from '@/services/schoolService';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { School, Eye, Save } from 'lucide-react';

type FieldErrors = Record<string, string>;

export function ClassesCreatePage() {
  const NUMBER_MIN = 1;
  const NUMBER_MAX = 30;
  const navigate = useNavigate();
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [previewed, setPreviewed] = useState(false);

  const [form, setForm] = useState({
    gradeId: '',
    startLetter: 'A',
    endLetter: 'A',
    startNumber: 1,
    endNumber: 12,
  });

  const getErrorMessage = (error: unknown, fallback: string) => {
    if (!(error instanceof AxiosError)) return fallback;
    const data = error.response?.data as
      | { detail?: string; message?: string; errors?: Record<string, string[]> }
      | undefined;
    const firstFieldError = data?.errors ? Object.values(data.errors).flat()[0] : undefined;
    return firstFieldError ?? data?.detail ?? data?.message ?? fallback;
  };

  const getFieldErrors = (error: unknown): FieldErrors => {
    if (!(error instanceof AxiosError)) return {};
    const data = error.response?.data as { errors?: Record<string, string[]> } | undefined;
    if (!data?.errors) return {};

    const keyMap: Record<string, string> = {
      GradeId: 'gradeId',
      BranchId: 'branchId',
      StartLetter: 'startLetter',
      EndLetter: 'endLetter',
      StartNumber: 'startNumber',
      EndNumber: 'endNumber',
    };

    return Object.entries(data.errors).reduce<FieldErrors>((acc, [key, value]) => {
      const mappedKey = keyMap[key] ?? key.charAt(0).toLowerCase() + key.slice(1);
      const firstMessage = value?.[0];
      if (firstMessage) {
        acc[mappedKey] = firstMessage;
      }
      return acc;
    }, {});
  };

  const { data: gradesData } = useQuery({
    queryKey: ['grades', 'classes-create', selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      gradeService.getGrades({
        pageNumber: 1,
        pageSize: 100,
        status: 'Hoạt động',
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: selectedBranchId ?? undefined,
      }),
  });

  const { data: academicYears } = useQuery({
    queryKey: ['academic-years', 'classes-create', selectedBranchId],
    queryFn: () => academicYearService.getAcademicYears({ branchId: selectedBranchId ?? undefined }),
  });

  const { data: schoolInfo } = useQuery({
    queryKey: ['school', 'classes-create', selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      schoolService.getSchoolInfo({
        branchId: selectedBranchId || undefined,
        academicYearId: selectedAcademicYearId,
      }),
  });

  const grades = gradesData?.items ?? [];
  const defaultBranchId =
    selectedBranchId ||
    schoolInfo?.school.primaryBranchId ||
    schoolInfo?.school.id ||
    schoolInfo?.branches?.[0]?.id ||
    '';

  const selectedGrade = grades.find((item) => item.id === form.gradeId);
  const selectedYear = (academicYears ?? []).find((item) => item.id === selectedAcademicYearId)
    ?? (academicYears ?? []).find((item) => item.isCurrent)
    ?? academicYears?.[0];

  const totalClasses = (() => {
    const start = form.startLetter.charCodeAt(0);
    const end = form.endLetter.charCodeAt(0);
    const letters = end - start + 1;
    const numbers = form.endNumber - form.startNumber + 1;
    return letters > 0 && numbers > 0 ? letters * numbers : 0;
  })();

  const previewRows = useMemo(() => {
    if (!form.gradeId || !selectedGrade) return [];

    const gradeNumber = selectedGrade.name.match(/\d+/)?.[0] ?? selectedGrade.name;
    const yearLabel = selectedYear?.name ?? 'Chưa chọn năm học';
    const rows: { name: string; grade: string; year: string }[] = [];

    for (let letter = form.startLetter.charCodeAt(0); letter <= form.endLetter.charCodeAt(0); letter++) {
      const currentLetter = String.fromCharCode(letter);
      for (let number = form.startNumber; number <= form.endNumber; number++) {
        rows.push({
          name: `${gradeNumber}${currentLetter}${number}`,
          grade: selectedGrade.name,
          year: yearLabel,
        });
      }
    }

    return rows;
  }, [form, selectedGrade, selectedYear]);

  const create = useMutation({
    mutationFn: () =>
      classService.createClassesBulk({
        academicYearId: selectedAcademicYearId ?? '',
        gradeId: form.gradeId,
        branchId: defaultBranchId,
        startLetter: form.startLetter,
        endLetter: form.endLetter,
        startNumber: form.startNumber,
        endNumber: form.endNumber,
      }),
    onMutate: () => setFieldErrors({}),
    onSuccess: (result) => {
      toast.success(`Tạo thành công ${result.createdCount} lớp học`);
      navigate('/app/classes');
    },
    onError: (error) => {
      setFieldErrors(getFieldErrors(error));
      toast.error(getErrorMessage(error, 'Tạo lớp học thất bại'));
    },
  });

  function updateForm<K extends keyof typeof form>(key: K, value: (typeof form)[K]) {
    setForm((prev) => ({ ...prev, [key]: value }));
    setPreviewed(false);
  }

  function validateBeforePreview() {
    const nextErrors: FieldErrors = {};

    if (!form.gradeId) {
      nextErrors.gradeId = 'Vui lòng chọn khối lớp';
    }

    if (!defaultBranchId) {
      nextErrors.branchId = 'Chưa có chi nhánh để gán cho lớp học';
    }

    if (!selectedAcademicYearId) {
      nextErrors.academicYearId = 'Vui lòng chọn năm học ở topbar';
    }

    if (form.startLetter > form.endLetter) {
      nextErrors.startLetter = 'Khoảng chữ cái không hợp lệ';
      nextErrors.endLetter = 'Khoảng chữ cái không hợp lệ';
    }

    if (form.startNumber > form.endNumber) {
      nextErrors.startNumber = 'Khoảng số thứ tự không hợp lệ';
      nextErrors.endNumber = 'Khoảng số thứ tự không hợp lệ';
    }

    if (form.startNumber < NUMBER_MIN || form.startNumber > NUMBER_MAX) {
      nextErrors.startNumber = `Số bắt đầu phải từ ${NUMBER_MIN} đến ${NUMBER_MAX}`;
    }

    if (form.endNumber < NUMBER_MIN || form.endNumber > NUMBER_MAX) {
      nextErrors.endNumber = `Số kết thúc phải từ ${NUMBER_MIN} đến ${NUMBER_MAX}`;
    }

    setFieldErrors(nextErrors);
    setPreviewed(Object.keys(nextErrors).length === 0);

    if (Object.keys(nextErrors).length === 0) {
      toast.info('Preview danh sách lớp bên dưới');
    }
  }

  return (
    <div className="space-y-4">
      <div className="flex items-center gap-3">
        <Button
          variant="outline"
          className="bg-white text-black border border-black flex items-center gap-1"
          onClick={() => navigate('/app/classes')}
        >
          ← Quay lại
        </Button>

        <div>
          <h2 className="text-2xl font-bold">Khai báo nhanh lớp học</h2>
          <p className="text-sm text-muted-foreground">
            Tạo nhiều lớp học cùng lúc theo pattern tự động
          </p>
        </div>
      </div>

      <div className="grid grid-cols-4 gap-4">
        <div className="col-span-3">
          <Card className="bg-white shadow-sm border-0 h-full">
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <School className="h-5 w-5 text-black" />
                Cấu hình tạo lớp
              </CardTitle>
            </CardHeader>

            <CardContent className="space-y-4">
              <div>
                <div className="text-sm font-medium">Khối lớp</div>
                <Select
                  value={form.gradeId || '__empty__'}
                  onValueChange={(value) => {
                    updateForm('gradeId', value === '__empty__' ? '' : value);
                    setFieldErrors((prev) => ({ ...prev, gradeId: '', branchId: '' }));
                  }}
                >
                  <SelectTrigger
                    className={`mt-1 h-10 w-full bg-white ${fieldErrors.gradeId ? 'border-red-500' : ''}`}
                  >
                    <SelectValue placeholder="Chọn khối" />
                  </SelectTrigger>
                  <SelectContent className="bg-white">
                    <SelectItem value="__empty__">Chọn khối</SelectItem>
                  {grades.map((grade) => (
                    <SelectItem key={grade.id} value={grade.id}>
                      {grade.name}
                    </SelectItem>
                  ))}
                  </SelectContent>
                </Select>
                {fieldErrors.gradeId && <div className="text-xs text-red-500 mt-1">{fieldErrors.gradeId}</div>}
              </div>

              {fieldErrors.branchId && (
                <div className="text-xs text-red-500">{fieldErrors.branchId}</div>
              )}
              {fieldErrors.academicYearId && (
                <div className="text-xs text-red-500">{fieldErrors.academicYearId}</div>
              )}

              <div>
                <div className="grid grid-cols-2 gap-3 mt-1">
                  <div className="space-y-1">
                    <div className="text-sm font-medium">Chữ cái bắt đầu</div>
                    <Select
                      value={form.startLetter}
                      onValueChange={(value) => {
                        updateForm('startLetter', value);
                        setFieldErrors((prev) => ({ ...prev, startLetter: '', endLetter: '' }));
                      }}
                    >
                      <SelectTrigger className={`h-10 w-full bg-white ${fieldErrors.startLetter ? 'border-red-500' : ''}`}>
                        <SelectValue placeholder="Chọn chữ cái" />
                      </SelectTrigger>
                      <SelectContent className="bg-white">
                      {Array.from({ length: 26 }, (_, i) => {
                        const letter = String.fromCharCode(65 + i);
                        return (
                          <SelectItem key={letter} value={letter}>
                            {letter}
                          </SelectItem>
                        );
                      })}
                      </SelectContent>
                    </Select>
                  </div>

                  <div className="space-y-1">
                    <div className="text-sm font-medium">Chữ cái kết thúc</div>
                    <Select
                      value={form.endLetter}
                      onValueChange={(value) => {
                        updateForm('endLetter', value);
                        setFieldErrors((prev) => ({ ...prev, startLetter: '', endLetter: '' }));
                      }}
                    >
                      <SelectTrigger className={`h-10 w-full bg-white ${fieldErrors.endLetter ? 'border-red-500' : ''}`}>
                        <SelectValue placeholder="Chọn chữ cái" />
                      </SelectTrigger>
                      <SelectContent className="bg-white">
                      {Array.from({ length: 26 }, (_, i) => {
                        const letter = String.fromCharCode(65 + i);
                        return (
                          <SelectItem key={letter} value={letter}>
                            {letter}
                          </SelectItem>
                        );
                      })}
                      </SelectContent>
                    </Select>
                  </div>
                </div>
                {(fieldErrors.startLetter || fieldErrors.endLetter) && (
                  <div className="text-xs text-red-500 mt-1">
                    {fieldErrors.startLetter || fieldErrors.endLetter}
                  </div>
                )}
              </div>

              <div>
                <div className="text-sm font-medium">
                  Số thứ tự lớp: {form.startNumber} - {form.endNumber}
                </div>

                <div className="grid grid-cols-2 gap-3 mt-1">
                  <Input
                    type="number"
                    min={NUMBER_MIN}
                    max={NUMBER_MAX}
                    className={fieldErrors.startNumber ? 'border-red-500' : ''}
                    value={form.startNumber || ''}
                    onChange={(e) => {
                      const value = e.target.value;
                      if (value === '') {
                        updateForm('startNumber', 0);
                      } else {
                        updateForm('startNumber', Math.min(NUMBER_MAX, Math.max(NUMBER_MIN, Number(value))));
                      }
                      setFieldErrors((prev) => ({ ...prev, startNumber: '', endNumber: '' }));
                    }}
                    placeholder="Từ"
                  />

                  <Input
                    type="number"
                    min={NUMBER_MIN}
                    max={NUMBER_MAX}
                    className={fieldErrors.endNumber ? 'border-red-500' : ''}
                    value={form.endNumber || ''}
                    onChange={(e) => {
                      const value = e.target.value;
                      if (value === '') {
                        updateForm('endNumber', 0);
                      } else {
                        updateForm('endNumber', Math.min(NUMBER_MAX, Math.max(NUMBER_MIN, Number(value))));
                      }
                      setFieldErrors((prev) => ({ ...prev, startNumber: '', endNumber: '' }));
                    }}
                    placeholder="Đến"
                  />
                </div>
                {(fieldErrors.startNumber || fieldErrors.endNumber) && (
                  <div className="text-xs text-red-500 mt-1">
                    {fieldErrors.startNumber || fieldErrors.endNumber}
                  </div>
                )}
              </div>
            </CardContent>
          </Card>
        </div>

        <div className="col-span-1">
          <Card className="bg-white shadow-sm border-0 h-full">
            <CardContent className="space-y-4 pt-6">
              <div className="text-lg font-semibold">Thao tác</div>

              <div className="text-sm">
                Sẽ tạo: <span className="font-semibold">{totalClasses}</span> lớp
              </div>

              <Button
                className="w-full bg-black text-white flex items-center justify-center gap-2"
                onClick={validateBeforePreview}
              >
                <Eye className="h-4 w-4" />
                Xem trước chi tiết
              </Button>

              <Button
                className={`w-full flex items-center justify-center gap-2 ${
                  previewed ? 'bg-white text-black border border-black' : 'bg-gray-200 text-gray-400'
                }`}
                disabled={!previewed || create.isPending}
                onClick={() => create.mutate()}
              >
                <Save className="h-4 w-4" />
                {create.isPending ? 'Đang tạo...' : `Tạo ${totalClasses} lớp`}
              </Button>
            </CardContent>
          </Card>
        </div>
      </div>

      {previewed && (
        <Card className="bg-white shadow-sm border-0">
          <CardContent className="pt-6 space-y-4">
            <div className="text-lg font-semibold">Chi tiết các lớp được tạo</div>

            <div className="grid grid-cols-4 text-sm font-medium border-b pb-2">
              <div>STT</div>
              <div>Tên lớp</div>
              <div>Khối</div>
              <div>Năm học</div>
            </div>

            <div className="text-sm">
              {previewRows.length === 0 ? (
                <div className="py-6 text-muted-foreground">Chọn khối lớp và năm học để xem trước danh sách.</div>
              ) : (
                previewRows.map((row, index) => (
                  <div key={`${row.name}-${index}`} className="grid grid-cols-4 py-2 border-b">
                    <div>{index + 1}</div>
                    <div>{row.name}</div>
                    <div>{row.grade}</div>
                    <div>{row.year}</div>
                  </div>
                ))
              )}
            </div>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
