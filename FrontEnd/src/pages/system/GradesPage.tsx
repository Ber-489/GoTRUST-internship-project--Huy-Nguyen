import { useDeferredValue, useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { gradeService, type GradeLevel } from '@/services/gradeService';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { useGlobalSearch } from '@/contexts/global-search-context';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { ConfirmActionDialog } from '@/components/common/ConfirmActionDialog';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { SquarePen, Trash2 } from 'lucide-react';

/**
 * "Quản lý khối học" screen.
 */
export function GradesPage() {
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();
  const { globalSearch } = useGlobalSearch();
  const [q, setQ] = useState('');
  const [status, setStatus] = useState('Tất cả');
  const [pageNumber, setPageNumber] = useState(1);
  const [goToPage, setGoToPage] = useState('1');
  const [editingId, setEditingId] = useState<string | null>(null);
  const pageSize = 9;
  const deferredQ = useDeferredValue(globalSearch.trim() || q.trim());
  const { data, refetch, isLoading } = useQuery({
    queryKey: ['grades', deferredQ, status, pageNumber, selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      gradeService.getGrades({
        q: deferredQ,
        status,
        pageNumber,
        pageSize,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: selectedBranchId ?? undefined,
      }),
  });

  const items = data?.items ?? [];
  const totalPages = data?.totalPages ?? 1;
  const hasPrevious = data?.hasPrevious ?? false;
  const hasNext = data?.hasNext ?? false;

  const isInitialLoading = isLoading && !data;

  const [draft, setDraft] = useState<Partial<GradeLevel>>({ name: '', description: '', status: 'Hoạt động' });
  const [open, setOpen] = useState(false);
  const getErrorMessage = (error: unknown, fallback: string) => {
    if (!(error instanceof AxiosError)) return fallback;

    const data = error.response?.data as
      | { detail?: string; message?: string; errors?: Record<string, string[]> }
      | undefined;

    const fieldErrors = data?.errors
      ? Object.values(data.errors).flat().filter(Boolean)
      : [];

    return fieldErrors[0] ?? data?.detail ?? data?.message ?? fallback;
  };

  const resetDraft = () => {
    setDraft({ name: '', description: '', status: 'Hoạt động' });
    setEditingId(null);
  };

  const create = useMutation({
    mutationFn: () =>
      gradeService.createGrade({
        ...draft,
        academicYearId: selectedAcademicYearId ?? '',
        branchId: selectedBranchId ?? '',
      }),
    onSuccess: async () => {
      toast.success('Đã thêm khối');
      resetDraft();
      setQ('');
      setStatus('Tất cả');
      setPageNumber(1);
      setGoToPage('1');
      await refetch();
      setOpen(false);
    },
    onError: (e) => {
      toast.error(getErrorMessage(e, 'Thêm thất bại'));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const update = useMutation({
    mutationFn: () =>
      gradeService.updateGrade(editingId!, {
        ...draft,
        academicYearId: selectedAcademicYearId ?? '',
        branchId: selectedBranchId ?? '',
      }),
    onSuccess: async () => {
      toast.success('Đã cập nhật khối');
      resetDraft();
      await refetch();
      setOpen(false);
    },
    onError: (e) => {
      toast.error(getErrorMessage(e, 'Cập nhật thất bại'));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const del = useMutation({
    mutationFn: (id: string) => gradeService.deleteGrade(id),
    onSuccess: async () => {
      toast.success('Đã xóa');
      const isDeletingLastItemOnPage = items.length === 1 && pageNumber > 1;
      if (isDeletingLastItemOnPage) {
        const nextPage = pageNumber - 1;
        setPageNumber(nextPage);
        setGoToPage(String(nextPage));
      }
      await refetch();
    },
    onError: (e) => {
      toast.error(getErrorMessage(e, 'Xóa thất bại'));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const visiblePages = Array.from(
    { length: totalPages },
    (_, index) => index + 1,
  ).slice(Math.max(0, pageNumber - 2), Math.max(0, pageNumber - 2) + 3);

  return (
    <div className="space-y-4">
      <div className="flex items-end justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold">Quản lý khối học</h2>
          <p className="text-sm text-muted-foreground">Quản lý thông tin khối học trong hệ thống</p>
        </div>

        <div className="flex items-center gap-2">
          <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
              <Button
                className="bg-black text-white hover:bg-black/90"
                onClick={() => {
                  resetDraft();
                  setOpen(true);
                }}
                disabled={!selectedAcademicYearId || !selectedBranchId}
              >
                + Thêm khối học
              </Button>
            </DialogTrigger>
            <DialogContent>
              <DialogHeader>
                <DialogTitle>{editingId ? 'Cập nhật khối học' : 'Thêm khối học mới'}</DialogTitle>
              </DialogHeader>
              <div className="space-y-4">
                {!selectedBranchId ? <div className="text-sm text-red-500">Vui lòng chọn trường ở topbar trước khi khai báo khối học.</div> : null}
                {!selectedAcademicYearId ? <div className="text-sm text-red-500">Vui lòng chọn năm học ở topbar trước khi khai báo khối học.</div> : null}
                <div>
                  <div className="text-sm font-medium">Tên khối*</div>
                  <Input
                    placeholder="Nhập tên khối học"
                    value={draft.name ?? ''}
                    onChange={(e) => setDraft((p) => ({ ...p, name: e.target.value }))}
                  />
                </div>

                <div>
                  <div className="text-sm font-medium">Mô tả</div>
                  <textarea
                    className="w-full border rounded-md p-2 text-sm"
                    placeholder="Nhập mô tả khối học"
                    value={draft.description ?? ''}
                    onChange={(e) => setDraft((p) => ({ ...p, description: e.target.value }))}
                    maxLength={500}
                  />
                  <div className="text-xs text-right text-muted-foreground">
                    {(draft.description ?? '').length}/500 ký tự
                  </div>
                </div>

                <div>
                  <div className="text-sm font-medium">Trạng thái</div>
                  <Select
                    value={draft.status}
                    onValueChange={(value) => setDraft((p) => ({ ...p, status: value as any }))}
                  >
                    <SelectTrigger className="h-10 w-full bg-white">
                      <SelectValue placeholder="Chọn trạng thái" />
                    </SelectTrigger>
                    <SelectContent className="bg-white">
                      <SelectItem value="Hoạt động">Hoạt động</SelectItem>
                      <SelectItem value="Không hoạt động">Không hoạt động</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                <div className="flex justify-end gap-2">
                  <Button
                    variant="outline"
                    onClick={() => {
                      resetDraft();
                      setOpen(false);
                    }}
                  >
                    Huỷ
                  </Button>
                  <Button
                    className="bg-black text-white"
                    onClick={() => editingId ? update.mutate() : create.mutate()}
                    disabled={create.isPending || update.isPending || !selectedAcademicYearId || !selectedBranchId}
                  >
                    {create.isPending || update.isPending
                      ? 'Đang lưu...'
                      : editingId
                        ? 'Lưu thay đổi'
                        : 'Thêm mới'}
                  </Button>
                </div>
              </div>
            </DialogContent>
          </Dialog>
        </div>
      </div>

      <Card className="border-0 !ring-0 bg-white shadow-sm">
        <CardHeader className="pb-4">
          <CardTitle>Bộ lọc</CardTitle>
        </CardHeader>
        <CardContent className="grid grid-cols-2 gap-6 items-end">
          <div className="space-y-1">
            <div className="text-sm font-medium">Tìm kiếm</div>
            <Input
              value={q}
              onChange={(e) => {
                setQ(e.target.value);
                setPageNumber(1);
                setGoToPage('1');
              }}
              placeholder="Tìm theo tên khối"
              className="bg-white h-10"
            />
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
                <SelectValue placeholder="Chọn trạng thái" />
              </SelectTrigger>
              <SelectContent className="bg-white">
                <SelectItem value="Tất cả">Tất cả</SelectItem>
                <SelectItem value="Hoạt động">Hoạt động</SelectItem>
                <SelectItem value="Không hoạt động">Không hoạt động</SelectItem>
              </SelectContent>
            </Select>
          </div>
        </CardContent>
      </Card>

      <div className="grid grid-cols-3 gap-4">
        {isInitialLoading && (
          <Card className="col-span-3 border-0 bg-white p-10 text-center shadow-sm">
            <div className="text-sm text-muted-foreground">Đang tải dữ liệu...</div>
          </Card>
        )}
        {items.length === 0 ? (
          <Card className="col-span-3 border-0 bg-white p-10 text-center shadow-sm">
            <div className="text-lg font-semibold">Chưa có khối học nào</div>
            <div className="mt-2 text-sm text-muted-foreground">
              Không tìm thấy dữ liệu phù hợp với bộ lọc hiện tại.
            </div>
          </Card>
        ) : (
          items.map((x) => (
            <Card key={x.id} className="p-4 space-y-3 bg-white border-0 shadow-sm">
              <div className="flex justify-between items-start">
                <div className="font-semibold text-lg">{x.name}</div>
                <div className="flex gap-2">
                  <Button
                    size="icon"
                    variant="ghost"
                    className="text-blue-500 focus-visible:ring-0 focus-visible:ring-offset-0"
                    onClick={() => {
                      setEditingId(x.id);
                      setDraft({
                        name: x.name,
                        description: x.description ?? '',
                        status: x.status,
                      });
                      setOpen(true);
                    }}
                  >
                    <SquarePen className="h-5 w-5 text-blue-500" />
                  </Button>
                  <ConfirmActionDialog
                    title="Xóa khối học"
                    description={`Bạn có chắc chắn muốn xóa khối học "${x.name}"?`}
                    confirmLabel="Xóa khối học"
                    isPending={del.isPending}
                    onConfirm={() => del.mutate(x.id)}
                  >
                    <Button
                      size="icon"
                      variant="ghost"
                      className="text-red-500 focus-visible:ring-0 focus-visible:ring-offset-0"
                    >
                      <Trash2 className="h-5 w-5 text-red-500" />
                    </Button>
                  </ConfirmActionDialog>
                </div>
              </div>

              <div className="text-sm text-muted-foreground">
                {x.description || '-'}
              </div>

              <div className="flex justify-between items-center">
                <div className="text-sm">Trạng thái:</div>
                <div className="px-3 py-1 text-xs bg-black text-white rounded-full">
                  {x.status}
                </div>
              </div>
            </Card>
          ))
        )}
      </div>

      {/* Pagination */}
      <div className="flex items-center justify-end gap-2 pt-2">
        <button
          className="px-3 py-1 border border-gray-300 bg-white text-black rounded-md disabled:opacity-50"
          onClick={() => {
            if (hasPrevious) {
              const nextPage = pageNumber - 1;
              setPageNumber(nextPage);
              setGoToPage(String(nextPage));
            }
          }}
          disabled={!hasPrevious}
        >
          Trước
        </button>

        {visiblePages.map((page) => (
          <button
            key={page}
            className={page === pageNumber
              ? 'px-3 py-1 bg-black text-white rounded-md'
              : 'px-3 py-1 border border-gray-300 bg-white text-black rounded-md'}
            onClick={() => {
              setPageNumber(page);
              setGoToPage(String(page));
            }}
          >
            {page}
          </button>
        ))}

        <button
          className="px-3 py-1 border border-gray-300 bg-white text-black rounded-md disabled:opacity-50"
          onClick={() => {
            if (hasNext) {
              const nextPage = pageNumber + 1;
              setPageNumber(nextPage);
              setGoToPage(String(nextPage));
            }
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
            const targetPage = Number(goToPage);
            if (!Number.isInteger(targetPage) || targetPage < 1 || targetPage > totalPages) {
              return;
            }
            setPageNumber(targetPage);
            setGoToPage(String(targetPage));
          }}
          className="w-16 h-8 border border-gray-300 rounded-md px-2"
        />
      </div>
    </div>
  );
}
