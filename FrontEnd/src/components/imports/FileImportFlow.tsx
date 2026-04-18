import { useMemo, useRef, useState, type ReactNode } from 'react';
import { useNavigate } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import {
  Dialog,
  DialogContent,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog';
import { Download, FileSpreadsheet, Upload } from 'lucide-react';

type ImportResult = {
  imported: number;
  message?: string;
};

type FileImportFlowProps = {
  title: string;
  description: string;
  backUrl: string;
  continueUrl: string;
  templateTitle: string;
  templateDescription: string;
  templateHref: string;
  templateDownloadName: string;
  chooseFileLabel: string;
  uploadAreaTitle: string;
  uploadAreaSubtitle: string;
  supportedFormatsText: string;
  accept: string;
  successTitle?: string;
  successMessage?: (result: ImportResult) => string;
  importAction: (file: File) => Promise<ImportResult>;
  beforeConfirmErrors?: string[];
  waitingTitle?: string;
  waitingDescription?: string;
  confirmTitle?: string;
  confirmDescription?: (fileName: string) => ReactNode;
  onReset?: () => void;
};

export function FileImportFlow(props: FileImportFlowProps) {
  const navigate = useNavigate();
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const steps = useMemo(() => ['Tải lên tệp', 'Xác nhận', 'Hoàn tất'], []);
  const [step, setStep] = useState(0);
  const [file, setFile] = useState<File | null>(null);
  const [isDragging, setIsDragging] = useState(false);
  const [confirmOpen, setConfirmOpen] = useState(false);
  const [errorDialogMessage, setErrorDialogMessage] = useState('');
  const [resultMessage, setResultMessage] = useState('');
  const [importedCount, setImportedCount] = useState(0);

  const getErrorMessage = (error: unknown, fallback: string) => {
    if (!(error instanceof AxiosError)) return fallback;
    const data = error.response?.data as
      | { detail?: string; message?: string; title?: string; errors?: Record<string, string[]> }
      | string
      | undefined;

    if (typeof data === 'string') return data;
    const fieldErrors = data?.errors
      ? Object.values(data.errors)
          .flat()
          .filter(Boolean)
      : [];

    if (fieldErrors.length > 0) {
      return [data?.detail, ...fieldErrors].filter(Boolean).join('; ');
    }

    return data?.detail ?? data?.message ?? data?.title ?? fallback;
  };

  const upload = useMutation({
    mutationFn: async (selectedFile: File) => props.importAction(selectedFile),
    onSuccess: (res) => {
      setConfirmOpen(false);
      setImportedCount(res.imported);
      setResultMessage(props.successMessage?.(res) ?? `Đã nhập thành công ${res.imported} bản ghi.`);
      setStep(2);
      toast.success('Tải tệp lên thành công');
    },
    onError: (error) => {
      const message = getErrorMessage(error, 'Tải tệp lên thất bại');
      setConfirmOpen(false);
      setStep(0);
      setFile(null);
      setImportedCount(0);
      setResultMessage('');
      setErrorDialogMessage(message);
      props.onReset?.();
    },
  });

  function handleFileSelected(selectedFile: File | null) {
    if (!selectedFile) return;
    setFile(selectedFile);
    setResultMessage('');
    setImportedCount(0);
    setStep(1);
  }

  function openFilePicker() {
    fileInputRef.current?.click();
  }

  function resetToStepOne() {
    setFile(null);
    setStep(0);
    setConfirmOpen(false);
    setResultMessage('');
    setImportedCount(0);
    props.onReset?.();
  }

  const canConfirm = !!file && (props.beforeConfirmErrors?.length ?? 0) === 0;

  return (
    <div className="space-y-4">
      <div>
        <h2 className="text-2xl font-bold">{props.title}</h2>
        <p className="text-sm text-muted-foreground">{props.description}</p>
      </div>

      <input
        ref={fileInputRef}
        type="file"
        accept={props.accept}
        className="hidden"
        onChange={(e) => handleFileSelected(e.target.files?.[0] ?? null)}
      />

      <div className="rounded-2xl border bg-white p-4 shadow-sm">
        <Card className="rounded-2xl border-0 shadow-none">
          <CardHeader>
            <div className="flex items-center justify-center gap-6">
              {steps.map((label, index) => {
                const isActive = index <= step;
                const isCurrent = index === step;

                return (
                  <div key={label} className="flex items-center gap-2">
                    <div
                      className={[
                        'grid h-6 w-6 place-items-center rounded-full text-xs font-semibold',
                        isActive ? 'bg-black text-white' : 'border border-gray-100 bg-gray-100 text-muted-foreground',
                      ].join(' ')}
                    >
                      {index + 1}
                    </div>
                    <div className={isCurrent || isActive ? 'text-sm font-semibold' : 'text-sm text-muted-foreground'}>
                      {label}
                    </div>
                  </div>
                );
              })}
            </div>
          </CardHeader>

          <CardContent className="space-y-4">
            {step === 0 && (
              <>
                <div
                  className={`cursor-pointer rounded-2xl border border-dashed p-12 text-center transition ${
                    isDragging ? 'border-blue-500 bg-blue-100' : 'border-blue-300 bg-blue-50 hover:bg-blue-100'
                  }`}
                  onClick={openFilePicker}
                  onDragOver={(e) => {
                    e.preventDefault();
                    setIsDragging(true);
                  }}
                  onDragLeave={() => setIsDragging(false)}
                  onDrop={(e) => {
                    e.preventDefault();
                    setIsDragging(false);
                    handleFileSelected(e.dataTransfer.files?.[0] ?? null);
                  }}
                  role="button"
                  tabIndex={0}
                >
                  <div className="mx-auto mb-4 grid h-14 w-14 place-items-center rounded-full border border-blue-200 bg-white text-blue-600 shadow-sm">
                    <FileSpreadsheet className="h-6 w-6" />
                  </div>
                  <div className="text-base font-semibold text-gray-800">{props.uploadAreaTitle}</div>
                  <div className="text-sm text-gray-500">{props.uploadAreaSubtitle}</div>
                  <div className="mt-4 flex justify-center">
                    <Button type="button" className="bg-blue-600 text-white hover:bg-blue-700">
                      <Upload className="h-4 w-4" /> {props.chooseFileLabel}
                    </Button>
                  </div>
                  <div className="mt-3 text-xs text-gray-400">{props.supportedFormatsText}</div>
                </div>

                <div className="flex items-start gap-4 rounded-2xl border border-blue-200 bg-blue-50 p-5">
                  <div className="grid h-10 w-10 place-items-center rounded-lg bg-blue-100 text-blue-600">
                    <Download className="h-5 w-5" />
                  </div>
                  <div className="flex-1">
                    <div className="text-sm font-semibold text-black">{props.templateTitle}</div>
                    <div className="mt-1 text-xs text-blue-600">{props.templateDescription}</div>
                    <div className="mt-3">
                      <a
                        href={props.templateHref}
                        download={props.templateDownloadName}
                        className="inline-flex h-10 items-center gap-2 rounded-md border border-blue-300 bg-white px-4 text-sm font-medium text-blue-700 hover:bg-blue-50"
                      >
                        <Download className="h-4 w-4" /> Tải xuống mẫu
                      </a>
                    </div>
                  </div>
                </div>

                <div className="mt-4 flex justify-between">
                  <Button
                    variant="outline"
                    className="border border-gray-300 bg-white text-black"
                    onClick={() => navigate(props.backUrl)}
                  >
                    &lt; Quay lại
                  </Button>

                  <Button className="cursor-not-allowed bg-gray-400 text-white" disabled>
                    Tiếp tục &gt;
                  </Button>
                </div>
              </>
            )}

            {step === 1 && (
              <div className="space-y-4">
                <div className="space-y-2 rounded-2xl border border-gray-200 bg-gray-50 p-5">
                  <div className="text-sm font-semibold">Tệp đã chọn</div>
                  <div className="text-sm">{file?.name ?? '-'}</div>
                  <div className="text-xs text-muted-foreground">
                    {file ? `${(file.size / 1024 / 1024).toFixed(2)} MB` : 'Chưa có tệp'}
                  </div>
                  {props.beforeConfirmErrors?.map((error) => (
                    <div key={error} className="text-xs text-red-500">
                      {error}
                    </div>
                  ))}
                </div>

                <div className="flex justify-between gap-2">
                  <Button variant="outline" onClick={resetToStepOne}>
                    Quay lại
                  </Button>
                  <Button
                    className="bg-black text-white hover:bg-black/90"
                    disabled={!canConfirm}
                    onClick={() => setConfirmOpen(true)}
                  >
                    Xác nhận
                  </Button>
                </div>
              </div>
            )}

            {step === 2 && (
              <div className="space-y-4 text-center">
                <CardTitle>{props.successTitle ?? 'Hoàn tất'}</CardTitle>
                <div className="text-sm text-muted-foreground">{resultMessage}</div>
                <div className="text-sm font-medium">Số bản ghi đã tạo: {importedCount}</div>
                <div className="flex justify-between gap-2">
                  <Button variant="outline" onClick={resetToStepOne}>
                    Nhập tệp khác
                  </Button>
                  <Button className="bg-black text-white hover:bg-black/90" onClick={() => navigate(props.continueUrl)}>
                    Tiếp tục
                  </Button>
                </div>
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      <Dialog open={confirmOpen} onOpenChange={setConfirmOpen}>
        <DialogContent className="bg-white">
          <DialogHeader>
            <DialogTitle>{props.confirmTitle ?? 'Xác nhận tải tệp lên'}</DialogTitle>
          </DialogHeader>
          <div className="text-sm text-muted-foreground">
            {props.confirmDescription?.(file?.name ?? '') ?? (
              <>
                Bạn có chắc chắn muốn tải tệp <span className="font-medium text-black">{file?.name}</span> lên hệ thống?
              </>
            )}
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setConfirmOpen(false)} disabled={upload.isPending}>
              Hủy
            </Button>
            <Button
              className="bg-black text-white hover:bg-black/90"
              onClick={() => file && upload.mutate(file)}
              disabled={!file || upload.isPending}
            >
              Đồng ý
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog open={upload.isPending}>
        <DialogContent className="bg-white [&>button]:hidden">
          <DialogHeader>
            <DialogTitle>{props.waitingTitle ?? 'Đang tải tệp lên'}</DialogTitle>
          </DialogHeader>
          <div className="text-sm text-muted-foreground">
            {props.waitingDescription ?? 'Hệ thống đang xử lý tệp của bạn. Vui lòng chờ trong giây lát.'}
          </div>
        </DialogContent>
      </Dialog>

      <Dialog open={!!errorDialogMessage} onOpenChange={() => setErrorDialogMessage('')}>
        <DialogContent className="bg-white">
          <DialogHeader>
            <DialogTitle>Tải tệp thất bại</DialogTitle>
          </DialogHeader>
          <div className="text-sm text-muted-foreground">{errorDialogMessage}</div>
          <DialogFooter>
            <Button className="bg-black text-white hover:bg-black/90" onClick={() => setErrorDialogMessage('')}>
              Đóng
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
