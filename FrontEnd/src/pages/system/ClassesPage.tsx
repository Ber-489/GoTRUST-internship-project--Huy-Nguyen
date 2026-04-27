import { useDeferredValue, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useMutation, useQuery } from "@tanstack/react-query";
import { AxiosError } from "axios";
import { toast } from "sonner";
import { classService, type ClassRoom } from "@/services/classService";
import { gradeService, type GradeLevel } from "@/services/gradeService";
import { teacherService } from "@/services/teacherService";
import { useAcademicYear } from "@/contexts/academic-year-context";
import { useGlobalSearch } from "@/contexts/global-search-context";
import { useBranchScope } from "@/contexts/branch-scope-context";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { ConfirmActionDialog } from "@/components/common/ConfirmActionDialog";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  SquarePen,
  Trash2,
  School as SchoolIcon,
  Search,
  Upload,
} from "lucide-react";

import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";

function getGradeSortKey(gradeName: unknown): { hasNumber: boolean; number: number; raw: string } {
  const raw = typeof gradeName === "string" ? gradeName : "";
  const match = raw.match(/\d+/);
  const number = match ? Number(match[0]) : Number.NaN;
  return { hasNumber: Number.isFinite(number), number: Number.isFinite(number) ? number : 0, raw };
}

export function ClassesPage() {
  const [q, setQ] = useState("");
  const [gradeId, setGradeId] = useState("");
  const [editOpen, setEditOpen] = useState(false);
  const [editingClass, setEditingClass] = useState<ClassRoom | null>(null);
  const navigate = useNavigate();
  const { selectedAcademicYearId } = useAcademicYear();
  const { globalSearch } = useGlobalSearch();
  const { selectedBranchId } = useBranchScope();
  const branchFilterId = selectedBranchId || undefined;
  const searchTerm = useDeferredValue(globalSearch.trim() || q.trim());

  const getErrorMessage = (error: unknown, fallback: string) => {
    if (!(error instanceof AxiosError)) return fallback;
    const data = error.response?.data as
      | { detail?: string; message?: string }
      | undefined;
    return data?.detail ?? data?.message ?? fallback;
  };

  const openEditDialog = (item: ClassRoom) => {
    setEditingClass(item);
    setEditOpen(true);
  };

  const { data, refetch, isLoading } = useQuery({
    queryKey: ["classes", searchTerm, gradeId, selectedAcademicYearId, branchFilterId],
    queryFn: () =>
      classService.getClasses({
        q: searchTerm,
        gradeId: gradeId || undefined,
        academicYearId: selectedAcademicYearId || undefined,
        branchId: branchFilterId,
        pageNumber: 1,
        pageSize: 100,
      }),
  });

  const { data: gradeData } = useQuery({
    queryKey: ["grades", "classes-filter", selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      gradeService.getGrades({
        pageNumber: 1,
        pageSize: 100,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: selectedBranchId ?? undefined,
      }),
  });

  const items = useMemo(() => {
    const next = [...(data?.items ?? [])];
    next.sort((a: ClassRoom, b: ClassRoom) => {
      const ka = getGradeSortKey(a.name);
      const kb = getGradeSortKey(b.name);

      if (ka.hasNumber && kb.hasNumber && ka.number !== kb.number) return ka.number - kb.number;
      if (ka.hasNumber !== kb.hasNumber) return ka.hasNumber ? -1 : 1;
      return ka.raw.localeCompare(kb.raw, "vi", { numeric: true, sensitivity: "base" });
    });
    return next;
  }, [data?.items]);
  const grades = useMemo(() => {
    const next = [...(gradeData?.items ?? [])];
    next.sort((a: GradeLevel, b: GradeLevel) => {
      const ka = getGradeSortKey(a.name);
      const kb = getGradeSortKey(b.name);

      if (ka.hasNumber && kb.hasNumber && ka.number !== kb.number) return ka.number - kb.number;
      if (ka.hasNumber !== kb.hasNumber) return ka.hasNumber ? -1 : 1;
      return ka.raw.localeCompare(kb.raw, "vi", { numeric: true, sensitivity: "base" });
    });
    return next;
  }, [gradeData]);
  const isInitialLoading = isLoading && !data;
  const { data: teachers = [] } = useQuery({
    queryKey: ["teachers", "classes-page", selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      teacherService.getTeachers({
        academicYearId: selectedAcademicYearId || undefined,
        branchId: selectedBranchId || undefined,
      }),
  });

  const update = useMutation({
    mutationFn: () =>
      editingClass
        ? classService.updateClass(editingClass.id, {
            name: String(editingClass.name ?? "").trim(),
            code: String(editingClass.code ?? "").trim(),
            grade: Number.parseInt(String(editingClass.grade ?? ""), 10),
            branchId: String(editingClass.branchId ?? ""),
            homeroomTeacherId: editingClass.homeroomTeacherId ?? null,
          })
        : Promise.reject(new Error("Không có lớp học để cập nhật")),
    onSuccess: async () => {
      toast.success("Đã cập nhật lớp học");
      setEditOpen(false);
      setEditingClass(null);
      await refetch();
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, "Cập nhật lớp học thất bại"));
    },
  });

  const del = useMutation({
    mutationFn: (id: string) => classService.deleteClass(id),
    onSuccess: async () => {
      toast.success("Đã xóa lớp học");
      await refetch();
    },
    onError: (error) => {
      toast.error(getErrorMessage(error, "Xóa lớp học thất bại"));
    },
  });

  return (
    <div className="space-y-4">
      <div className="flex items-end justify-between">
        <div>
          <h2 className="text-2xl font-bold">Khai báo lớp học</h2>
          <p className="text-sm text-muted-foreground">
            Quản lý danh sách lớp học và thông tin giáo viên chủ nhiệm
          </p>
        </div>

        <div className="flex items-center gap-2">
          <Button
            variant="outline"
            className="bg-white text-black flex items-center gap-2"
            onClick={() => navigate("/app/classes/import-csv")}
          >
            <Upload className="h-4 w-4" />
            Import CSV
          </Button>
          <Button
            className="bg-black text-white flex items-center gap-2"
            onClick={() => navigate("/app/classes/create")}
          >
            <SchoolIcon className="h-4 w-4" />
            Khai báo lớp học
          </Button>
        </div>
      </div>

      <Card className="border-0 bg-white shadow-sm">
        <CardHeader>
          <CardTitle>Bộ lọc</CardTitle>
        </CardHeader>
        <CardContent className="grid grid-cols-2 gap-6">
          <div>
            <div className="text-sm font-medium">Tìm kiếm</div>
            <div className="relative mt-1">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-400" />
              <Input
                className="pl-9"
                value={q}
                onChange={(e) => setQ(e.target.value)}
                placeholder="Tên lớp, mã lớp..."
              />
            </div>
          </div>

          <div>
            <div className="text-sm font-medium">Khối lớp</div>
            <Select
              value={gradeId || "__all__"}
              onValueChange={(value) =>
                setGradeId(value === "__all__" ? "" : value)
              }
            >
              <SelectTrigger className="mt-1 h-10 w-full bg-white">
                <SelectValue placeholder="Tất cả khối" />
              </SelectTrigger>
              <SelectContent className="bg-white">
                <SelectItem value="__all__">Tất cả khối</SelectItem>
                {grades.map((grade) => (
                  <SelectItem key={grade.id} value={grade.id}>
                    {grade.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>
        </CardContent>
      </Card>

      <div className="grid grid-cols-3 gap-4">
        {isInitialLoading && (
          <Card className="col-span-3 p-10 text-center bg-white">
            Đang tải dữ liệu...
          </Card>
        )}

        {!isInitialLoading && items.length === 0 ? (
          <Card className="col-span-3 p-10 text-center bg-white">
            Chưa có lớp học nào
          </Card>
        ) : (
          items.map((x) => (
            <Card key={x.id} className="p-4 bg-white shadow-sm rounded-2xl">
              <div className="flex items-start gap-3">
                <SchoolIcon className="h-8 w-8 text-blue-500 mt-1" />
                <div>
                  <div className="font-semibold text-base">{x.name}</div>
                  <div className="text-xs text-muted-foreground">
                    Khối {x.grade} - {x.code}
                  </div>
                </div>
              </div>

              <div className="flex justify-between text-sm mt-3">
                <div className="text-muted-foreground">Mã lớp:</div>
                <div className="font-medium">{x.code}</div>
              </div>

              <div className="flex justify-between text-sm mt-1">
                <div className="text-muted-foreground">Chi nhánh:</div>
                <div className="text-right font-medium">
                  {x.branchName ?? "-"}
                </div>
              </div>

              <div className="grid grid-cols-2 gap-2 mt-4">
                <Button
                  variant="outline"
                  className="flex items-center justify-center gap-2"
                  onClick={() => openEditDialog(x)}
                >
                  <SquarePen className="h-4 w-4 text-blue-500" />
                  Sửa
                </Button>

                <ConfirmActionDialog
                  title="Xóa lớp học"
                  description={`Bạn có chắc chắn muốn xóa lớp học "${x.name}"?`}
                  confirmLabel="Xóa lớp học"
                  isPending={del.isPending}
                  onConfirm={() => del.mutate(x.id)}
                >
                  <Button
                    variant="outline"
                    className="flex items-center justify-center gap-2"
                  >
                    <Trash2 className="h-4 w-4 text-red-500" />
                    Xóa
                  </Button>
                </ConfirmActionDialog>
              </div>
            </Card>
          ))
        )}
      </div>
      <Dialog open={editOpen} onOpenChange={setEditOpen}>
        <DialogContent className="sm:max-w-[600px] bg-white">
          <DialogHeader>
            <DialogTitle>Chỉnh sửa lớp học</DialogTitle>
          </DialogHeader>

          {editingClass && (
            <div className="grid grid-cols-2 gap-4 mt-2">
              <div>
                <div className="text-sm font-medium">Tên lớp</div>
                <Input
                  value={editingClass.name}
                  onChange={(e) =>
                    setEditingClass({ ...editingClass, name: e.target.value })
                  }
                  className="mt-1"
                />
              </div>

              <div>
                <div className="text-sm font-medium">Mã lớp</div>
                <Input
                  value={editingClass.code}
                  onChange={(e) =>
                    setEditingClass({ ...editingClass, code: e.target.value })
                  }
                  className="mt-1"
                />
              </div>

              <div>
                <div className="text-sm font-medium">Khối lớp</div>
                <Input
                  type="number"
                  value={editingClass.grade}
                  onChange={(e) =>
                    setEditingClass({ ...editingClass, grade: Number(e.target.value) })
                  }
                  className="mt-1"
                />
              </div>

              <div>
                <div className="text-sm font-medium">Giáo viên chủ nhiệm</div>
                <Select
                  value={editingClass.homeroomTeacherId ?? "__empty__"}
                  onValueChange={(value) =>
                    setEditingClass({
                      ...editingClass,
                      homeroomTeacherId: value === "__empty__" ? null : value,
                    })
                  }
                >
                  <SelectTrigger className="mt-1 h-10 w-full bg-white">
                    <SelectValue placeholder="Chọn giáo viên chủ nhiệm" />
                  </SelectTrigger>
                  <SelectContent className="bg-white">
                    <SelectItem value="__empty__">Chọn giáo viên chủ nhiệm</SelectItem>
                    {teachers.map((teacher) => (
                      <SelectItem key={teacher.id} value={teacher.id}>
                        {teacher.fullName}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <div className="col-span-2 flex justify-end gap-2 mt-4">
                <Button variant="outline" onClick={() => setEditOpen(false)}>
                  Hủy
                </Button>
                <Button
                  className="bg-black text-white"
                  disabled={update.isPending}
                  onClick={() => update.mutate()}
                >
                  {update.isPending ? "Đang lưu..." : "Lưu"}
                </Button>
              </div>
            </div>
          )}
        </DialogContent>
      </Dialog>
    </div>
  );
}
