namespace EduPay.Infrastructure.Reporting.StudentList;

/// Tạo báo cáo danh sách học sinh.
public static class StudentListReportFactory
{
    private static readonly Color HeaderBack = Color.FromArgb(31, 78, 121);
    private static readonly Color HeaderFore = Color.White;

    public static XtraReport Create(
        IReadOnlyList<StudentListReportRow> rows,
        string schoolName,
        string filterCaption,
        bool attachDataSource = true)
    {
        var report = new XtraReport
        {
            DisplayName = "Danh sách học sinh",
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(24f, 24f, 28f, 28f),
            Font = new DXFont("Arial", 8f),
        };

        float usableWidth = report.PageWidth - report.Margins.Left - report.Margins.Right;

        var reportHeader = new ReportHeaderBand { HeightF = 100f };
        var lblSchool = new XRLabel
        {
            LocationFloat = new PointFloat(0, 0),
            SizeF = new SizeF(usableWidth, 22f),
            TextAlignment = TextAlignment.TopCenter,
            Font = new DXFont("Arial", 11f, DXFontStyle.Bold),
            Text = schoolName,
        };
        var lblTitle = new XRLabel
        {
            LocationFloat = new PointFloat(0, 26f),
            SizeF = new SizeF(usableWidth, 28f),
            TextAlignment = TextAlignment.TopCenter,
            Font = new DXFont("Arial", 14f, DXFontStyle.Bold),
            Text = "DANH SÁCH HỌC SINH",
        };
        var lblFilter = new XRLabel
        {
            LocationFloat = new PointFloat(0, 58f),
            SizeF = new SizeF(usableWidth, 18f),
            TextAlignment = TextAlignment.TopCenter,
            Font = new DXFont("Arial", 9f),
            Text = $"Điều kiện lọc: {filterCaption}",
        };
        reportHeader.Controls.AddRange(new XRControl[] { lblSchool, lblTitle, lblFilter });

        var pageHeader = new PageHeaderBand { HeightF = 28f };
        var headerTable = BuildHeaderTable(usableWidth);
        pageHeader.Controls.Add(headerTable);

        var detail = new DetailBand { HeightF = 22f };
        var detailTable = BuildDetailTable(usableWidth);
        detail.Controls.Add(detailTable);

        var pageFooter = new PageFooterBand { HeightF = 26f };
        var piDate = new XRPageInfo
        {
            LocationFloat = new PointFloat(0, 4f),
            SizeF = new SizeF(usableWidth * 0.55f, 18f),
            PageInfo = PageInfo.DateTime,
            Format = "In ngày: {0:dd/MM/yyyy HH:mm}",
            Font = new DXFont("Arial", 8f),
        };
        var piPage = new XRPageInfo
        {
            LocationFloat = new PointFloat(usableWidth * 0.45f, 4f),
            SizeF = new SizeF(usableWidth * 0.55f, 18f),
            TextAlignment = TextAlignment.TopRight,
            PageInfo = PageInfo.NumberOfTotal,
            Format = "Trang {0} / {1}",
            Font = new DXFont("Arial", 8f),
        };
        pageFooter.Controls.AddRange(new XRControl[] { piDate, piPage });

        report.Bands.AddRange(new Band[] { reportHeader, pageHeader, detail, pageFooter });
        if (attachDataSource)
        {
            report.DataSource = ToDataTable(rows);
            report.DataMember = "";
        }

        return report;
    }

    private static XRTable BuildHeaderTable(float width)
    {
        var table = new XRTable
        {
            WidthF = width,
            LocationFloat = new PointFloat(0, 0),
            Borders = BorderSide.All,
            BorderWidth = 1,
        };

        var row = new XRTableRow { Weight = 1d };
        string[] titles =
        [
            "STT", "Khối", "Mã lớp", "Mã HS", "Họ và tên", "Ngày sinh", "Giới tính",
            "Họ tên phụ huynh", "Số điện thoại", "Địa chỉ", "Trạng thái",
        ];
        double[] weights = [0.45, 0.55, 0.55, 0.85, 1.6, 0.75, 0.55, 1.1, 0.85, 1.1, 0.75];

        for (var i = 0; i < titles.Length; i++)
        {
            var cell = new XRTableCell
            {
                Text = titles[i],
                Weight = weights[i],
                BackColor = HeaderBack,
                ForeColor = HeaderFore,
                Font = new DXFont("Arial", 7.5f, DXFontStyle.Bold),
                TextAlignment = TextAlignment.MiddleCenter,
                WordWrap = false,
            };
            row.Cells.Add(cell);
        }

        table.Rows.Add(row);
        return table;
    }

    private static XRTable BuildDetailTable(float width)
    {
        var table = new XRTable
        {
            WidthF = width,
            LocationFloat = new PointFloat(0, 0),
            Borders = BorderSide.All,
            BorderWidth = 1,
        };

        var row = new XRTableRow { Weight = 1d };
        double[] weights = [0.45, 0.55, 0.55, 0.85, 1.6, 0.75, 0.55, 1.1, 0.85, 1.1, 0.75];

        string[] fields =
        [
            "[Stt]", "[GradeLabel]", "[ClassCode]", "[StudentCode]", "[FullName]", "[BirthDateText]",
            "[GenderText]", "[ParentName]", "[ParentPhoneText]", "[AddressText]", "[StatusText]",
        ];

        for (var i = 0; i < fields.Length; i++)
        {
            var cell = new XRTableCell
            {
                Weight = weights[i],
                Font = new DXFont("Arial", 7.5f),
                TextAlignment = i is 0 or 1 or 2 or 5 or 6 or 10
                    ? TextAlignment.MiddleCenter
                    : TextAlignment.MiddleLeft,
                Padding = new PaddingInfo(2, 2, 2, 2),
            };
            cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", fields[i]));
            if (i is 1 or 2)
            {
                cell.ProcessDuplicatesMode = ProcessDuplicatesMode.Merge;
                cell.ProcessDuplicatesTarget = ProcessDuplicatesTarget.Value;
            }

            row.Cells.Add(cell);
        }

        table.Rows.Add(row);
        return table;
    }

    private static DataTable ToDataTable(IReadOnlyList<StudentListReportRow> rows)
    {
        var table = new DataTable("StudentList");
        table.Columns.Add("Stt", typeof(int));
        table.Columns.Add("GradeLabel", typeof(string));
        table.Columns.Add("ClassCode", typeof(string));
        table.Columns.Add("StudentCode", typeof(string));
        table.Columns.Add("FullName", typeof(string));
        table.Columns.Add("BirthDateText", typeof(string));
        table.Columns.Add("GenderText", typeof(string));
        table.Columns.Add("ParentName", typeof(string));
        table.Columns.Add("ParentPhoneText", typeof(string));
        table.Columns.Add("AddressText", typeof(string));
        table.Columns.Add("StatusText", typeof(string));

        foreach (var r in rows)
        {
            table.Rows.Add(
                r.Stt,
                r.GradeLabel,
                r.ClassCode,
                r.StudentCode,
                r.FullName,
                r.BirthDateText,
                r.GenderText,
                r.ParentName,
                r.ParentPhoneText,
                r.AddressText,
                r.StatusText
            );
        }

        return table;
    }
}
