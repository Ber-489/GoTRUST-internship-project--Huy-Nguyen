import { useEffect, useRef } from "react";
import "devexpress-reporting/dx-webdocumentviewer";
import "devexpress-reporting/dist/css/dx-webdocumentviewer.css";

const REPORTING_HOST = "http://localhost:5062";

export default function ReportViewer() {
  const viewerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (viewerRef.current) {
      (window as any).DevExpress.Reporting.Viewer.dxReportViewer(
        viewerRef.current,
        {
          reportUrl: "TestReport",
          requestOptions: {
            host: REPORTING_HOST,
            invokeAction: "/DXXRDV",
          },
        }
      );
    }
  }, []);

  return <div style={{ height: "100vh" }} ref={viewerRef} />;
}
