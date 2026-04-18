import { useMemo, useState } from 'react';
import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';
import { academicYearService, type AcademicYear } from '@/services/academicYearService';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { ConfirmActionDialog } from '@/components/common/ConfirmActionDialog';
import { DatePickerInput } from '@/components/common/DatePickerInput';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { SquarePen, Trash2, Calendar } from 'lucide-react';

/**
 * "Khai báo năm học" screen:
 * - Search
 * - Add/Edit/Delete academic year
 */
export function AcademicYearsPage() {
  const { selectedBranchId } = useBranchScope();
  const [q, setQ] = useState('');
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingId, setEditingId] = useState<string | null>(null);
  const queryClient = useQueryClient();
  const { data, refetch, isLoading } = useQuery({
    queryKey: ['academicYears', q, selectedBranchId],
    queryFn: () => academicYearService.getAcademicYears({ q, schoolId: selectedBranchId || undefined }),
    placeholderData: keepPreviousData,
  });
  const items = data ?? [];
  const isInitialLoading = isLoading && !data;

  const [draft, setDraft] = useState<Partial<AcademicYear>>({
    name: '',
    description: '',
    startDate: '2025-09-05',
    endDate: '2026-05-31',
    isCurrent: false,
  });

  const create = useMutation({
    mutationFn: () => academicYearService.createAcademicYear({ ...draft, schoolId: selectedBranchId || '' }),
    onSuccess: async () => {
      toast.success('Đã thêm năm học');
      resetDraft();
      setDialogOpen(false);
      await queryClient.invalidateQueries({ queryKey: ['academicYears'] });
      await queryClient.invalidateQueries({ queryKey: ['topbar-academic-years'] });
      await refetch();
    },
    onError: (e) => {
      toast.error('Thêm thất bại');
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const update = useMutation({
    mutationFn: () => academicYearService.updateAcademicYear(editingId!, { ...draft, schoolId: selectedBranchId || '' }),
    onSuccess: async () => {
      toast.success('Đã cập nhật năm học');
      resetDraft();
      setDialogOpen(false);
      await queryClient.invalidateQueries({ queryKey: ['academicYears'] });
      await queryClient.invalidateQueries({ queryKey: ['topbar-academic-years'] });
      await refetch();
    },
    onError: (e) => {
      toast.error('Cập nhật thất bại');
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const del = useMutation({
    mutationFn: (id: string) => academicYearService.deleteAcademicYear(id),
    onSuccess: async () => {
      toast.success('Đã xóa');
      await queryClient.invalidateQueries({ queryKey: ['academicYears'] });
      await queryClient.invalidateQueries({ queryKey: ['topbar-academic-years'] });
      await refetch();
    },
    onError: (e) => {
      toast.error('Xóa thất bại');
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const header = useMemo(() => ({ title: 'Khai báo năm học', desc: 'Quản lý thông tin các năm học và học kỳ' }), []);

  function resetDraft() {
    setEditingId(null);
    setDraft({
      name: '',
      description: '',
      startDate: '2025-09-05',
      endDate: '2026-05-31',
      isCurrent: false,
    });
  }

  function openCreateDialog() {
    resetDraft();
    setDialogOpen(true);
  }

  function openEditDialog(item: AcademicYear) {
    setEditingId(item.id);
    setDraft(item);
    setDialogOpen(true);
  }

  if (isInitialLoading) return <div>Đang tải...</div>;

  return (
    <div className="space-y-4">
      {/* Header + actions */}
      <div className="flex items-end justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold">{header.title}</h2>
          <p className="text-sm text-muted-foreground">{header.desc}</p>
        </div>

        <div className="flex items-center gap-2">
          <Input
            value={q}
            onChange={(e) => setQ(e.target.value)}
            placeholder="Tìm kiếm năm học..."
          />
          <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
            <DialogTrigger asChild>
              <Button
                className="bg-black text-white hover:bg-black/90"
                onClick={openCreateDialog}
                disabled={!selectedBranchId}
              >
                + Thêm năm học
              </Button>
            </DialogTrigger>
            <DialogContent className="bg-white">
              <DialogHeader>
                <DialogTitle>
                  {editingId ? "Cập nhật năm học" : "Thêm năm học mới"}
                </DialogTitle>
              </DialogHeader>
              <div className="space-y-3">
                {!selectedBranchId ? (
                  <div className="text-sm text-red-500">Vui lòng chọn trường ở topbar trước khi khai báo năm học.</div>
                ) : null}
                <Field
                  label="Tên năm học"
                  value={draft.name ?? ""}
                  onChange={(v) => setDraft((p) => ({ ...p, name: v }))}
                  placeholder="VD: 2024-2025"
                />
                <Field
                  label="Mô tả"
                  value={draft.description ?? ""}
                  onChange={(v) => setDraft((p) => ({ ...p, description: v }))}
                  placeholder="VD: Năm học hiện tại"
                />
                <div className="grid grid-cols-2 gap-2">
                  <Field
                    label="Ngày bắt đầu"
                    value={draft.startDate ?? ""}
                    onChange={(v) => setDraft((p) => ({ ...p, startDate: v }))}
                    type="date"
                  />
                  <Field
                    label="Ngày kết thúc"
                    value={draft.endDate ?? ""}
                    onChange={(v) => setDraft((p) => ({ ...p, endDate: v }))}
                    type="date"
                  />
                </div>
                <div className="flex gap-2 pt-2">
                  <Button
                    className="flex-1 bg-black text-white hover:bg-black/90"
                    onClick={() =>
                      editingId ? update.mutate() : create.mutate()
                    }
                    disabled={create.isPending || update.isPending || !selectedBranchId}
                  >
                    {create.isPending || update.isPending
                      ? "Đang lưu..."
                      : editingId
                        ? "Lưu thay đổi"
                        : "Thêm mới"}
                  </Button>

                  <Button
                    variant="outline"
                    className="flex-1 bg-white text-black"
                    onClick={() => {
                      setDialogOpen(false);
                      resetDraft();
                    }}
                  >
                    Huỷ
                  </Button>
                </div>
              </div>
            </DialogContent>
          </Dialog>
        </div>
      </div>

      {/* Card grid 2 columns */}
      <Card>
        <CardHeader>
          <CardTitle>Danh sách năm học</CardTitle>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-2 gap-4">
            {items.map((x) => (
              <div
                key={x.id}
                className="rounded-xl border bg-white p-4 shadow-sm space-y-3"
              >
                {/* Row 1: actions */}
                <div className="flex justify-end gap-2">
                  <Button
                    variant="ghost"
                    size="icon"
                    className="text-blue-500 hover:text-blue-600"
                    onClick={() => openEditDialog(x)}
                  >
                    <SquarePen className="h-12 w-12 text-blue-500 hover:text-blue-600 cursor-pointer" />
                  </Button>
                  <ConfirmActionDialog
                    title="Xóa năm học"
                    description={`Bạn có chắc chắn muốn xóa năm học "${x.name}"?`}
                    confirmLabel="Xóa năm học"
                    isPending={del.isPending}
                    onConfirm={() => del.mutate(x.id)}
                  >
                    <Button
                      variant="ghost"
                      size="icon"
                      className="text-red-500 hover:text-red-600"
                      disabled={del.isPending}
                    >
                      <Trash2 className="h-12 w-12 text-red-500 hover:text-red-600" />
                    </Button>
                  </ConfirmActionDialog>
                </div>

                {/* Row 2: title */}
                <div className="flex items-center gap-2 font-semibold">
                  <div className="flex items-center justify-center h-12 w-12 rounded-lg border bg-blue-100">
                    <Calendar className="h-7 w-7 text-blue-500" />
                  </div>
                  <span className="text-lg font-semibold">{x.name}</span>
                </div>

                {/* Row 3: time */}
                <div className="flex justify-between text-sm text-muted-foreground">
                  <span>Thời gian:</span>
                  <span>
                    {x.startDate} - {x.endDate}
                  </span>
                </div>

                <div className="border-t" />

                {/* Row 4 */}
                <div className="text-sm font-medium">Các học kỳ</div>

                {/* Row 5 */}
                <div className="flex justify-center">
                  <Calendar className="h-10 w-10 text-gray-500" />
                </div>

                {/* Row 6 */}
                <div className="text-center text-sm text-gray-500">
                  Chưa có học kì nào
                </div>

                {/* Row 7 */}
                <div className="flex justify-center pb-7">
                  <Button variant="outline" size="sm">
                    + Thêm học kỳ
                  </Button>
                </div>
              </div>
            ))}

            {items.length === 0 && (
              <div className="col-span-2 text-center text-sm text-muted-foreground">
                Chưa có dữ liệu
              </div>
            )}
          </div>
        </CardContent>
      </Card>
    </div>
  );
}

function Field(props: { label: string; value: string; onChange: (v: string) => void; type?: string; placeholder?: string }) {
  return (
    <div className="space-y-1">
      <div className="text-xs font-semibold text-muted-foreground">{props.label}</div>
      {props.type === 'date' ? (
        <DatePickerInput value={props.value} onChange={props.onChange} placeholder={props.placeholder ?? 'Chọn ngày'} />
      ) : (
        <Input
          className="bg-white"
          value={props.value}
          onChange={(e) => props.onChange(e.target.value)}
          type={props.type}
          placeholder={props.placeholder}
        />
      )}
    </div>
  );
}
