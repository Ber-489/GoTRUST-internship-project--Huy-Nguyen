public class StudentReport : XtraReport
{
    public StudentReport()
    {
        var detail = new DetailBand();
        Bands.Add(detail);

        var label = new XRLabel
        {
            Text = "DANH SÁCH HỌC SINH",
            Font = new DevExpress.Drawing.DXFont("Arial", 16, DevExpress.Drawing.DXFontStyle.Bold),
            BoundsF = new System.Drawing.RectangleF(0, 0, 500, 40)
        };

        detail.Controls.Add(label);
    }
}