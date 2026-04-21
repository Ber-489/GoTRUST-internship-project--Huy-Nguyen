import { useEffect, useMemo, useState } from 'react';
import { NavLink, useLocation } from 'react-router-dom';
import logo from "@/assets/images/logo.png";
import {
  Home,
  User,
  Users,
  GraduationCap,
  CalendarDays,
  CreditCard,
  Receipt,
  Utensils,
  Newspaper,
  Bell,
  BarChart3,
  Settings,
  ChevronRight,
  ChevronDown,
  ChevronLeft,
} from "lucide-react";

import { Button } from "@/components/ui/button";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "@/components/ui/collapsible";

type NavNode = {
  id: string;
  label: string;
  icon: React.ElementType;
  to?: string;
  activeBasePath?: string;
  activePaths?: string[];
  children?: NavNode[];
};

export function Sidebar() {
    const tree = useMemo<NavNode[]>(
      () => [
        { id: "home", label: "Trang chủ", icon: Home, to: "/app" },
        {
          id: "account",
          label: "Tài khoản",
          icon: User,
          children: [
            {
              id: "account-profile",
              label: "Hồ sơ cá nhân",
              icon: User,
              to: "/app/account",
            },
            {
              id: "account-change-password",
              label: "Đổi mật khẩu",
              icon: User,
              to: "/app/account/change-password",
            },
          ],
        },
        {
          id: "students",
          label: "Học sinh",
          icon: GraduationCap,
          children: [
            {
              id: "students-profile",
              label: "Hồ sơ học sinh",
              icon: GraduationCap,
              to: "/app/students",
              activePaths: ["/app/students", "/app/students/import-excel"],
            },
            {
              id: "students-attendance",
              label: "Điểm danh",
              icon: GraduationCap,
              to: "/app/students/attendance",
            },
          ],
        },
        {
          id: "teachers",
          label: "Giáo viên",
          icon: Users,
          children: [
            {
              id: "teachers-profile",
              label: "Hồ sơ giáo viên",
              icon: Users,
              to: "/app/teachers",
            },
            {
              id: "teachers-assign",
              label: "Phân công giảng dạy",
              icon: Users,
              to: "/app/teachers/assign",
            },
          ],
        },
        {
          id: "timetable",
          label: "Thời khoa biểu",
          icon: CalendarDays,
          to: "/app/timetable",
        },
        {
          id: "fees-service",
          label: "Phí & dịch vụ",
          icon: CreditCard,
          children: [
            {
              id: "fees-config",
              label: "Khai bao phí",
              icon: CreditCard,
              to: "/app/fees",
            },
            {
              id: "fees-service-items",
              label: "Dịch vụ",
              icon: CreditCard,
              to: "/app/fees/services",
            },
          ],
        },
        {
          id: "collect-fee",
          label: "Thu phí",
          icon: Receipt,
          children: [
            {
              id: "collect-create",
              label: "Tạo đợt thu",
              icon: Receipt,
              to: "/app/collect",
            },
            {
              id: "collect-history",
              label: "Lịch sử thu",
              icon: Receipt,
              to: "/app/collect/history",
            },
          ],
        },
        {
          id: "menu",
          label: "Quản lý thực đơn",
          icon: Utensils,
          children: [
            {
              id: "menu-plans",
              label: "Thực đơn",
              icon: Utensils,
              to: "/app/menu",
            },
            {
              id: "menu-items",
              label: "Món ăn",
              icon: Utensils,
              to: "/app/menu/items",
            },
          ],
        },
        {
          id: "news",
          label: "Quản lý tin tức",
          icon: Newspaper,
          children: [
            {
              id: "news-list",
              label: "Danh sách tin",
              icon: Newspaper,
              to: "/app/news",
            },
            {
              id: "news-categories",
              label: "Danh mục",
              icon: Newspaper,
              to: "/app/news/categories",
            },
          ],
        },
        {
          id: "zalo",
          label: "Thông báo Zalo",
          icon: Bell,
          to: "/app/zalo",
        },
        {
          id: "reports",
          label: "Báo cáo thống kê",
          icon: BarChart3,
          to: "/app/reports",
        },
        {
          id: "system",
          label: "Hệ thống",
          icon: Settings,
          children: [
            {
              id: "system-school",
              label: "Thông tin nhà trường",
              icon: Settings,
              to: "/app/system/school-info",
            },
            {
              id: "system-declare",
              label: "Khai báo dữ liệu",
              icon: Settings,
              children: [
                {
                  id: "declare-years",
                  label: "Thời gian năm học",
                  icon: Settings,
                  to: "/app/system/academic-years",
                },
                {
                  id: "declare-departments",
                  label: "Tổ bộ môn",
                  icon: Settings,
                  to: "/app/system/departments",
                },
            {
              id: "declare-classes",
              label: "Lớp học",
              icon: Settings,
              to: "/app/classes",
                  activePaths: ["/app/classes", "/app/classes/create", "/app/classes/import-csv"],
            },
                {
                  id: "declare-grades",
                  label: "Khối học",
                  icon: Settings,
                  to: "/app/system/grades",
                },
                {
                  id: "declare-subjects",
                  label: "Môn học",
                  icon: Settings,
                  to: "/app/system/subjects",
                },
                {
                  id: "declare-discounts",
                  label: "Chính sách miễn giảm",
                  icon: Settings,
                  to: "/app/system/discounts",
                },
                {
                  id: "declare-periods",
                  label: "Cấu hình tiết học",
                  icon: Settings,
                  to: "/app/system/periods",
                },
                {
                  id: "declare-holidays",
                  label: "Cấu hình ngày nghỉ",
                  icon: Settings,
                  to: "/app/system/holidays",
                },
                {
                  id: "declare-units",
                  label: "Đơn vị tính",
                  icon: Settings,
                  to: "/app/system/units",
                },
                {
                  id: "declare-fiscal",
                  label: "Kỳ tài chính",
                  icon: Settings,
                  to: "/app/system/fiscal",
                },
              ],
            },
            {
              id: "system-users",
              label: "Quản lý người dùng",
              icon: Settings,
              to: "/app/system/users",
            },
            {
              id: "system-config",
              label: "Cấu hình hệ thống",
              icon: Settings,
              to: "/app/system/config",
            },
            {
              id: "system-bank-accounts",
              label: "Danh sách Tài khoản Ngân hàng",
              icon: Settings,
              to: "/app/system/bank-accounts",
            },
          ],
        },
      ],
      [],
    );

  const [collapsed, setCollapsed] = useState(false);

    return (
      <div
        className={`h-full min-h-0 border-r bg-white transition-all duration-300 ease-in-out ${collapsed ? "w-[56px]" : "w-[232px]"} flex flex-col`}
      >
        {/* HEADER */}
        <div className={`flex items-center border-b gap-2 ${collapsed ? "justify-center p-2" : "p-3"}`}>
          {!collapsed && <img src={logo} className="w-8 h-8" />}

          <div
            className={`overflow-hidden transition-all duration-300 ease-in-out ${collapsed ? "max-w-0 opacity-0" : "max-w-[160px] opacity-100"}`}
          >
            <div className="font-semibold leading-5 whitespace-nowrap">EduPay</div>
            <div className="text-xs text-muted-foreground whitespace-nowrap">Phiên bản 1.0.0</div>
          </div>

          <Button
            variant="ghost"
            size="icon"
            className={`h-8 w-8 border border-gray-300 rounded-md hover:bg-gray-100 ${collapsed ? "" : "ml-auto"}`}
            onClick={() => setCollapsed(!collapsed)}
          >
            {collapsed ? <ChevronRight className="h-4 w-4" /> : <ChevronLeft className="h-4 w-4" />}
          </Button>
        </div>

        {/* MENU */}
        <div className="space-y-1 overflow-y-auto flex-1 px-2 py-2">
          {tree.map((node) => (
            <TreeNode
              key={node.id}
              node={node}
              collapsed={collapsed}
              level={0}
            />
          ))}
        </div>
        {!collapsed && (
          <div className="pt-3 pb-4 text-xs text-muted-foreground text-center">
            © 2024 EduPay Portal System
          </div>
        )}
      </div>
    );
}

function TreeNode({ node, collapsed, level }: { node: NavNode; collapsed: boolean; level: number }) {
  const location = useLocation();
  const Icon = node.icon;

  const isPathActive = (to?: string): boolean => {
    const activePaths = node.activePaths;
    const activeBasePath = node.activeBasePath;

    if (activePaths?.length) {
      return activePaths.includes(location.pathname);
    }

    if (activeBasePath) {
      return location.pathname === activeBasePath || location.pathname.startsWith(`${activeBasePath}/`);
    }

    if (!to) return false;
    return location.pathname === to;
  };

  const isRouteInNode = (currentNode: NavNode): boolean => {
    if (currentNode?.to) {
      return isPathActive(currentNode.to);
    }
    if (!currentNode?.children) return false;
    return currentNode.children.some((child) => isRouteInNode(child));
  };

  const hasChildren = Boolean(node.children?.length);
  const [open, setOpen] = useState(hasChildren ? isRouteInNode(node) : false);

  useEffect(() => {
    if (!hasChildren) {
      return;
    }
    // Keep user-expanded groups open across navigation.
    // Only auto-open when current route belongs to this node tree.
    if (isRouteInNode(node)) {
      setOpen(true);
    }
  }, [hasChildren, location.pathname, node]);

  if (!hasChildren) {
    const leafTo = node.to ?? '/app';
    const isActive = isPathActive(node.to);

    return (
      <NavLink
        to={leafTo}
        className={() =>
          `w-full flex items-center px-3 py-2 rounded-md text-sm transition relative whitespace-nowrap
           ${collapsed ? "justify-center" : "gap-2"}
           ${isActive ? "bg-red-100 text-red-600" : "text-gray-700 hover:bg-gray-100"}`
        }
      >
        {() => (
          <div className={`w-full ${collapsed ? "flex flex-col items-center justify-center gap-1" : "flex items-center gap-2"}`}>
            {isActive && (
              <span className="absolute right-0 top-0 h-full w-1 bg-red-600 rounded-l" />
            )}

            {!collapsed && (
              <span className={isActive ? "text-red-600 text-xs leading-none" : "text-muted-foreground text-xs leading-none"}>
                •
              </span>
            )}

            {level === 0 && <Icon className="w-4 h-4 flex-shrink-0" />}

            {!collapsed && (
              <span className={isActive ? "truncate text-red-600 font-medium" : "truncate"}>
                {node.label}
              </span>
            )}

          </div>
        )}
      </NavLink>
    );
  }

  const isNodeActive = false;
  const shouldShowCollapsedChildrenState = collapsed && open;

  return (
    <Collapsible open={open} onOpenChange={(next) => !collapsed && setOpen(next)}>
      <CollapsibleTrigger asChild>
        <button
          type="button"
          className={`w-full block px-3 py-2 text-sm rounded-md whitespace-nowrap relative transition
            ${collapsed ? "justify-center" : ""}
            ${isNodeActive ? "bg-red-100 text-red-600" : "text-gray-700 hover:bg-gray-100"}`}
        >
          {isNodeActive && (
            <span className="absolute right-0 top-0 h-full w-1 bg-red-600 rounded-l" />
          )}
          <div className={`w-full ${collapsed ? "flex flex-col items-center justify-center gap-1" : "flex items-center gap-2"}`}>
            {!collapsed && (
              <span className={isNodeActive ? "text-red-600 flex items-center" : "text-muted-foreground flex items-center"}>
                {open ? (
                  <ChevronDown className="w-4 h-4" />
                ) : (
                  <ChevronRight className="w-4 h-4" />
                )}
              </span>
            )}

            {level === 0 && <Icon className="w-4 h-4 flex-shrink-0" />}

            {!collapsed && (
              <span className={isNodeActive ? "truncate text-red-600 font-medium" : "truncate"}>
                {node.label}
              </span>
            )}

            {shouldShowCollapsedChildrenState && (
              <span className="flex flex-col items-center gap-1">
                {node.children!.map((child) => (
                  child.children ? (
                    <span key={child.id} className="h-4 w-4 flex items-center justify-center">
                      <ChevronDown className={`h-3 w-3 ${isRouteInNode(child) ? "text-red-600" : "text-black"}`} />
                    </span>
                  ) : (
                    <span key={child.id} className="h-4 w-4 flex items-center justify-center">
                      <span className={`h-1.5 w-1.5 rounded-full ${isRouteInNode(child) ? "bg-red-600" : "bg-black"}`} />
                    </span>
                  )
                ))}
              </span>
            )}

          </div>
        </button>
      </CollapsibleTrigger>

      {!collapsed && (
        <CollapsibleContent className="ml-4 border-l pl-3 space-y-1 overflow-hidden data-[state=closed]:animate-accordion-up data-[state=open]:animate-accordion-down">
          {node.children!.map((child) => (
            <TreeNode
              key={child.id}
              node={child}
              collapsed={collapsed}
              level={level + 1}
            />
          ))}
        </CollapsibleContent>
      )}
    </Collapsible>
  );
}
