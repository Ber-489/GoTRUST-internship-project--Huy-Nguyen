import { useQuery } from '@tanstack/react-query';
import { FileImportFlow } from '@/components/imports/FileImportFlow';
import { classService } from '@/services/classService';
import { schoolService } from '@/services/schoolService';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useBranchScope } from '@/contexts/branch-scope-context';

export function ClassesImportCsvPage() {
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();

  const { data: schoolInfo } = useQuery({
    queryKey: ['school', 'classes-import', selectedAcademicYearId, selectedBranchId],
    queryFn: () =>
      schoolService.getSchoolInfo({
        branchId: selectedBranchId || undefined,
        academicYearId: selectedAcademicYearId,
      }),
  });

  const defaultBranchId =
    selectedBranchId ||
    schoolInfo?.school.primaryBranchId ||
    schoolInfo?.school.id ||
    schoolInfo?.branches?.[0]?.id;

  const beforeConfirmErrors = [
    !defaultBranchId ? 'Chưa có chi nhánh để import lớp học.' : null,
    !selectedAcademicYearId ? 'Vui lòng chọn năm học ở topbar trước khi import lớp học.' : null,
  ].filter(Boolean) as string[];

  return (
    <FileImportFlow
      title="Nhập danh sách lớp học từ CSV"
      description="Thực hiện nhập danh sách lớp học từ tệp CSV"
      backUrl="/app/classes"
      continueUrl="/app/classes"
      templateTitle="Tải xuống mẫu tệp CSV"
      templateDescription="Sử dụng mẫu tệp CSV để đảm bảo dữ liệu được nhập chính xác và tránh lỗi xử lý."
      templateHref="/api/classes/export-template"
      templateDownloadName="mau-nhap-lop-hoc.csv"
      chooseFileLabel="Chọn tệp CSV"
      uploadAreaTitle="Kéo thả tệp CSV vào đây"
      uploadAreaSubtitle="hoặc nhấn để chọn tệp từ máy tính"
      supportedFormatsText="Hỗ trợ định dạng: .csv - Tối đa 10MB"
      accept=".csv,text/csv"
      successMessage={(result) => `Đã nhập thành công ${result.imported} lớp học.`}
      importAction={(file) => classService.importFromCSV(file, defaultBranchId, selectedAcademicYearId ?? undefined)}
      beforeConfirmErrors={beforeConfirmErrors}
    />
  );
}
