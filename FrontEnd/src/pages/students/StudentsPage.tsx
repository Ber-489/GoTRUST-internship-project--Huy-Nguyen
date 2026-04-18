import { useDeferredValue, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { keepPreviousData, useMutation, useQuery } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useGlobalSearch } from '@/contexts/global-search-context';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { classService } from '@/services/classService';
import { studentService, type CreateStudentPayload, type Student } from '@/services/studentService';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { ConfirmActionDialog } from '@/components/common/ConfirmActionDialog';
import { DatePickerInput } from '@/components/common/DatePickerInput';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Upload, Search, Eye, SquarePen, Trash2 } from 'lucide-react';

const STATUS_FILTER_OPTIONS = [
  { label: 'Tất cả', value: 'Tất cả' },
  { label: 'Đang học', value: 'Đang học' },
  { label: 'Tạm dừng', value: 'Tạm dừng' },
  { label: 'Đã nghỉ', value: 'Đã nghỉ' },
];

const GENDER_OPTIONS = [
  { label: 'Nam', value: 'Nam' },
  { label: 'Nữ', value: 'Nữ' },
  { label: 'Khác', value: 'Khác' },
];

const STUDENT_TYPE_OPTIONS = [
  { label: 'Bán trú', value: 'Bán trú' },
  { label: 'Nội trú', value: 'Nội trú' },
  { label: 'Ngoại trú', value: 'Ngoại trú' },
];

type FieldErrors = Record<string, string>;

type StudentDraft = {
  studentCode: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  address: string;
  parentName: string;
  parentPhone: string;
  gender: string;
  dateOfBirth: string;
  classId: string;
  studentType: string;
};

type FieldOption = {
  label: string;
  value: string;
};

function getNaturalSortKey(value: unknown): { hasNumber: boolean; number: number; raw: string } {
  const raw = typeof value === 'string' ? value : '';
  const match = raw.match(/\d+/);
  const number = match ? Number(match[0]) : Number.NaN;
  return { hasNumber: Number.isFinite(number), number: Number.isFinite(number) ? number : 0, raw };
}

const EMPTY_DRAFT: StudentDraft = {
  studentCode: '',
  fullName: '',
  email: '',
  phoneNumber: '',
  address: '',
  parentName: '',
  parentPhone: '',
  gender: '',
  dateOfBirth: '',
  classId: '',
  studentType: '',
};

function getErrorMessage(error: unknown, fallback: string) {
  if (!(error instanceof AxiosError)) return fallback;
  const data = error.response?.data as
    | { detail?: string; message?: string; title?: string }
    | string
    | undefined;

  if (typeof data === 'string') return data;
  return data?.detail ?? data?.message ?? data?.title ?? fallback;
}

function getFieldErrors(error: unknown): FieldErrors {
  if (!(error instanceof AxiosError)) return {};

  const data = error.response?.data as
    | { errors?: Record<string, string[]> }
    | undefined;

  if (!data?.errors) return {};

  const keyMap: Record<string, string> = {
    StudentCode: 'studentCode',
    FullName: 'fullName',
    Email: 'email',
    PhoneNumber: 'phoneNumber',
    Address: 'address',
    ParentName: 'parentName',
    ParentPhone: 'parentPhone',
    Gender: 'gender',
    DateOfBirth: 'dateOfBirth',
    ClassId: 'classId',
    StudentType: 'studentType',
    Status: 'status',
  };

  return Object.entries(data.errors).reduce<FieldErrors>((acc, [key, value]) => {
    const mappedKey = keyMap[key] ?? key.charAt(0).toLowerCase() + key.slice(1);
    const firstMessage = value?.[0];
    if (firstMessage) {
      acc[mappedKey] = firstMessage;
    }
    return acc;
  }, {});
}

function toApiGender(value: string) {
  return value === 'Nam' ? 'Male' : value === 'Nữ' ? 'Female' : 'Other';
}

function toApiStatus(value: string | undefined) {
  if (!value || value === 'Tất cả') return undefined;
  if (value === 'Đang học') return 'Active';
  if (value === 'Tạm dừng') return 'Suspended';
  return 'Inactive';
}

function toStudentPayload(draft: StudentDraft): CreateStudentPayload {
  return {
    studentCode: draft.studentCode.trim(),
    fullName: draft.fullName.trim(),
    email: draft.email.trim() || null,
    phoneNumber: draft.phoneNumber.trim() || null,
    address: draft.address.trim() || null,
    parentName: draft.parentName.trim() || null,
    parentPhone: draft.parentPhone.trim() || null,
    gender: toApiGender(draft.gender),
    dateOfBirth: draft.dateOfBirth,
    classId: draft.classId,
    studentType: draft.studentType,
    status: 'Active',
  };
}

function formatDate(value: string) {
  if (!value) return '-';
  const [year, month, day] = value.slice(0, 10).split('-');
  if (!year || !month || !day) return value;
  return `${day}/${month}/${year}`;
}

function localizeGender(value: string) {
  return value === 'Male' ? 'Nam' : value === 'Female' ? 'Nữ' : value === 'Other' ? 'Khác' : value;
}

function localizeStatus(value: string) {
  return value === 'Active'
    ? 'Đang học'
    : value === 'Inactive'
      ? 'Đã nghỉ'
      : value === 'Suspended'
        ? 'Tạm dừng'
        : value === 'Graduated'
          ? 'Đã tốt nghiệp'
          : value;
}

export function StudentsPage() {
  const navigate = useNavigate();
  const { selectedAcademicYearId } = useAcademicYear();
  const { globalSearch } = useGlobalSearch();
  const { selectedBranchId } = useBranchScope();
  const branchFilterId = selectedBranchId || undefined;
  const [q, setQ] = useState('');
  const [status, setStatus] = useState('Tất cả');
  const [classFilter, setClassFilter] = useState('Tất cả');
  const [createOpen, setCreateOpen] = useState(false);
  const [pageNumber, setPageNumber] = useState(1);
  const [goToPage, setGoToPage] = useState('1');
  const [draft, setDraft] = useState<StudentDraft>(EMPTY_DRAFT);
  const [createFieldErrors, setCreateFieldErrors] = useState<FieldErrors>({});
  const [viewingStudent, setViewingStudent] = useState<Student | null>(null);
  const [editingStudent, setEditingStudent] = useState<Student | null>(null);
  const [editFieldErrors, setEditFieldErrors] = useState<FieldErrors>({});
  const [editStudentDraft, setEditStudentDraft] = useState({
    studentCode: '',
    fullName: '',
    classId: '',
    gender: '',
    dateOfBirth: '',
    studentType: '',
    email: '',
    phoneNumber: '',
    address: '',
    parentName: '',
    parentPhone: '',
    status: 'Active',
  });
  const pageSize = 10;
  const deferredQ = useDeferredValue(globalSearch.trim() || q.trim());

  const { data, refetch, isLoading } = useQuery({
    queryKey: ['students', deferredQ, status, classFilter, pageNumber, selectedAcademicYearId, branchFilterId],
    queryFn: () =>
      studentService.getStudents({
        q: deferredQ,
        status: toApiStatus(status),
        className: classFilter !== 'Tất cả' ? classFilter : undefined,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
        page: pageNumber,
        pageSize,
      }),
    placeholderData: keepPreviousData,
  });
  const isInitialLoading = isLoading && !data;

  useEffect(() => {
    if (pageNumber !== 1) {
      setPageNumber(1);
    }
    if (goToPage !== '1') {
      setGoToPage('1');
    }
  }, [deferredQ, status, classFilter, selectedAcademicYearId, branchFilterId, pageNumber, goToPage]);

  const { data: classesData } = useQuery({
    queryKey: ['student-classes', selectedAcademicYearId, branchFilterId],
    queryFn: () =>
      classService.getClasses({
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
        pageNumber: 1,
        pageSize: 200,
      }),
  });

  const sortedClasses = useMemo(() => {
    const next = [...(classesData?.items ?? [])];
    next.sort((a, b) => {
      const ka = getNaturalSortKey(a.name);
      const kb = getNaturalSortKey(b.name);
      if (ka.hasNumber && kb.hasNumber && ka.number !== kb.number) return ka.number - kb.number;
      if (ka.hasNumber !== kb.hasNumber) return ka.hasNumber ? -1 : 1;
      return ka.raw.localeCompare(kb.raw, 'vi', { numeric: true, sensitivity: 'base' });
    });
    return next;
  }, [classesData?.items]);

  const classOptions = useMemo<FieldOption[]>(() => {
    return sortedClasses.map((item) => ({
      label: item.name,
      value: item.id,
    }));
  }, [sortedClasses]);

  const classFilterOptions = useMemo(() => {
    return ['Tất cả', ...sortedClasses.map((item) => item.name)];
  }, [sortedClasses]);

  const items = data?.items ?? [];
  const totalPages = data?.totalPages ?? 1;
  const hasPrevious = data?.hasPrevious ?? false;
  const hasNext = data?.hasNext ?? false;

  const visiblePages = Array.from({ length: totalPages }, (_, i) => i + 1).slice(
    Math.max(0, pageNumber - 2),
    Math.max(0, pageNumber - 2) + 3,
  );

  const create = useMutation({
    mutationFn: () => studentService.createStudent(toStudentPayload(draft)),
    onMutate: () => setCreateFieldErrors({}),
    onSuccess: async () => {
      toast.success('Đã thêm học sinh');
      setDraft(EMPTY_DRAFT);
      setCreateFieldErrors({});
      setCreateOpen(false);
      await refetch();
    },
    onError: (error) => {
      setCreateFieldErrors(getFieldErrors(error));
      toast.error(getErrorMessage(error, 'Thêm học sinh thất bại'));
    },
  });

  const del = useMutation({
    mutationFn: (id: string) => studentService.deleteStudent(id),
    onSuccess: async () => {
      toast.success('Đã xóa học sinh');
      await refetch();
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Xóa học sinh thất bại'));
    },
  });

  const update = useMutation({
    mutationFn: () =>
      editingStudent
        ? studentService.updateStudent(editingStudent.id, {
            studentCode: editStudentDraft.studentCode.trim(),
            fullName: editStudentDraft.fullName.trim(),
            classId: editStudentDraft.classId,
            gender: toApiGender(editStudentDraft.gender),
            dateOfBirth: editStudentDraft.dateOfBirth,
            studentType: editStudentDraft.studentType,
            email: editStudentDraft.email.trim() || null,
            phoneNumber: editStudentDraft.phoneNumber.trim() || null,
            address: editStudentDraft.address.trim() || null,
            parentName: editStudentDraft.parentName.trim() || null,
            parentPhone: editStudentDraft.parentPhone.trim() || null,
            status: editStudentDraft.status,
          })
        : Promise.reject(new Error('Không có học sinh để cập nhật')),
    onMutate: () => setEditFieldErrors({}),
    onSuccess: async () => {
      toast.success('Đã cập nhật học sinh');
      setEditFieldErrors({});
      setEditingStudent(null);
      await refetch();
    },
    onError: (error) => {
      setEditFieldErrors(getFieldErrors(error));
      toast.error(getErrorMessage(error, 'Cập nhật học sinh thất bại'));
    },
  });

  const viewStudent = useMutation({
    mutationFn: (id: string) => studentService.getStudentById(id),
    onSuccess: (student) => {
      setViewingStudent(student);
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Không tải được chi tiết học sinh'));
    },
  });

  const startEditStudent = useMutation({
    mutationFn: (id: string) => studentService.getStudentById(id),
    onSuccess: (student) => {
      setEditingStudent(student);
      setEditFieldErrors({});
      setEditStudentDraft({
        studentCode: student.studentCode ?? '',
        fullName: student.fullName ?? '',
        classId: student.classId ?? student.classRoomId ?? '',
        gender: localizeGender(student.gender),
        dateOfBirth: student.dateOfBirth ? student.dateOfBirth.slice(0, 10) : '',
        studentType: student.studentType ?? '',
        email: student.email ?? '',
        phoneNumber: student.phoneNumber ?? '',
        address: student.address ?? '',
        parentName: student.parentName ?? '',
        parentPhone: student.parentPhone ?? '',
        status: student.status ?? 'Active',
      });
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Không tải được thông tin học sinh'));
    },
  });

  if (isInitialLoading) return <div>Đang tải...</div>;

  const updateCreateField = (key: keyof StudentDraft, value: string) => {
    setDraft((prev) => ({ ...prev, [key]: value }));
    setCreateFieldErrors((prev) => {
      if (!prev[key]) return prev;
      const next = { ...prev };
      delete next[key];
      return next;
    });
  };

  const updateEditField = (key: keyof typeof editStudentDraft, value: string) => {
    setEditStudentDraft((prev) => ({ ...prev, [key]: value }));
    setEditFieldErrors((prev) => {
      if (!prev[key]) return prev;
      const next = { ...prev };
      delete next[key];
      return next;
    });
  };

  return (
    <div className="space-y-4">
      <div className="flex items-end justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold">Quản lý học sinh</h2>
          <p className="text-sm text-muted-foreground">Quản lý thông tin và hồ sơ học sinh</p>
        </div>

        <div className="flex items-center gap-2">
          <Button
            variant="outline"
            className="flex items-center gap-2"
            onClick={() => navigate('/app/students/import-excel')}
          >
            <Upload className="h-4 w-4" /> Import
          </Button>
          <Dialog open={createOpen} onOpenChange={setCreateOpen}>
            <DialogTrigger asChild>
              <Button className="bg-black text-white hover:bg-black/90">+ Thêm học sinh</Button>
            </DialogTrigger>
            <DialogContent className="max-w-3xl rounded-2xl bg-white">
              <DialogHeader>
                <DialogTitle className="text-lg font-semibold">Thêm học sinh nhanh</DialogTitle>
                <p className="text-sm text-muted-foreground">
                  Nhập thông tin tối thiểu để tạo hồ sơ học sinh
                </p>
              </DialogHeader>

              <div className="mt-2 grid grid-cols-2 gap-4">
                <Field
                  label="Mã học sinh"
                  required
                  value={draft.studentCode}
                  error={createFieldErrors.studentCode}
                  onChange={(v) => updateCreateField('studentCode', v)}
                  placeholder="VD: HS001"
                />
                <Field
                  label="Họ và tên"
                  required
                  value={draft.fullName}
                  error={createFieldErrors.fullName}
                  onChange={(v) => updateCreateField('fullName', v)}
                  placeholder="VD: Nguyễn Văn A"
                />
                <Field
                  label="Email"
                  value={draft.email}
                  error={createFieldErrors.email}
                  onChange={(v) => updateCreateField('email', v)}
                  placeholder="vd@domain.com"
                />
                <Field
                  label="Số điện thoại"
                  value={draft.phoneNumber}
                  error={createFieldErrors.phoneNumber}
                  onChange={(v) => updateCreateField('phoneNumber', v)}
                  placeholder="0123456789"
                />
                <Field
                  label="Giới tính"
                  required
                  value={draft.gender}
                  error={createFieldErrors.gender}
                  onChange={(v) => updateCreateField('gender', v)}
                  options={GENDER_OPTIONS}
                  placeholder="Chọn giới tính"
                />
                <Field
                  label="Ngày sinh"
                  required
                  type="date"
                  value={draft.dateOfBirth}
                  error={createFieldErrors.dateOfBirth}
                  onChange={(v) => updateCreateField('dateOfBirth', v)}
                />
                <Field
                  label="Lớp"
                  required
                  value={draft.classId}
                  error={createFieldErrors.classId}
                  onChange={(v) => updateCreateField('classId', v)}
                  options={classOptions}
                  placeholder={classOptions.length ? 'Chọn lớp' : 'Chưa có lớp trong năm học'}
                />
                <Field
                  label="Loại học sinh"
                  required
                  value={draft.studentType}
                  error={createFieldErrors.studentType}
                  onChange={(v) => updateCreateField('studentType', v)}
                  options={STUDENT_TYPE_OPTIONS}
                  placeholder="Chọn loại"
                />
              </div>

              <div className="mt-4 flex justify-end gap-3">
                <Button variant="outline" className="bg-white" onClick={() => setCreateOpen(false)}>
                  Hủy
                </Button>
                <Button
                  className="bg-black text-white hover:bg-black/90 disabled:bg-gray-300"
                  disabled={create.isPending || !draft.classId}
                  onClick={() => create.mutate()}
                >
                  {create.isPending ? 'Đang thêm...' : 'Thêm học sinh'}
                </Button>
              </div>
            </DialogContent>
          </Dialog>
        </div>
      </div>

      <Card className="border-0 bg-white shadow-sm">
        <CardHeader>
          <CardTitle>Bộ lọc</CardTitle>
        </CardHeader>
        <CardContent className="grid grid-cols-3 gap-6">
          <div className="space-y-1">
            <div className="text-sm font-medium">Tìm kiếm</div>
            <div className="relative">
              <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-gray-400" />
              <Input
                className="h-10 bg-white pl-9"
                value={q}
                onChange={(e) => setQ(e.target.value)}
                placeholder="Tìm kiếm học sinh..."
              />
            </div>
          </div>

          <div className="space-y-1">
            <div className="text-sm font-medium">Lớp</div>
            <Select
              value={classFilter}
              onValueChange={(value) => {
                setClassFilter(value);
                setPageNumber(1);
                setGoToPage('1');
              }}
            >
              <SelectTrigger className="h-10 w-full bg-white">
                <SelectValue placeholder="Tất cả lớp" />
              </SelectTrigger>
              <SelectContent className="bg-white">
                {classFilterOptions.map((option) => (
                  <SelectItem key={option} value={option}>
                    {option}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          <div className="space-y-1">
            <div className="text-sm font-medium">Trạng thái</div>
            <Select
              value={status}
              onValueChange={(value) => {
                setStatus(value);
                setPageNumber(1);
                setGoToPage('1');
              }}
            >
              <SelectTrigger className="h-10 w-full bg-white">
                <SelectValue placeholder="Tất cả trạng thái" />
              </SelectTrigger>
              <SelectContent className="bg-white">
                {STATUS_FILTER_OPTIONS.map((option) => (
                  <SelectItem key={option.value} value={option.value}>
                    {option.label}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
        </CardContent>
      </Card>

      <div className="space-y-4 rounded-2xl border bg-white p-4 shadow-sm">
        <Card className="border-0 shadow-none">
          <CardContent>
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Mã HS</TableHead>
                  <TableHead>Họ và tên</TableHead>
                  <TableHead>Lớp</TableHead>
                  <TableHead>Ngày sinh</TableHead>
                  <TableHead>Giới tính</TableHead>
                  <TableHead>Trạng thái</TableHead>
                  <TableHead className="w-[150px] pl-2 text-left">Thao tác</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((student) => (
                  <TableRow key={student.id}>
                    <TableCell className="font-medium">{student.studentCode}</TableCell>
                    <TableCell>{student.fullName}</TableCell>
                    <TableCell>{student.className ?? '-'}</TableCell>
                    <TableCell>{formatDate(student.dateOfBirth)}</TableCell>
                    <TableCell>{localizeGender(student.gender)}</TableCell>
                    <TableCell>
                      {(() => {
                        const statusText = localizeStatus(student.status);
                        const base = "px-2 py-1 rounded-full text-xs font-medium inline-block";
                        if (statusText === "Đang học") {
                          return <span className={`${base} bg-green-100 text-green-700`}>{statusText}</span>;
                        }
                        if (statusText === "Tạm dừng") {
                          return <span className={`${base} bg-yellow-100 text-yellow-700`}>{statusText}</span>;
                        }
                        if (statusText === "Đã nghỉ") {
                          return <span className={`${base} bg-red-100 text-red-700`}>{statusText}</span>;
                        }
                        return <span className={base}>{statusText}</span>;
                      })()}
                    </TableCell>
                    <TableCell className="w-[150px] pl-2 text-left">
                      <div className="flex justify-start gap-2">
                        <Button
                          size="icon"
                          variant="ghost"
                          className="border border-black bg-white text-black hover:bg-gray-100"
                          disabled={viewStudent.isPending}
                          onClick={() => viewStudent.mutate(student.id)}
                        >
                          <Eye className="h-4 w-4" strokeWidth={2.5} />
                        </Button>
                        <Button
                          size="icon"
                          variant="ghost"
                          className="border border-black bg-white text-black hover:bg-gray-100"
                          disabled={startEditStudent.isPending}
                          onClick={() => startEditStudent.mutate(student.id)}
                        >
                          <SquarePen className="h-4 w-4" strokeWidth={2.5} />
                        </Button>
                        <ConfirmActionDialog
                          title="Xóa học sinh"
                          description={`Bạn có chắc chắn muốn xóa học sinh "${student.fullName}"?`}
                          confirmLabel="Xóa học sinh"
                          isPending={del.isPending}
                          onConfirm={() => del.mutate(student.id)}
                        >
                          <Button
                            size="icon"
                            variant="ghost"
                            className="border border-black bg-white text-black hover:bg-gray-100"
                            disabled={del.isPending}
                          >
                            <Trash2 className="h-4 w-4" strokeWidth={2.5} />
                          </Button>
                        </ConfirmActionDialog>
                      </div>
                    </TableCell>
                  </TableRow>
                ))}
                {items.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={7} className="text-center text-sm text-muted-foreground">
                      Chưa có dữ liệu
                    </TableCell>
                  </TableRow>
                ) : null}
              </TableBody>
            </Table>
          </CardContent>
        </Card>

        <div className="flex items-center justify-end gap-2 pt-2">
          <button
            className="rounded-md border bg-white px-3 py-1 disabled:opacity-50"
            onClick={() => {
              if (!hasPrevious) return;
              const nextPage = pageNumber - 1;
              setPageNumber(nextPage);
              setGoToPage(String(nextPage));
            }}
            disabled={!hasPrevious}
          >
            Trước
          </button>

          {visiblePages.map((page) => (
            <button
              key={page}
              className={
                page === pageNumber
                  ? 'rounded-md bg-black px-3 py-1 text-white'
                  : 'rounded-md border bg-white px-3 py-1'
              }
              onClick={() => {
                setPageNumber(page);
                setGoToPage(String(page));
              }}
            >
              {page}
            </button>
          ))}

          <button
            className="rounded-md border bg-white px-3 py-1 disabled:opacity-50"
            onClick={() => {
              if (!hasNext) return;
              const nextPage = pageNumber + 1;
              setPageNumber(nextPage);
              setGoToPage(String(nextPage));
            }}
            disabled={!hasNext}
          >
            Sau
          </button>

          <span className="ml-2 text-sm">Đi đến:</span>
          <input
            type="number"
            min={1}
            max={totalPages}
            value={goToPage}
            onChange={(e) => setGoToPage(e.target.value)}
            onKeyDown={(e) => {
              if (e.key !== 'Enter') return;
              const nextPage = Number(goToPage);
              if (nextPage >= 1 && nextPage <= totalPages) {
                setPageNumber(nextPage);
              }
            }}
            className="h-8 w-16 rounded-md border px-2"
          />
        </div>
      </div>

      <Dialog open={Boolean(viewingStudent)} onOpenChange={(open) => !open && setViewingStudent(null)}>
        <DialogContent className="max-h-[85vh] max-w-2xl overflow-y-auto rounded-2xl bg-white">
          <DialogHeader>
            <DialogTitle>Chi tiết học sinh</DialogTitle>
          </DialogHeader>
          {viewingStudent ? (
            <div className="grid grid-cols-2 gap-4 text-sm">
              <div>
                <div className="text-muted-foreground">Mã học sinh</div>
                <div className="font-medium">{viewingStudent.studentCode}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Họ và tên</div>
                <div className="font-medium">{viewingStudent.fullName}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Lớp</div>
                <div className="font-medium">{viewingStudent.className ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Ngày sinh</div>
                <div className="font-medium">{formatDate(viewingStudent.dateOfBirth)}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Giới tính</div>
                <div className="font-medium">{localizeGender(viewingStudent.gender)}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Trạng thái</div>
                <div className="font-medium">{localizeStatus(viewingStudent.status)}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Loại học sinh</div>
                <div className="font-medium">{viewingStudent.studentType ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Địa chỉ</div>
                <div className="font-medium">{viewingStudent.address ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Email</div>
                <div className="font-medium">{viewingStudent.email ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Số điện thoại</div>
                <div className="font-medium">{viewingStudent.phoneNumber ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">Tên phụ huynh</div>
                <div className="font-medium">{viewingStudent.parentName ?? '-'}</div>
              </div>
              <div>
                <div className="text-muted-foreground">SĐT phụ huynh</div>
                <div className="font-medium">{viewingStudent.parentPhone ?? '-'}</div>
              </div>
            </div>
          ) : null}
        </DialogContent>
      </Dialog>

      <Dialog open={Boolean(editingStudent)} onOpenChange={(open) => !open && setEditingStudent(null)}>
        <DialogContent className="max-h-[85vh] max-w-2xl overflow-y-auto rounded-2xl bg-white">
          <DialogHeader>
            <DialogTitle>Chỉnh sửa học sinh</DialogTitle>
          </DialogHeader>
          <div className="grid grid-cols-2 gap-4">
            <Field
              label="Mã học sinh"
              required
              value={editStudentDraft.studentCode}
              error={editFieldErrors.studentCode}
              onChange={(v) => updateEditField('studentCode', v)}
            />
            <Field
              label="Họ và tên"
              required
              value={editStudentDraft.fullName}
              error={editFieldErrors.fullName}
              onChange={(v) => updateEditField('fullName', v)}
            />
            <Field
              label="Lớp"
              required
              value={editStudentDraft.classId}
              error={editFieldErrors.classId}
              onChange={(v) => updateEditField('classId', v)}
              options={classOptions}
              placeholder={classOptions.length ? 'Chọn lớp' : 'Chưa có lớp trong năm học'}
            />
            <Field
              label="Giới tính"
              required
              value={editStudentDraft.gender}
              error={editFieldErrors.gender}
              onChange={(v) => updateEditField('gender', v)}
              options={GENDER_OPTIONS}
              placeholder="Chọn giới tính"
            />
            <Field
              label="Loại học sinh"
              required
              value={editStudentDraft.studentType}
              error={editFieldErrors.studentType}
              onChange={(v) => updateEditField('studentType', v)}
              options={STUDENT_TYPE_OPTIONS}
              placeholder="Chọn loại"
            />
            <Field
              label="Ngày sinh"
              required
              type="date"
              value={editStudentDraft.dateOfBirth}
              error={editFieldErrors.dateOfBirth}
              onChange={(v) => updateEditField('dateOfBirth', v)}
            />
            <Field
              label="Email"
              value={editStudentDraft.email}
              error={editFieldErrors.email}
              onChange={(v) => updateEditField('email', v)}
            />
            <Field
              label="Số điện thoại"
              value={editStudentDraft.phoneNumber}
              error={editFieldErrors.phoneNumber}
              onChange={(v) => updateEditField('phoneNumber', v)}
            />
            <Field
              label="Địa chỉ"
              value={editStudentDraft.address}
              error={editFieldErrors.address}
              onChange={(v) => updateEditField('address', v)}
            />
            <Field
              label="Tên phụ huynh"
              value={editStudentDraft.parentName}
              error={editFieldErrors.parentName}
              onChange={(v) => updateEditField('parentName', v)}
            />
            <Field
              label="SĐT phụ huynh"
              value={editStudentDraft.parentPhone}
              error={editFieldErrors.parentPhone}
              onChange={(v) => updateEditField('parentPhone', v)}
            />
            <Field
              label="Trạng thái"
              value={editStudentDraft.status}
              error={editFieldErrors.status}
              onChange={(v) => updateEditField('status', v)}
              options={[
                { label: 'Đang học', value: 'Active' },
                { label: 'Đã nghỉ', value: 'Inactive' },
                { label: 'Tạm dừng', value: 'Suspended' },
              ]}
            />
          </div>
          <div className="mt-4 flex justify-end gap-3">
            <Button variant="outline" onClick={() => setEditingStudent(null)}>
              Hủy
            </Button>
            <Button
              className="bg-black text-white hover:bg-black/90"
              disabled={
                update.isPending ||
                !editStudentDraft.studentCode.trim() ||
                !editStudentDraft.fullName.trim() ||
                !editStudentDraft.classId ||
                !editStudentDraft.gender ||
                !editStudentDraft.dateOfBirth ||
                !editStudentDraft.studentType
              }
              onClick={() => update.mutate()}
            >
              {update.isPending ? 'Đang lưu...' : 'Lưu thay đổi'}
            </Button>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}

function Field(props: {
  label: string;
  value: string;
  onChange: (v: string) => void;
  type?: string;
  placeholder?: string;
  required?: boolean;
  options?: FieldOption[];
  error?: string;
}) {
  return (
    <div className="space-y-1">
      <div className="text-xs font-semibold text-muted-foreground">
        {props.label} {props.required && <span className="text-red-500">*</span>}
      </div>

      {props.options ? (
        <Select value={props.value || undefined} onValueChange={(value) => props.onChange(value)}>
          <SelectTrigger
            className={[
              'h-10 w-full bg-white',
              !props.value ? 'text-gray-400' : 'text-black',
              props.error ? 'border-red-500 text-red-600' : '',
            ].join(' ')}
          >
            <SelectValue placeholder={props.placeholder || 'Chọn'} />
          </SelectTrigger>
          <SelectContent className="bg-white">
            {props.options.map((option) => (
              <SelectItem key={option.value} value={option.value}>
                {option.label}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      ) : props.type === 'date' ? (
        <DatePickerInput value={props.value} onChange={props.onChange} placeholder="Chọn ngày" className={props.error ? 'border-red-500 text-red-600 placeholder:text-red-300' : ''} />
      ) : (
        <Input
          className={[
            !props.value ? 'text-gray-400' : '',
            props.error ? 'border-red-500 text-red-600 placeholder:text-red-300' : '',
          ].join(' ')}
          value={props.value}
          onChange={(e) => props.onChange(e.target.value)}
          type={props.type}
          placeholder={props.placeholder}
        />
      )}
      {props.error ? <div className="text-xs text-red-500">{props.error}</div> : null}
    </div>
  );
}
