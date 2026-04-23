import { useDeferredValue, useEffect, useMemo, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Search,
  LogOut,
  Settings,
  User as UserIcon,
  CalendarDays,
  School,
  Download,
  Bell,
  ChevronDown,
} from "lucide-react";
import { clearTokens, getRefreshToken } from "@/shared/auth/token";
import { clearAuthUser, getAuthUser } from "@/shared/auth/user";
import { academicYearService } from "@/services/academicYearService";
import { classService } from "@/services/classService";
import { gradeService } from "@/services/gradeService";
import { schoolService } from "@/services/schoolService";
import { studentService } from "@/services/studentService";
import { teacherService } from "@/services/teacherService";
import { authService } from "@/services/authService";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useQuery } from "@tanstack/react-query";
import { useAcademicYear } from "@/contexts/academic-year-context";
import { useGlobalSearch } from "@/contexts/global-search-context";
import { useBranchScope } from "@/contexts/branch-scope-context";

/**
 * Top bar per requirement:
 * - Search
 * - Academic year filter dropdown
 * - 4 buttons on the right: branch selector, install app, notifications, avatar (with name)
 * - Avatar menu: profile / settings / logout
 */
export function Topbar() {
  const navigate = useNavigate();
  const { globalSearch, setGlobalSearch } = useGlobalSearch();
  const deferredSearch = useDeferredValue(globalSearch.trim());
  const [searchPanelOpen, setSearchPanelOpen] = useState(false);
  const searchBoxRef = useRef<HTMLDivElement | null>(null);

  const placeholder = useMemo(() => "Tìm kiếm...", []);

  const user = getAuthUser();
  const { selectedBranchId, setSelectedBranchId } = useBranchScope();

  const yearsQuery = useQuery({
    queryKey: ["topbar-academic-years", selectedBranchId],
    queryFn: () =>
      academicYearService.getAcademicYears({
        branchId: selectedBranchId || undefined,
      }),
  });
  const years = useMemo(() => yearsQuery.data ?? [], [yearsQuery.data]);

  const { selectedAcademicYearId, setSelectedAcademicYearId } =
    useAcademicYear();
  const selectedYear =
    years.find((x) => x.id === selectedAcademicYearId) ?? null;
  useEffect(() => {
    if (years.length === 0) {
      setSelectedAcademicYearId(null);
      return;
    }

    const selectedStillExists =
      selectedAcademicYearId &&
      years.some((x) => x.id === selectedAcademicYearId);
    if (!selectedStillExists) {
      const current = years.find((x) => x.isCurrent) ?? years[0]!;
      setSelectedAcademicYearId(current.id);
    }
  }, [years, selectedAcademicYearId, setSelectedAcademicYearId]);

  const schoolQuery = useQuery({
    queryKey: ["topbar-school", selectedAcademicYearId],
    queryFn: () =>
      schoolService.getSchoolInfo({ academicYearId: selectedAcademicYearId }),
  });
  const schoolOptions = useMemo(() => {
    const school = schoolQuery.data?.school;
    const branchItemsRaw = schoolQuery.data?.branches ?? [];

    if (!school) {
      return branchItemsRaw;
    }

    const tenantId = school.id;
    const primaryBranchId = school.primaryBranchId || tenantId;
    // API includes the primary branch; the first row already represents it (same id).
    const branchItems = branchItemsRaw.filter((b) => b.id !== primaryBranchId);

    return [
      {
        id: primaryBranchId,
        schoolId: tenantId,
        name: school.name,
        code: school.code,
        branchType: school.schoolType,
        level: school.level,
        address: school.address,
        phoneNumber: school.phoneNumber,
        email: school.email,
        taxCode: school.taxCode,
        studentCount: school.studentCount,
        teacherCount: school.teacherCount,
        classCount: school.classCount,
      },
      ...branchItems,
    ];
  }, [schoolQuery.data?.branches, schoolQuery.data?.school]);
  const branches = schoolOptions;
  const tenantId = schoolQuery.data?.school.id;
  const primaryBranchId =
    schoolQuery.data?.school.primaryBranchId || tenantId || undefined;
  const selectedSchoolId = selectedBranchId || primaryBranchId || undefined;
  const branchFilterId = selectedSchoolId;
  const selectedBranchName = useMemo(() => {
    return (
      branches.find((b) => b.id === branchFilterId)?.name ??
      schoolQuery.data?.school?.name ??
      "Chưa chọn trường"
    );
  }, [branchFilterId, branches, schoolQuery.data?.school?.name]);

  useEffect(() => {
    if (branches.length === 0) {
      return;
    }

    const selectedExists =
      selectedBranchId &&
      branches.some((branch) => branch.id === selectedBranchId);
    if (!selectedExists) {
      const defaultBranchId = primaryBranchId ?? branches[0]?.id;
      if (defaultBranchId) {
        setSelectedBranchId(defaultBranchId);
      }
    }
  }, [branches, primaryBranchId, selectedBranchId, setSelectedBranchId]);

  const searchEnabled = deferredSearch.length > 0;

  const classesQuery = useQuery({
    queryKey: [
      "topbar-search-classes",
      deferredSearch,
      selectedAcademicYearId,
      branchFilterId,
    ],
    queryFn: () =>
      classService.getClasses({
        q: deferredSearch,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
        pageNumber: 1,
        pageSize: 6,
      }),
    enabled: searchEnabled,
  });

  const studentsQuery = useQuery({
    queryKey: [
      "topbar-search-students",
      deferredSearch,
      selectedAcademicYearId,
      branchFilterId,
    ],
    queryFn: () =>
      studentService.getStudents({
        q: deferredSearch,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
        page: 1,
        pageSize: 6,
      }),
    enabled: searchEnabled,
  });

  const teachersQuery = useQuery({
    queryKey: [
      "topbar-search-teachers",
      deferredSearch,
      selectedAcademicYearId,
      branchFilterId,
    ],
    queryFn: () =>
      teacherService.getTeachers({
        q: deferredSearch,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
      }),
    enabled: searchEnabled,
  });

  const gradesQuery = useQuery({
    queryKey: [
      "topbar-search-grades",
      deferredSearch,
      selectedAcademicYearId,
      branchFilterId,
    ],
    queryFn: () =>
      gradeService.getGrades({
        q: deferredSearch,
        pageNumber: 1,
        pageSize: 6,
        academicYearId: selectedAcademicYearId ?? undefined,
        branchId: branchFilterId,
      }),
    enabled: searchEnabled,
  });

  const searchResults = useMemo(() => {
    const results: Array<{
      key: string;
      label: string;
      description: string;
      onClick: () => void;
    }> = [];

    for (const item of branches) {
      const haystack = [item.name, item.code, item.branchType, item.level]
        .join(" ")
        .toLowerCase();
      if (searchEnabled && haystack.includes(deferredSearch.toLowerCase())) {
        results.push({
          key: `school-${item.id}`,
          label: item.name,
          description: item.id === primaryBranchId ? "Trường chính" : "Chi nhánh",
          onClick: () => navigate("/app/system/school-info"),
        });
      }
    }

    for (const item of gradesQuery.data?.items ?? []) {
      results.push({
        key: `grade-${item.id}`,
        label: item.name,
        description: "Khối học",
        onClick: () => navigate("/app/system/grades"),
      });
    }

    for (const item of classesQuery.data?.items ?? []) {
      results.push({
        key: `class-${item.id}`,
        label: `${item.name} (${item.code})`,
        description: item.branchName ?? "Lớp học",
        onClick: () => navigate("/app/classes"),
      });
    }

    for (const item of studentsQuery.data?.items ?? []) {
      results.push({
        key: `student-${item.id}`,
        label: `${item.fullName} - ${item.studentCode}`,
        description: item.className ?? "Học sinh",
        onClick: () => navigate("/app/students"),
      });
    }

    for (const item of teachersQuery.data ?? []) {
      results.push({
        key: `teacher-${item.id}`,
        label: `${item.fullName} - ${item.teacherCode}`,
        description: item.department ?? "Giáo viên",
        onClick: () => navigate("/app/teachers"),
      });
    }

    return results;
  }, [
    classesQuery.data?.items,
    deferredSearch,
    gradesQuery.data?.items,
    navigate,
    branches,
    primaryBranchId,
    searchEnabled,
    studentsQuery.data?.items,
    teachersQuery.data,
  ]);

  const schoolMatches = useMemo(() => {
    if (!searchEnabled) return [];

    const lower = deferredSearch.toLowerCase();
    const schoolItems = branches.map((branch) => ({
      id: branch.id,
      label: branch.name,
      description: branch.id === primaryBranchId ? "Trường chính" : branch.code,
      onClick: () => navigate("/app/system/school-info"),
    }));

    return schoolItems.filter((item) =>
      [item.label, item.description].join(" ").toLowerCase().includes(lower),
    );
  }, [branches, deferredSearch, navigate, primaryBranchId, searchEnabled]);

  const [hasNotifications] = useState<boolean>(true);

  useEffect(() => {
    if (!globalSearch.trim()) {
      setSearchPanelOpen(false);
    }
  }, [globalSearch]);

  useEffect(() => {
    const handlePointerDown = (event: MouseEvent) => {
      const target = event.target as Node | null;
      if (!target) return;

      if (searchBoxRef.current && !searchBoxRef.current.contains(target)) {
        setSearchPanelOpen(false);
      }
    };

    document.addEventListener("mousedown", handlePointerDown);
    return () => document.removeEventListener("mousedown", handlePointerDown);
  }, []);

  return (
    <div className="flex items-center justify-between gap-4 bg-white px-6 py-4">
      <div className="flex w-full items-center gap-3">
        <div ref={searchBoxRef} className="relative w-full max-w-md">
          <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            value={globalSearch}
            onChange={(e) => {
              setGlobalSearch(e.target.value);
              setSearchPanelOpen(true);
            }}
            onFocus={() => setSearchPanelOpen(true)}
            placeholder={placeholder}
            className="h-10 bg-white pl-9"
          />
          {searchEnabled && searchPanelOpen ? (
            <div className="absolute left-0 top-[calc(100%+8px)] z-50 w-full rounded-2xl border border-border/80 bg-white p-2 shadow-xl">
              <div className="mb-2 px-2 text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                Kết quả tìm kiếm
              </div>
              <div className="max-h-[360px] space-y-3 overflow-y-auto pr-2">
                <SearchGroup
                  title="Khối học"
                  items={
                    gradesQuery.data?.items?.map((item) => ({
                      id: item.id,
                      label: item.name,
                      description: item.status,
                      onClick: () => {
                        setSearchPanelOpen(false);
                        navigate("/app/system/grades");
                      },
                    })) ?? []
                  }
                />
                <SearchGroup
                  title="Lớp học"
                  items={
                    classesQuery.data?.items?.map((item) => ({
                      id: item.id,
                      label: item.name,
                      description: item.branchName ?? item.code,
                      onClick: () => {
                        setSearchPanelOpen(false);
                        navigate("/app/classes");
                      },
                    })) ?? []
                  }
                />
                <SearchGroup
                  title="Học sinh"
                  items={
                    studentsQuery.data?.items?.map((item) => ({
                      id: item.id,
                      label: item.fullName,
                      description: item.className ?? item.studentCode,
                      onClick: () => {
                        setSearchPanelOpen(false);
                        navigate("/app/students");
                      },
                    })) ?? []
                  }
                />
                <SearchGroup
                  title="Giáo viên"
                  items={
                    teachersQuery.data?.map((item) => ({
                      id: item.id,
                      label: item.fullName,
                      description: item.department ?? item.teacherCode,
                      onClick: () => {
                        setSearchPanelOpen(false);
                        navigate("/app/teachers");
                      },
                    })) ?? []
                  }
                />
                <SearchGroup
                  title="Trường / cơ sở"
                  items={schoolMatches.map((item) => ({
                    ...item,
                    onClick: () => {
                      setSearchPanelOpen(false);
                      item.onClick();
                    },
                  }))}
                />
                {searchResults.length === 0 ? (
                  <div className="px-2 py-3 text-sm text-muted-foreground">
                    Không có kết quả phù hợp.
                  </div>
                ) : null}
              </div>
            </div>
          ) : null}
        </div>

        {/* Academic year filter */}
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button
              variant="outline"
              className="h-10 justify-between gap-2 bg-white"
            >
              <CalendarDays className="h-4 w-4" />
              <span className="truncate text-sm font-medium">
                {selectedYear?.name ?? "2025-2026"}
              </span>
              <ChevronDown className="h-4 w-4 text-muted-foreground" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="start" className="bg-white">
            <DropdownMenuLabel>Năm học</DropdownMenuLabel>
            <DropdownMenuSeparator />
            {years.map((y) => (
              <DropdownMenuItem
                key={y.id}
                onClick={() => setSelectedAcademicYearId(y.id)}
              >
                {y.name}
              </DropdownMenuItem>
            ))}
            {years.length === 0 ? (
              <DropdownMenuItem disabled>Chưa có dữ liệu</DropdownMenuItem>
            ) : null}
          </DropdownMenuContent>
        </DropdownMenu>
      </div>

      <div className="flex items-center gap-3">
        {/* School selector */}
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button
              variant="outline"
              className="h-10 w-[240px] justify-between gap-2 bg-white"
            >
              <School className="h-4 w-4 text-red-600" />
              <span className="truncate text-sm">{selectedBranchName}</span>
              <ChevronDown className="h-4 w-4 text-muted-foreground" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end" className="bg-white">
            <DropdownMenuLabel>Trường</DropdownMenuLabel>
            <DropdownMenuSeparator />
            {branches.map((b) => (
              <DropdownMenuItem
                key={b.id}
                onClick={() => setSelectedBranchId(b.id)}
              >
                {b.name}
              </DropdownMenuItem>
            ))}
          </DropdownMenuContent>
        </DropdownMenu>

        {/* Install app */}
        <Button variant="outline" className="h-10 gap-2 bg-white">
          <Download className="h-4 w-4" />
          <span className="text-sm">Cài đặt App</span>
        </Button>

        {/* Notifications */}
        <Button
          variant="outline"
          className="relative h-10 w-10 rounded-full bg-white p-0"
        >
          <Bell className="h-4 w-4" />
          {hasNotifications ? (
            <span className="absolute right-2 top-2 h-2 w-2 rounded-full bg-red-500" />
          ) : null}
        </Button>

        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button
              variant="outline"
              className="h-10 w-10 rounded-full bg-white p-0"
            >
              <span className="sr-only">User menu</span>
              <UserIcon className="h-4 w-4" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end" className="bg-white">
            <DropdownMenuLabel>Tài khoản</DropdownMenuLabel>
            <DropdownMenuSeparator />
            <DropdownMenuItem onClick={() => navigate("/app/account")}>
              <UserIcon className="mr-2 h-4 w-4" />
              Hồ sơ cá nhân
            </DropdownMenuItem>
            <DropdownMenuItem onClick={() => navigate("/app/settings")}>
              <Settings className="mr-2 h-4 w-4" />
              Cài đặt
            </DropdownMenuItem>
            <DropdownMenuSeparator />
            <DropdownMenuItem
              onClick={async () => {
                try {
                  await authService.logout(getRefreshToken());
                } catch {
                  // Clear local auth state even if backend logout fails.
                } finally {
                  clearTokens();
                  clearAuthUser();
                  navigate("/login", { replace: true });
                }
              }}
            >
              <LogOut className="mr-2 h-4 w-4" />
              Đăng xuất
            </DropdownMenuItem>
          </DropdownMenuContent>
        </DropdownMenu>

        {/* Name next to avatar */}
        <div className="text-sm font-semibold text-foreground min-w-[70px]">
          {user?.fullName ?? "Admin"}
        </div>
      </div>
    </div>
  );
}

function SearchGroup({
  title,
  items,
}: {
  title: string;
  items: Array<{
    id: string;
    label: string;
    description: string;
    onClick: () => void;
  }>;
}) {
  if (items.length === 0) return null;

  return (
    <div className="space-y-1">
      <div className="px-2 text-[11px] font-semibold uppercase tracking-wide text-muted-foreground">
        {title}
      </div>
      <div className="space-y-1">
        {items.slice(0, 5).map((item) => (
          <button
            key={item.id}
            type="button"
            onClick={item.onClick}
            className="flex w-full items-start justify-between gap-3 rounded-xl px-3 py-2 text-left transition hover:bg-gray-100"
          >
            <div className="min-w-0">
              <div className="truncate text-sm font-medium text-foreground">
                {item.label}
              </div>
              <div className="truncate text-xs text-muted-foreground">
                {item.description}
              </div>
            </div>
          </button>
        ))}
      </div>
    </div>
  );
}
