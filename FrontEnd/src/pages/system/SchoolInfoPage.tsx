import { useMemo, useState } from "react";
import { useMutation, useQuery } from "@tanstack/react-query";
import { AxiosError } from "axios";
import { toast } from "sonner";
import { useAcademicYear } from "@/contexts/academic-year-context";
import { useBranchScope } from "@/contexts/branch-scope-context";
import {
  schoolService,
  type Branch,
  type School,
} from "@/services/schoolService";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import { ConfirmActionDialog } from "@/components/common/ConfirmActionDialog";
import { cn } from "@/lib/utils";
import {
  MapPin,
  SquarePen,
  Phone,
  Save,
  School as SchoolIcon,
  Trash2,
} from "lucide-react";

type FieldErrors = Record<string, string>;

const SCHOOL_TYPE_OPTIONS = [
  "Công lập",
  "Tư thục",
  "Dân lập",
  "Quốc tế",
  "Song ngữ",
];

const SCHOOL_LEVEL_OPTIONS = [
  "Mầm non",
  "Tiểu học",
  "THCS",
  "THPT",
  "Liên cấp",
];

/**
 * "Hệ thống > Thông tin nhà trường"
 * - Trường chính: hồ sơ tenant (School); cơ sở: mọi Branch gồm trụ sở + chi nhánh.
 */
export function SchoolInfoPage() {
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();
  const { data, refetch, isLoading } = useQuery({
    queryKey: ["school", "info-page", selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      schoolService.getSchoolInfo({
        branchId: selectedBranchId || undefined,
        academicYearId: selectedAcademicYearId,
      }),
  });

  const school = data?.school;
  const branches = data?.branches ?? [];

  const [edit, setEdit] = useState<Partial<School>>({});
  const [isEditingMain, setIsEditingMain] = useState(false);
  const [mainFieldErrors, setMainFieldErrors] = useState<FieldErrors>({});

  const getErrorMessage = (e: unknown, fallback: string) => {
    if (!(e instanceof AxiosError)) return fallback;

    const data = e.response?.data as
      | { detail?: string; message?: string; errors?: Record<string, string[]> }
      | undefined;

    const fieldErrors = data?.errors
      ? Object.values(data.errors).flat().filter(Boolean)
      : [];

    return fieldErrors[0] ?? data?.detail ?? data?.message ?? fallback;
  };

  const getFieldErrors = (
    e: unknown,
    kind: "school" | "branch",
  ): FieldErrors => {
    if (!(e instanceof AxiosError)) return {};

    const data = e.response?.data as
      | { errors?: Record<string, string[]> }
      | undefined;

    if (!data?.errors) return {};

    const keyMap: Record<string, string> =
      kind === "school"
        ? {
            Name: "name",
            Code: "code",
            Type: "schoolType",
            SchoolType: "schoolType",
            Level: "level",
            Address: "address",
            PhoneNumber: "phoneNumber",
            Email: "email",
            TaxCode: "taxCode",
            Website: "website",
            PrincipalName: "principalName",
          }
        : {
            Name: "name",
            Code: "code",
            Type: "branchType",
            BranchType: "branchType",
            Level: "level",
            Address: "address",
            PhoneNumber: "phoneNumber",
            Email: "email",
            TaxCode: "taxCode",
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

  const save = useMutation({
    mutationFn: () => {
      if (!school) {
        throw new Error("Chưa có dữ liệu trường");
      }

      const payload: School = {
        ...school,
        ...edit,
      };

      return schoolService.updateSchoolInfo(payload);
    },
    onMutate: () => setMainFieldErrors({}),
    onSuccess: async () => {
      toast.success("Đã lưu");
      setEdit({});
      setMainFieldErrors({});
      setIsEditingMain(false);
      await refetch();
    },
    onError: (e) => {
      setMainFieldErrors(getFieldErrors(e, "school"));
      toast.error(getErrorMessage(e, "Lưu thất bại"));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const [branchDraft, setBranchDraft] = useState<Partial<Branch>>({});
  const [branchDialogOpen, setBranchDialogOpen] = useState(false);
  const [editingBranchId, setEditingBranchId] = useState<string | null>(null);
  const [branchFieldErrors, setBranchFieldErrors] = useState<FieldErrors>({});
  const addBranch = useMutation({
    mutationFn: () =>
      editingBranchId
        ? schoolService.updateBranch(editingBranchId, branchDraft)
        : schoolService.addBranch(branchDraft),
    onMutate: () => setBranchFieldErrors({}),
    onSuccess: async () => {
      toast.success(editingBranchId ? "Đã cập nhật cơ sở" : "Đã thêm cơ sở");
      resetBranchDraft();
      setBranchDialogOpen(false);
      await refetch();
    },
    onError: (e) => {
      setBranchFieldErrors(getFieldErrors(e, "branch"));
      toast.error(getErrorMessage(e, "Lưu cơ sở thất bại"));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const deleteBranch = useMutation({
    mutationFn: (id: string) => schoolService.deleteBranch(id),
    onSuccess: async () => {
      toast.success("Đã xóa cơ sở");
      await refetch();
    },
    onError: (e) => {
      toast.error(getErrorMessage(e, "Xóa cơ sở thất bại"));
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const summary = useMemo(
    () => [
      { label: "Học sinh", value: school?.studentCount ?? 0, color: "bg-blue-50 text-blue-700" },
      { label: "Giáo viên", value: school?.teacherCount ?? 0, color: "bg-green-50 text-green-700" },
      { label: "Lớp học", value: school?.classCount ?? 0, color: "bg-purple-50 text-purple-700" },
    ],
    [school?.classCount, school?.studentCount, school?.teacherCount],
  );

  if (isLoading) return <div>Đang tải...</div>;

  const leftFields = [
    {
      key: "name",
      label: "Tên trường",
      type: "text",
      value: edit.name ?? school?.name ?? "",
    },
    {
      key: "code",
      label: "Mã trường",
      type: "text",
      value: edit.code ?? school?.code ?? "",
    },
    {
      key: "schoolType",
      label: "Loại hình",
      type: "select",
      options: SCHOOL_TYPE_OPTIONS,
      value: edit.schoolType ?? school?.schoolType ?? "",
    },
    {
      key: "level",
      label: "Cấp học",
      type: "select",
      options: SCHOOL_LEVEL_OPTIONS,
      value: edit.level ?? school?.level ?? "",
    },
    {
      key: "address",
      label: "Địa chỉ",
      type: "text",
      value: edit.address ?? school?.address ?? "",
    },
  ] as const;

  const rightFields = [
    {
      key: "phoneNumber",
      label: "Số điện thoại",
      type: "text",
      value: edit.phoneNumber ?? school?.phoneNumber ?? "",
    },
    {
      key: "email",
      label: "Email",
      type: "text",
      value: edit.email ?? school?.email ?? "",
    },
    {
      key: "taxCode",
      label: "Mã số thuế",
      type: "text",
      value: edit.taxCode ?? school?.taxCode ?? "",
    },
    {
      key: "website",
      label: "Website",
      type: "text",
      value: edit.website ?? school?.website ?? "",
    },
    {
      key: "principalName",
      label: "Hiệu trưởng",
      type: "text",
      value: edit.principalName ?? school?.principalName ?? "",
    },
  ] as const;

  const onMainFieldChange = (key: keyof School, value: string) => {
    const normalizedValue =
      key === "code" || key === "taxCode"
        ? value.replace(/\D/g, "")
        : value;

    setEdit((prev) => ({ ...prev, [key]: normalizedValue }));
    setMainFieldErrors((prev) => {
      if (!prev[key]) return prev;
      const next = { ...prev };
      delete next[key];
      return next;
    });
  };

  const resetBranchDraft = () => {
    setEditingBranchId(null);
    setBranchDraft({});
    setBranchFieldErrors({});
  };

  const openCreateBranchDialog = () => {
    resetBranchDraft();
    setBranchDialogOpen(true);
  };

  const openEditBranchDialog = (branch: Branch) => {
    setEditingBranchId(branch.id);
    setBranchDraft(branch);
    setBranchDialogOpen(true);
  };

  const handleMainEdit = () => {
    if (!isEditingMain) {
      setIsEditingMain(true);
      return;
    }
    save.mutate();
  };

  return (
    <div className="space-y-6">
      <div className="flex items-start justify-between gap-4">
        <div>
          <h2 className="text-2xl font-bold">Quản lý thông tin nhà trường</h2>
          <p className="text-sm text-muted-foreground">
            Quản lý thông tin trường chính và các cơ sở phụ
          </p>
        </div>
        <Dialog
          open={branchDialogOpen}
          onOpenChange={(open) => {
            setBranchDialogOpen(open);
            if (!open) resetBranchDraft();
          }}
        >
          <DialogTrigger asChild>
            <Button className="bg-black text-white hover:bg-black/90" onClick={openCreateBranchDialog}>
              + Thêm cơ sở mới
            </Button>
          </DialogTrigger>
          <DialogContent className="gap-0 overflow-hidden p-0 sm:max-w-lg">
            <DialogHeader className="px-6 py-4 text-left">
              <DialogTitle className="text-base font-semibold">
                {editingBranchId ? "Cập nhật cơ sở" : "Thêm cơ sở mới"}
              </DialogTitle>
            </DialogHeader>
            <div className="grid max-h-[min(70vh,640px)] grid-cols-2 gap-x-4 gap-y-4 overflow-y-auto px-6 py-5">
              <Field
                className="col-span-2"
                label="Tên cơ sở"
                required
                placeholder="Nhập tên cơ sở"
                value={branchDraft.name ?? ""}
                isEditing
                type="text"
                error={branchFieldErrors.name}
                onChange={(v) => setBranchDraft((p) => ({ ...p, name: v }))}
              />
              <Field
                label="Mã cơ sở"
                required
                placeholder="Nhập mã cơ sở"
                value={branchDraft.code ?? ""}
                isEditing
                type="text"
                inputMode="numeric"
                maxLength={6}
                error={branchFieldErrors.code}
                onChange={(v) =>
                  setBranchDraft((p) => ({ ...p, code: v.replace(/\D/g, "") }))
                }
              />
              <Field
                label="Loại hình"
                placeholder="Chọn loại hình"
                value={branchDraft.branchType ?? ""}
                isEditing
                type="select"
                options={SCHOOL_TYPE_OPTIONS}
                error={branchFieldErrors.branchType}
                onChange={(v) =>
                  setBranchDraft((p) => ({ ...p, branchType: v }))
                }
              />
              <Field
                className="col-span-2"
                label="Cấp học"
                placeholder="Chọn cấp học"
                value={branchDraft.level ?? ""}
                isEditing
                type="select"
                options={SCHOOL_LEVEL_OPTIONS}
                error={branchFieldErrors.level}
                onChange={(v) => setBranchDraft((p) => ({ ...p, level: v }))}
              />
              <Field
                className="col-span-2"
                label="Địa chỉ"
                required
                placeholder="Nhập địa chỉ"
                value={branchDraft.address ?? ""}
                isEditing
                type="text"
                error={branchFieldErrors.address}
                onChange={(v) =>
                  setBranchDraft((p) => ({ ...p, address: v }))
                }
              />
              <Field
                label="Số điện thoại"
                placeholder="Nhập số điện thoại"
                value={branchDraft.phoneNumber ?? ""}
                isEditing
                type="text"
                error={branchFieldErrors.phoneNumber}
                onChange={(v) =>
                  setBranchDraft((p) => ({ ...p, phoneNumber: v }))
                }
              />
              <Field
                label="Email"
                placeholder="Nhập email"
                value={branchDraft.email ?? ""}
                isEditing
                type="text"
                error={branchFieldErrors.email}
                onChange={(v) => setBranchDraft((p) => ({ ...p, email: v }))}
              />
              <Field
                label="Mã số thuế"
                placeholder="Nhập mã số thuế"
                value={branchDraft.taxCode ?? ""}
                isEditing
                type="text"
                inputMode="numeric"
                maxLength={10}
                error={branchFieldErrors.taxCode}
                onChange={(v) =>
                  setBranchDraft((p) => ({ ...p, taxCode: v.replace(/\D/g, "") }))
                }
              />
            </div>
            <div className="flex justify-end gap-2 bg-white px-6 py-4">
              <Button
                type="button"
                variant="outline"
                className="bg-white"
                onClick={() => setBranchDialogOpen(false)}
              >
                Hủy
              </Button>
              <Button
                type="button"
                className="bg-black text-white hover:bg-black/90"
                onClick={() => addBranch.mutate()}
                disabled={addBranch.isPending}
              >
                <Save className="mr-2 h-4 w-4" />
                {addBranch.isPending
                  ? "Đang lưu..."
                  : editingBranchId
                    ? "Lưu"
                    : "Lưu"}
              </Button>
            </div>
          </DialogContent>
        </Dialog>
      </div>

      <div className="grid gap-6">
        <Card className="border-0 !ring-0 bg-white shadow-sm">
          <CardHeader className="pb-4">
            <div className="flex items-center justify-between gap-3">
              <div className="flex items-center gap-2">
                <SchoolIcon className="h-5 w-5 text-blue-500" />
                <CardTitle>Thông tin trường chính</CardTitle>
                <span className="rounded-full bg-gray-200 px-2 py-0.5 text-xs font-medium text-gray-600">
                  Trường chính
                </span>
              </div>
              <Button
                variant="ghost"
                className="h-auto p-0 text-foreground hover:bg-transparent focus-visible:ring-0 focus-visible:ring-offset-0"
                onClick={handleMainEdit}
                disabled={save.isPending}
              >
                {isEditingMain ? (
                  <span className="flex items-center gap-1.5">
                    <Save className="h-4 w-4" />
                    {save.isPending ? "Đang lưu..." : "Lưu"}
                  </span>
                ) : (
                  <span className="flex items-center gap-1.5">
                    <SquarePen className="h-4 w-4" />
                    Chỉnh sửa
                  </span>
                )}
              </Button>
            </div>
          </CardHeader>
          <CardContent className="space-y-6">
            <div className="grid gap-6 md:grid-cols-2">
              <div className="space-y-4">
                {leftFields.map((field) => (
                  <Field
                    key={field.key}
                    label={field.label}
                    value={field.value}
                    isEditing={isEditingMain}
                    type={field.type}
                    options={
                      "options" in field
                        ? (field.options as string[] | undefined)
                        : undefined
                    }
                    inputMode={field.key === "code" ? "numeric" : undefined}
                    maxLength={field.key === "code" ? 6 : undefined}
                    error={mainFieldErrors[field.key]}
                    onChange={(v) => onMainFieldChange(field.key, v)}
                  />
                ))}
              </div>
              <div className="space-y-4">
                {rightFields.map((field) => (
                  <Field
                    key={field.key}
                    label={field.label}
                    value={field.value}
                    isEditing={isEditingMain}
                    type={field.type}
                    options={
                      "options" in field
                        ? (field.options as string[] | undefined)
                        : undefined
                    }
                    inputMode={field.key === "taxCode" ? "numeric" : undefined}
                    maxLength={field.key === "taxCode" ? 10 : undefined}
                    error={mainFieldErrors[field.key]}
                    onChange={(v) => onMainFieldChange(field.key, v)}
                  />
                ))}
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              {summary.map((s) => (
                <div
                  key={s.label}
                  className={`rounded-xl p-4 text-center ${s.color}`}
                >
                  <div className="text-2xl font-bold">{s.value}</div>
                  <div className="text-sm">{s.label}</div>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>

        <Card className="border-0 !ring-0 bg-white shadow-sm">
          <CardHeader>
            <CardTitle>Các cơ sở</CardTitle>
          </CardHeader>
          <CardContent>
            {branches.length === 0 ? (
              <div className="text-sm text-muted-foreground">
                Chưa có cơ sở nào.
              </div>
            ) : (
              <div className="grid gap-4 md:grid-cols-2">
                {branches.map((b) => (
                  <div key={b.id} className="rounded-xl border bg-white p-4">
                    <div className="mb-2 flex items-center justify-between gap-2">
                      <div className="text-lg font-semibold">{b.name}</div>
                      <div className="flex items-center gap-1">
                        <Button
                          variant="ghost"
                          size="icon"
                          className="h-8 w-8 focus-visible:ring-0 focus-visible:ring-offset-0"
                          onClick={() => openEditBranchDialog(b)}
                        >
                          <SquarePen className="h-6 w-6 text-blue-500" />
                        </Button>
                        <ConfirmActionDialog
                          title="Xóa cơ sở"
                          description={`Bạn có chắc chắn muốn xóa cơ sở "${b.name}"?`}
                          confirmLabel="Xóa cơ sở"
                          isPending={deleteBranch.isPending}
                          onConfirm={() => deleteBranch.mutate(b.id)}
                        >
                          <Button
                            variant="ghost"
                            size="icon"
                            className="h-8 w-8 text-destructive hover:text-destructive focus-visible:ring-0 focus-visible:ring-offset-0"
                          >
                            <Trash2 className="h-6 w-6 text-red-500" />
                          </Button>
                        </ConfirmActionDialog>
                      </div>
                    </div>
                    <div className="mb-2 flex items-center gap-2 text-sm text-muted-foreground">
                      <MapPin className="h-4 w-4" />
                      <span>{b.address || "Chưa cập nhật địa chỉ"}</span>
                    </div>
                    <div className="mb-4 flex items-center gap-2 text-sm text-muted-foreground">
                      <Phone className="h-4 w-4" />
                      <span>
                        {b.phoneNumber || "Chưa cập nhật số điện thoại"}
                      </span>
                    </div>
                    <div className="grid grid-cols-3 gap-2">
                      {summary.map((s) => (
                        <div
                          key={`${b.id}-${s.label}`}
                          className={`rounded-lg p-3 text-center ${s.color}`}
                        >
                          <div className="text-base font-semibold">
                            {s.label === "Học sinh"
                              ? b.studentCount
                              : s.label === "Giáo viên"
                                ? b.teacherCount
                                : b.classCount}
                          </div>
                          <div className="text-xs text-muted-foreground">
                            {s.label}
                          </div>
                        </div>
                      ))}
                    </div>
                  </div>
                ))}
              </div>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}

function Field(props: {
  label: string;
  value: string;
  isEditing: boolean;
  type: "text" | "select";
  options?: string[];
  inputMode?: "text" | "numeric" | "decimal" | "tel" | "email" | "url" | "search";
  maxLength?: number;
  error?: string;
  onChange: (v: string) => void;
  /** Tailwind grid / width on the field block */
  className?: string;
  required?: boolean;
  placeholder?: string;
}) {
  const selectPlaceholder =
    props.placeholder ?? `Chọn ${props.label.toLowerCase()}`;

  return (
    <div className={cn("space-y-1", props.className)}>
      <div className="text-xs font-semibold text-muted-foreground">
        {props.label}
        {props.required ? (
          <span className="text-red-500" aria-hidden>
            {" "}
            *
          </span>
        ) : null}
      </div>
      {props.isEditing ? (
        props.type === "select" ? (
          <Select
            value={props.value ? props.value : undefined}
            onValueChange={props.onChange}
          >
            <SelectTrigger
              className={cn(
                "focus:ring-0 focus:ring-offset-0",
                props.error ? "border-red-500 text-red-600" : "",
              )}
            >
              <SelectValue placeholder={selectPlaceholder} />
            </SelectTrigger>
            <SelectContent className="bg-white">
              {(props.options ?? []).map((option) => (
                <SelectItem key={option} value={option}>
                  {option}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        ) : (
          <Input
            className={cn(
              "focus-visible:ring-0 focus-visible:ring-offset-0",
              props.error
                ? "border-red-500 text-red-600 placeholder:text-red-300"
                : "",
            )}
            value={props.value}
            placeholder={props.placeholder}
            inputMode={props.inputMode}
            maxLength={props.maxLength}
            onChange={(e) => props.onChange(e.target.value)}
          />
        )
      ) : (
        <div className="min-h-10 rounded-md px-3 py-2 text-sm">
          {props.value || "-"}
        </div>
      )}
      {props.error ? (
        <div className="text-xs text-red-500">{props.error}</div>
      ) : null}
    </div>
  );
}
