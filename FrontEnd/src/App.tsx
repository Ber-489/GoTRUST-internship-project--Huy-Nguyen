import { AppRoutes } from '@/routes/AppRoutes';
import { useKoIntegration } from "@devexpress/analytics-core/analytics-internal";
import jquery from "jquery";
import ko from "knockout";
import "devextreme/integration/knockout";
import "devexpress-reporting/dx-viewer-templates.generated";
import "devexpress-reporting/dx-viewer-bindings.generated";
import "devextreme/dist/css/dx.light.css";
import "@devexpress/analytics-core/dist/css/dx-analytics.common.css";
import "@devexpress/analytics-core/dist/css/dx-analytics.light.css";
import "devexpress-reporting/dist/css/dx-reporting-skeleton-screen.css";
import "devexpress-reporting/dist/css/dx-webdocumentviewer.css";

if (typeof window !== "undefined") {
  const w = window as unknown as {
    jQuery?: unknown;
    $?: unknown;
    ko?: unknown;
  };
  w.jQuery = jquery;
  w.$ = jquery;
  w.ko = ko;
  // Web Document Viewer dùng Knockout; phải bật KoEngine trước khi bind.
  // (Module designer gọi useKoIntegration ở top-level; viewer KO binding thì không.)
  useKoIntegration();
}

export default function App() {
  return <AppRoutes />;
}
