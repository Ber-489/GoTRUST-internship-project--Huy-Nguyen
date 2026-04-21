import { useEffect, useRef, useState } from "react";
import jqueryLib from "jquery";
import ko from "knockout";
import { cn } from "@/lib/utils";

/** DevExpress đo lại toolbar / preview sau khi embed trong flex layout của React. */
function scheduleViewerLayoutRefresh() {
  const notify = () => window.dispatchEvent(new Event("resize"));
  requestAnimationFrame(() => {
    notify();
    window.setTimeout(notify, 120);
    window.setTimeout(notify, 400);
  });
}

// Dev: để rỗng → handlerUri = "/DXXRDV" (cùng origin Vite, proxy sang API).
// Prod: đặt VITE_REPORTING_URL nếu API khác domain.
const DEFAULT_REPORTING_HOST =
  import.meta.env.VITE_REPORTING_URL ?? (import.meta.env.DEV ? "" : "http://localhost:5062");

export type WebDocumentReportViewerProps = {
  /** Tên báo cáo phía BE (IReportProviderAsync), ví dụ StudentList */
  reportUrl?: string;
  /** Gốc API báo cáo (không qua /api proxy) — cùng host với DXXRDV */
  reportingHost?: string;
  invokeAction?: string;
  className?: string;
  /** Chiều cao vùng xem, ví dụ "70vh" hoặc 600 */
  height?: string | number;
};

export function WebDocumentReportViewer({
  reportUrl = "StudentList",
  reportingHost = DEFAULT_REPORTING_HOST,
  invokeAction = "/DXXRDV",
  className,
  height = "100vh",
}: WebDocumentReportViewerProps) {
  const viewerRef = useRef<HTMLDivElement>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const el = viewerRef.current;
    if (!el) return;
    setError(null);
    let disposed = false;
    let host: HTMLDivElement | null = null;
    let usedJqueryViewer = false;
    let watchdogTimer: number | null = null;

    const init = async () => {
      try {
        if (typeof window !== "undefined") {
          const w = window as unknown as {
            jQuery?: unknown;
            $?: unknown;
            ko?: unknown;
          };
          w.jQuery = jqueryLib;
          w.$ = jqueryLib;
          w.ko = ko;
        }

        await import("devexpress-reporting/dx-webdocumentviewer");

        if (disposed) return;
        if (!ko.bindingHandlers?.dxReportViewer) {
          setError("Không tải được DevExpress Web Document Viewer.");
          return;
        }

        host = document.createElement("div");
        host.className = "dx-viewport";
        host.style.height = "100%";
        host.style.width = "100%";
        host.style.position = "relative";
        el.innerHTML = "";
        el.appendChild(host);

        const options = {
          reportUrl,
          requestOptions: {
            host: reportingHost,
            invokeAction,
          },
        };

        const jq = jqueryLib as unknown as {
          fn?: {
            dxReportViewer?: (options: unknown) => unknown;
          };
          (node: HTMLElement): {
            dxReportViewer: (arg: unknown) => unknown;
          };
        };

        if (jq?.fn?.dxReportViewer) {
          usedJqueryViewer = true;
          jq(host).dxReportViewer(options);
          scheduleViewerLayoutRefresh();
          watchdogTimer = window.setTimeout(() => {
            if (!host) return;
            const mounted = host.querySelector(
              ".dxrd-preview,.dxrd-designer,.dxrd-toolbar-wrapper,.dxrd-error-page",
            );
            if (!mounted) {
              setError("DevExpress đã gọi API thành công nhưng không mount được giao diện viewer.");
            } else {
              scheduleViewerLayoutRefresh();
            }
          }, 1200);
          return;
        }

        if (!ko.bindingHandlers?.dxReportViewer) {
          setError("Không tải được DevExpress Web Document Viewer.");
          return;
        }

        host.setAttribute("data-bind", "dxReportViewer: viewerOptions");
        const vm = {
          viewerOptions: {
            reportUrl,
            requestOptions: {
              host: reportingHost,
              invokeAction,
            },
          },
        } as const;
        ko.applyBindings(vm, host);
        scheduleViewerLayoutRefresh();
        watchdogTimer = window.setTimeout(() => {
          if (!host) return;
          const mounted = host.querySelector(
            ".dxrd-preview,.dxrd-designer,.dxrd-toolbar-wrapper,.dxrd-error-page",
          );
          if (!mounted) {
            setError("DevExpress đã gọi API thành công nhưng không mount được giao diện viewer.");
          } else {
            scheduleViewerLayoutRefresh();
          }
        }, 1200);
      } catch (e) {
        const message =
          e instanceof Error && e.message
            ? ` (${e.message})`
            : "";
        setError(`Khởi tạo trình xem báo cáo thất bại${message}.`);
      }
    };

    void init();

    return () => {
      disposed = true;
      if (watchdogTimer !== null) {
        window.clearTimeout(watchdogTimer);
      }
      try {
        if (host) {
          if (usedJqueryViewer) {
            const jq = jqueryLib as unknown as {
              (node: HTMLElement): {
                dxReportViewer: (arg: string) => unknown;
              };
            };
            jq(host).dxReportViewer("dispose");
          } else {
            ko.cleanNode(host);
          }
        }
      } catch {
        /* ignore */
      }
      el.innerHTML = "";
    };
  }, [reportUrl, reportingHost, invokeAction]);

  const h = typeof height === "number" ? `${height}px` : height;

  return error ? (
    <div
      className={cn("edu-pay-web-document-viewer", className)}
      style={{ height: h, minHeight: h, width: "100%" }}
    >
      <div className="flex h-full items-center justify-center text-sm text-red-600">
        {error}
      </div>
    </div>
  ) : (
    <div
      ref={viewerRef}
      className={cn("edu-pay-web-document-viewer", className)}
      style={{ height: h, minHeight: h, width: "100%" }}
    />
  );
}
