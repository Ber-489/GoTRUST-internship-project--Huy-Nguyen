/**
 * Simple Home page.
 * Requirement expects the layout to show content depending on sidebar selection.
 */
export function HomePage() {
  return (
    <div className="space-y-2">
      <h2 className="text-2xl font-bold">Trang chủ</h2>
      <p className="text-sm text-muted-foreground">
        Chọn chức năng ở sidebar để bắt đầu (Hệ thống / Học sinh / Giáo viên / Báo cáo...).
      </p>
    </div>
  );
}

