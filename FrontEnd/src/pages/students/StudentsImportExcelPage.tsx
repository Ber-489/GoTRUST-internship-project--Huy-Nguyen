import { FileImportFlow } from '@/components/imports/FileImportFlow';
import { useAcademicYear } from '@/contexts/academic-year-context';
import { useBranchScope } from '@/contexts/branch-scope-context';
import { studentService } from '@/services/studentService';

export function StudentsImportExcelPage() {
  const { selectedAcademicYearId } = useAcademicYear();
  const { selectedBranchId } = useBranchScope();

  return (
    <FileImportFlow
      title="Nhập danh sách học sinh từ Excel"
      description="Thực hiện nhập danh sách học sinh từ tệp Excel"
      backUrl="/app/students"
      continueUrl="/app/students"
      templateTitle="Tải xuống mẫu tệp Excel"
      templateDescription="Sử dụng mẫu tệp Excel để đảm bảo dữ liệu được nhập chính xác và tránh lỗi xử lý."
      templateHref="/api/students/export-template"
      templateDownloadName="mau-nhap-hoc-sinh.xlsx"
      chooseFileLabel="Chọn tệp Excel"
      uploadAreaTitle="Kéo thả tệp Excel vào đây"
      uploadAreaSubtitle="hoặc nhấn để chọn tệp từ máy tính"
      supportedFormatsText="Hỗ trợ các định dạng: .xlsx, .xls, .csv - Tối đa 10MB"
      accept=".xlsx,.xls,.csv"
      successMessage={(result) =>
        `Đã nhập thành công ${result.imported} học sinh.`
      }
      beforeConfirmErrors={
        [
          !selectedAcademicYearId ? "Vui lòng chọn năm học trên thanh tiêu đề trước khi nhập tệp." : null,
          !selectedBranchId ? "Vui lòng chọn chi nhánh trên thanh tiêu đề trước khi nhập tệp." : null,
        ].filter(Boolean) as string[]
      }
      importAction={(file) =>
        studentService.importFromExcel(file, selectedAcademicYearId, selectedBranchId)
      }
    />
  );
}
