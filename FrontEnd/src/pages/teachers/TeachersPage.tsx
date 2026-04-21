import { useDeferredValue, useMemo, useState } from 'react';
import { keepPreviousData, useMutation, useQuery } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { useGlobalSearch } from '@/contexts/global-search-context';
import { teacherService, type Teacher } from '@/services/teacherService';
import { schoolService } from '@/services/schoolService';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '@/components/ui/select';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import { Eye, Search, SquarePen, Trash2 } from 'lucide-react';

const STATUS_OPTIONS = [
  { label: 'Tất cả', value: 'Tất cả' },
  { label: 'Đang làm việc', value: 'Đang làm việc' },
  { label: 'Tạm dừng', value: 'Tạm dừng' },
  { label: 'Đã nghỉ', value: 'Đã nghỉ' },
];

const DEPARTMENT_OPTIONS = ['Tất cả', 'Toán', 'Văn', 'Anh', 'Khoa học'];

type FieldErrors = Record<string, string>;

type TeacherDraft = {
  teacherCode: string;
  fullName: string;
  email: string;
  phoneNumber: string;
  department: string;
  status: string;
};

const EMPTY_DRAFT: TeacherDraft = {
  teacherCode: '',
  fullName: '',
  email: '',
  phoneNumber: '',
  department: '',
  status: 'Đang làm việc',
};

function getErrorMessage(error: unknown, fallback: string) {
  if (!(error instanceof AxiosError)) return fallback;
  const data = error.response?.data as
    | { detail?: string; message?: string; title?: string; errors?: Record<string, string[]> }
    | string
    | undefined;

  if (typeof data === 'string') return data;
  const fieldErrors = data?.errors ? Object.values(data.errors).flat().filter(Boolean) : [];
  if (fieldErrors.length > 0) {
    return [data?.detail, ...fieldErrors].filter(Boolean).join('; ');
  }
  return data?.detail ?? data?.message ?? data?.title ?? fallback;
}

function getFieldErrors(error: unknown): FieldErrors {
  if (!(error instanceof AxiosError)) return {};

  const data = error.response?.data as
    | { errors?: Record<string, string[]> }
    | undefined;

  if (!data?.errors) return {};

  const keyMap: Record<string, string> = {
    TeacherCode: 'teacherCode',
    FullName: 'fullName',
    Email: 'email',
    PhoneNumber: 'phoneNumber',
    Department: 'department',
    Status: 'status',
    AcademicYearId: 'academicYearId',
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

function localizeStatus(value: string) {
  return value === 'Đang làm việc'
    ? 'Đang làm việc'
    : value === 'Tạm dừng'
      ? 'Tạm dừng'
      : value === 'Đã nghỉ'
        ? 'Đã nghỉ'
        : value;
}

export function TeachersPage() {
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();
  const { globalSearch } = useGlobalSearch();
  const [q, setQ] = useState('');
  const [status, setStatus] = useState('Tất cả');
  const [department, setDepartment] = useState('Tất cả');
  const [createOpen, setCreateOpen] = useState(false);
  const [viewingTeacher, setViewingTeacher] = useState<Teacher | null>(null);
  const [editingTeacher, setEditingTeacher] = useState<Teacher | null>(null);
  const [createFieldErrors, setCreateFieldErrors] = useState<FieldErrors>({});
  const [editFieldErrors, setEditFieldErrors] = useState<FieldErrors>({});
  const [editDraft, setEditDraft] = useState<TeacherDraft>(EMPTY_DRAFT);
  const deferredQ = useDeferredValue(globalSearch.trim() || q.trim());
  const branchFilterId = selectedBranchId || undefined;

  const { data: schoolInfo } = useQuery({
    queryKey: ['school', 'teachers-page', selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      schoolService.getSchoolInfo({
        branchId: selectedBranchId || undefined,
        academicYearId: selectedAcademicYearId,
      }),
  });
  const branches = schoolInfo?.branches ?? [];
  const defaultBranchId = branchFilterId ?? branches[0]?.id ?? '';

  const { data, refetch, isLoading } = useQuery({
    queryKey: [
      "teachers",
      deferredQ,
      status,
      department,
      selectedAcademicYearId,
      branchFilterId,
    ],
    queryFn: () =>
      teacherService.getTeachers({
        q: deferredQ,
        status: status !== "Tất cả" ? status : undefined,
        department: department !== "Tất cả" ? department : undefined,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId:
          branchFilterId ??
          schoolInfo?.school.primaryBranchId ??
          schoolInfo?.school.id,
      }),
    placeholderData: keepPreviousData,
  });

  const items = data ?? [];

  const [draft, setDraft] = useState<Partial<Teacher>>({
    teacherCode: '',
    fullName: '',
    email: '',
    phoneNumber: '',
    department: null,
    status: 'Đang làm việc',
  });

  const create = useMutation({
    mutationFn: () =>
      teacherService.createTeacher({
        ...draft,
        academicYearId: selectedAcademicYearId ?? '',
        branchId: defaultBranchId,
      }),
    onMutate: () => setCreateFieldErrors({}),
    onSuccess: async () => {
      toast.success('Đã thêm giáo viên');
      setDraft({
        teacherCode: '',
        fullName: '',
        email: '',
        phoneNumber: '',
        department: null,
        status: 'Đang làm việc',
      });
      setCreateFieldErrors({});
      setCreateOpen(false);
      await refetch();
    },
    onError: (error) => {
      setCreateFieldErrors(getFieldErrors(error));
      toast.error(getErrorMessage(error, 'Thêm giáo viên thất bại'));
    },
  });

  const update = useMutation({
    mutationFn: () =>
      editingTeacher
        ? teacherService.updateTeacher(editingTeacher.id, {
            teacherCode: editDraft.teacherCode.trim(),
            fullName: editDraft.fullName.trim(),
            email: editDraft.email.trim(),
            phoneNumber: editDraft.phoneNumber.trim() || null,
            department: editDraft.department.trim() || null,
            status: editDraft.status,
            academicYearId: editingTeacher.academicYearId ?? selectedAcademicYearId ?? '',
            branchId: editingTeacher.branchId ?? defaultBranchId,
          })
        : Promise.reject(new Error('Không có giáo viên để cập nhật')),
    onMutate: () => setEditFieldErrors({}),
    onSuccess: async () => {
      toast.success('Đã cập nhật giáo viên');
      setEditFieldErrors({});
      setEditingTeacher(null);
      await refetch();
    },
    onError: (error) => {
      setEditFieldErrors(getFieldErrors(error));
      toast.error(getErrorMessage(error, 'Cập nhật giáo viên thất bại'));
    },
  });

  const del = useMutation({
    mutationFn: (id: string) => teacherService.deleteTeacher(id),
    onSuccess: async () => {
      toast.success('Đã xóa giáo viên');
      await refetch();
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Xóa giáo viên thất bại'));
    },
  });

  const viewTeacher = useMutation({
    mutationFn: (id: string) => teacherService.getTeacherById(id),
    onSuccess: (teacher) => {
      setViewingTeacher(teacher);
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Không tải được chi tiết giáo viên'));
    },
  });

  const startEditTeacher = useMutation({
    mutationFn: (id: string) => teacherService.getTeacherById(id),
    onSuccess: (teacher) => {
      setEditingTeacher(teacher);
      setEditFieldErrors({});
      setEditDraft({
        teacherCode: teacher.teacherCode ?? '',
        fullName: teacher.fullName ?? '',
        email: teacher.email ?? '',
        phoneNumber: teacher.phoneNumber ?? '',
        department: teacher.department ?? '',
        status: teacher.status ?? 'Đang làm việc',
      });
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, 'Không tải được thông tin giáo viên'));
    },
  });

  const updateCreateField = (key: keyof TeacherDraft, value: string) => {
    setDraft((prev) => ({ ...prev, [key]: value }));
    setCreateFieldErrors((prev) => {
      if (!prev[key]) return prev;
      const next = { ...prev };
      delete next[key];
      return next;
    });
  };

  const updateEditField = (key: keyof TeacherDraft, value: string) => {
    setEditDraft((prev) => ({ ...prev, [key]: value }));
    setEditFieldErrors((prev) => {
      if (!prev[key]) return prev;
      const next = { ...prev };
      delete next[key];
      return next;
    });
  };

  const visibleTeacherStatus = useMemo(() => {
    return localizeStatus(viewingTeacher?.status ?? '');
  }, [viewingTeacher?.status]);

  const isInitialLoading = isLoading && !data;
  if (isInitialLoading) return <div>Đang tải...</div>;

  return (
    <div className="space-y-4">
      <div className="flex items-end justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold">Quản lý giáo viên</h2>
          <p className="text-sm text-muted-foreground">Quản lý thông tin và hồ sơ giáo viên</p>
        </div>
        <div className="flex items-center gap-2">
          <Dialog open={createOpen} onOpenChange={setCreateOpen}>
            <DialogTrigger asChild>
              <Button className="bg-black text-white hover:bg-black/90" disabled={!selectedAcademicYearId || !defaultBranchId}>
                + Thêm giáo viên
              </Button>
            </DialogTrigger>
            <DialogContent className="max-h-[85vh] max-w-2xl overflow-y-auto rounded-2xl bg-white">
              <DialogHeader>
                <DialogTitle className="text-lg font-semibold">Thêm giáo viên nhanh</DialogTitle>
                <p className="text-sm text-muted-foreground">
                  Nhập thông tin tối thiểu để tạo hồ sơ giáo viên
                </p>
              </DialogHeader>
              {!selectedAcademicYearId ? (
                <div className="text-sm text-red-500">Vui lòng chọn năm học ở topbar trước khi thêm giáo viên.</div>
              ) : null}
              {!defaultBranchId ? (
                <div className="text-sm text-red-500">Vui lòng chọn chi nhánh ở topbar trước khi thêm giáo viên.</div>
              ) : null}
              <div className="mt-2 grid grid-cols-2 gap-4">
                <Field
                  label="Mã giáo viên"
                  value={draft.teacherCode ?? ''}
                  error={createFieldErrors.teacherCode}
                  onChange={(v) => updateCreateField('teacherCode', v)}
                  placeholder="VD: GV001"
                />
                <Field
                  label="Họ và tên"
                  value={draft.fullName ?? ''}
                  error={createFieldErrors.fullName}
                  onChange={(v) => updateCreateField('fullName', v)}
                  placeholder="VD: Nguyễn Văn A"
                />
                <Field
                  label="Email đăng nhập App"
                  value={draft.email ?? ''}
                  error={createFieldErrors.email}
                  onChange={(v) => updateCreateField('email', v)}
                  placeholder="vd@domain.com"
                />
                <Field
                  label="Số điện thoại"
                  value={draft.phoneNumber ?? ''}
                  error={createFieldErrors.phoneNumber}
                  onChange={(v) => updateCreateField('phoneNumber', v)}
                  placeholder="0123456789"
                />
              </div>
              <div className="mt-4 flex justify-end gap-3">
                <Button variant="outline" className="bg-white" onClick={() => setCreateOpen(false)}>
                  Hủy
                </Button>
                <Button
                  className="bg-black text-white hover:bg-black/90 disabled:bg-gray-300"
                  disabled={create.isPending || !selectedAcademicYearId || !defaultBranchId}
                  onClick={() => create.mutate()}
                >
                  {create.isPending ? 'Đang thêm...' : 'Thêm giáo viên'}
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
                placeholder="Tìm kiếm giáo viên..."
              />
            </div>
          </div>
          <div className="space-y-1">
            <div className="text-sm font-medium">Tổ bộ môn</div>
            <Select value={department} onValueChange={setDepartment}>
              <SelectTrigger className="h-10 w-full bg-white">
                <SelectValue placeholder="Tất cả tổ" />
              </SelectTrigger>
              <SelectContent>
                {DEPARTMENT_OPTIONS.map((d) => (
                  <SelectItem key={d} value={d}>
                    {d}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
          <div className="space-y-1">
            <div className="text-sm font-medium">Trạng thái</div>
            <Select value={status} onValueChange={setStatus}>
              <SelectTrigger className="h-10 w-full bg-white">
                <SelectValue placeholder="Tất cả trạng thái" />
              </SelectTrigger>
              <SelectContent>
                {STATUS_OPTIONS.map((s) => (
                  <SelectItem key={s.value} value={s.value}>
                    {s.label}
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
                  <TableHead>Mã GV</TableHead>
                  <TableHead>Họ và tên</TableHead>
                  <TableHead>Email đăng nhập App</TableHead>
                  <TableHead>Số điện thoại</TableHead>
                  <TableHead>Tổ bộ môn</TableHead>
                  <TableHead className="w-[150px]">Thao tác</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {items.map((x) => (
                  <TableRow key={x.id}>
                    <TableCell className="font-medium">{x.teacherCode}</TableCell>
                    <TableCell>{x.fullName}</TableCell>
                    <TableCell>{x.email}</TableCell>
                    <TableCell>{x.phoneNumber ?? '-'}</TableCell>
                    <TableCell>{x.department ?? '-'}</TableCell>
                    <TableCell>
                      <div className="flex gap-2">
                        <Button
                          size="icon"
                          className="border border-black bg-white text-black"
                          onClick={() => viewTeacher.mutate(x.id)}
                          disabled={viewTeacher.isPending}
                        >
                          <Eye className="h-4 w-4" strokeWidth={2.5} />
                        </Button>
                        <Button
                          size="icon"
                          className="border border-black bg-white text-black"
                          onClick={() => startEditTeacher.mutate(x.id)}
                          disabled={startEditTeacher.isPending}
                        >
                          <SquarePen className="h-4 w-4" strokeWidth={2.5} />
                        </Button>
                        <Button
                          size="icon"
                          className="border border-black bg-white text-black"
                          onClick={() => del.mutate(x.id)}
                          disabled={del.isPending}
                        >
                          <Trash2 className="h-4 w-4" strokeWidth={2.5} />
                        </Button>
                      </div>
                    </TableCell>
                  </TableRow>
                ))}
                {items.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={6} className="text-center text-sm text-muted-foreground">
                      Chưa có dữ liệu
                    </TableCell>
                  </TableRow>
                ) : null}
              </TableBody>
            </Table>
          </CardContent>
        </Card>
      </div>

      <Dialog open={Boolean(viewingTeacher)} onOpenChange={(open) => !open && setViewingTeacher(null)}>
        <DialogContent className="max-h-[85vh] max-w-2xl overflow-y-auto rounded-2xl bg-white">
          <DialogHeader>
            <DialogTitle>Chi tiết giáo viên</DialogTitle>
          </DialogHeader>
          {viewingTeacher ? (
            <div className="grid grid-cols-2 gap-4 text-sm">
              <Info label="Mã giáo viên" value={viewingTeacher.teacherCode} />
              <Info label="Họ và tên" value={viewingTeacher.fullName} />
              <Info label="Email đăng nhập App" value={viewingTeacher.email} />
              <Info label="Số điện thoại" value={viewingTeacher.phoneNumber ?? '-'} />
              <Info label="Tổ bộ môn" value={viewingTeacher.department ?? '-'} />
              <Info label="Trạng thái" value={visibleTeacherStatus} />
            </div>
          ) : null}
        </DialogContent>
      </Dialog>

      <Dialog open={Boolean(editingTeacher)} onOpenChange={(open) => !open && setEditingTeacher(null)}>
        <DialogContent className="max-h-[85vh] max-w-2xl overflow-y-auto rounded-2xl bg-white">
          <DialogHeader>
            <DialogTitle>Chỉnh sửa giáo viên</DialogTitle>
          </DialogHeader>
          <div className="grid grid-cols-2 gap-4">
            <Field
              label="Mã giáo viên"
              value={editDraft.teacherCode}
              error={editFieldErrors.teacherCode}
              onChange={(v) => updateEditField('teacherCode', v)}
            />
            <Field
              label="Họ và tên"
              value={editDraft.fullName}
              error={editFieldErrors.fullName}
              onChange={(v) => updateEditField('fullName', v)}
            />
            <Field
              label="Email đăng nhập App"
              value={editDraft.email}
              error={editFieldErrors.email}
              onChange={(v) => updateEditField('email', v)}
            />
            <Field
              label="Số điện thoại"
              value={editDraft.phoneNumber}
              error={editFieldErrors.phoneNumber}
              onChange={(v) => updateEditField('phoneNumber', v)}
            />
            <Field
              label="Tổ bộ môn"
              value={editDraft.department}
              error={editFieldErrors.department}
              onChange={(v) => updateEditField('department', v)}
              placeholder="VD: Toán"
            />
              <div className="space-y-1">
                <div className="text-xs font-semibold text-muted-foreground">Trạng thái</div>
              <Select value={editDraft.status} onValueChange={(v) => updateEditField('status', v)}>
                <SelectTrigger className="h-10 w-full bg-white">
                  <SelectValue placeholder="Chọn trạng thái" />
                </SelectTrigger>
                <SelectContent>
                  {STATUS_OPTIONS.filter((item) => item.value !== 'Tất cả').map((item) => (
                    <SelectItem key={item.value} value={item.value}>
                      {item.label}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
              {editFieldErrors.status ? <div className="text-xs text-red-500">{editFieldErrors.status}</div> : null}
            </div>
          </div>
          <div className="mt-4 flex justify-end gap-3">
            <Button variant="outline" className="bg-white" onClick={() => setEditingTeacher(null)}>
              Hủy
            </Button>
            <Button
              className="bg-black text-white hover:bg-black/90 disabled:bg-gray-300"
              disabled={update.isPending}
              onClick={() => update.mutate()}
            >
              {update.isPending ? 'Đang cập nhật...' : 'Lưu thay đổi'}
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
  placeholder?: string;
  error?: string;
}) {
  return (
    <div className="space-y-1">
      <div className="text-xs font-semibold text-muted-foreground">{props.label}</div>
      <Input value={props.value} onChange={(e) => props.onChange(e.target.value)} placeholder={props.placeholder} />
      {props.error ? <div className="text-xs text-red-500">{props.error}</div> : null}
    </div>
  );
}

function Info(props: { label: string; value: string }) {
  return (
    <div>
      <div className="text-muted-foreground">{props.label}</div>
      <div className="font-medium">{props.value}</div>
    </div>
  );
}
