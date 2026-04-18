import { Suspense, lazy } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import { AppLayout } from '@/components/layout/AppLayout';
import { RequireAuth } from '@/components/layout/RequireAuth';
import { LoginPage } from '@/pages/auth/LoginPage';
import { RegisterPage } from '@/pages/auth/RegisterPage';
import { ForgotPasswordPage } from '@/pages/auth/ForgotPasswordPage';
import { OtpPage } from '@/pages/auth/OtpPage';
import { ResetPasswordPage } from '@/pages/auth/ResetPasswordPage';
import { HomePage } from '@/pages/home/HomePage';
import { SchoolInfoPage } from '@/pages/system/SchoolInfoPage';
import { AcademicYearsPage } from '@/pages/system/AcademicYearsPage';
import { GradesPage } from '@/pages/system/GradesPage';
import { ClassesPage } from '@/pages/system/ClassesPage';
import { StudentsPage } from '@/pages/students/StudentsPage';
import { TeachersPage } from '@/pages/teachers/TeachersPage';
import { ReportsPage } from '@/pages/reports/ReportsPage';
import { PlaceholderPage } from '@/pages/common/PlaceholderPage';
import { ClassesImportCsvPage } from '@/pages/system/ClassesImportCsvPage';
import { ClassesCreatePage } from '@/pages/system/ClassesCreatePage';
import { StudentsImportExcelPage } from '@/pages/students/StudentsImportExcelPage';
const ReportViewer = lazy(() => import('@/pages/reports/ReportViewer'));

export function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />

      {/* Public authentication flow */}
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/otp" element={<OtpPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />

      {/* Protected app */}
      <Route
        path="/app"
        element={
          <RequireAuth>
            <AppLayout />
          </RequireAuth>
        }
      >
        <Route index element={<HomePage />} />
        <Route path="account" element={<PlaceholderPage />} />
        <Route path="timetable" element={<PlaceholderPage />} />
        <Route path="fees" element={<PlaceholderPage />} />
        <Route path="collect" element={<PlaceholderPage />} />
        <Route path="menu" element={<PlaceholderPage />} />
        <Route path="news" element={<PlaceholderPage />} />
        <Route path="zalo" element={<PlaceholderPage />} />
        <Route path="settings" element={<PlaceholderPage />} />
        <Route path="system/school-info" element={<SchoolInfoPage />} />
        <Route path="system/academic-years" element={<AcademicYearsPage />} />
        <Route path="system/grades" element={<GradesPage />} />
        <Route path="classes" element={<ClassesPage />} />
        <Route path="classes/create" element={<ClassesCreatePage />} />
        <Route path="classes/import-csv" element={<ClassesImportCsvPage />} />
        <Route path="students" element={<StudentsPage />} />
        <Route
          path="students/import-excel"
          element={<StudentsImportExcelPage />}
        />
        <Route path="teachers" element={<TeachersPage />} />
        <Route path="reports" element={<ReportsPage />} />
        <Route path="account/change-password" element={<PlaceholderPage />} />
        <Route path="students/attendance" element={<PlaceholderPage />} />
        <Route path="teachers/assign" element={<PlaceholderPage />} />
        <Route path="fees/services" element={<PlaceholderPage />} />
        <Route path="collect/history" element={<PlaceholderPage />} />
        <Route path="menu/items" element={<PlaceholderPage />} />
        <Route path="news/categories" element={<PlaceholderPage />} />
        <Route path="system/departments" element={<PlaceholderPage />} />
        <Route path="system/subjects" element={<PlaceholderPage />} />
        <Route path="system/discounts" element={<PlaceholderPage />} />
        <Route path="system/periods" element={<PlaceholderPage />} />
        <Route path="system/holidays" element={<PlaceholderPage />} />
        <Route path="system/units" element={<PlaceholderPage />} />
        <Route path="system/fiscal" element={<PlaceholderPage />} />
        <Route path="system/users" element={<PlaceholderPage />} />
        <Route path="system/config" element={<PlaceholderPage />} />
        <Route path="system/bank-accounts" element={<PlaceholderPage />} />
        <Route
          path="report"
          element={
            <Suspense fallback={<div>Đang tải trình xem báo cáo...</div>}>
              <ReportViewer />
            </Suspense>
          }
        />
      </Route>

      {/* Fallback */}
      <Route path="*" element={<PlaceholderPage />} />
    </Routes>
  );
}
