import { useEffect, useMemo, useRef, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { ShieldCheck } from 'lucide-react';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/authService';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';

/**
 * OTP screen (6 digits).
 * - Auto focus first input
 * - Auto move next / backspace previous
 * - Paste fills all 6
 *
 * Query params:
 * - purpose=register|forgot
 * - email=...
 */
export function OtpPage() {
  const navigate = useNavigate();
  const [params] = useSearchParams();

  const purpose = params.get('purpose') ?? 'forgot';
  const email = params.get('email') ?? '';

  const [digits, setDigits] = useState<string[]>(Array.from({ length: 6 }, () => ''));
  const [secondsLeft, setSecondsLeft] = useState(59);
  const [error, setError] = useState('');
  const inputsRef = useRef<Array<HTMLInputElement | null>>([]);

  const masked = useMemo(() => {
    if (!email) return '***';
    const [u, d] = email.split('@');
    const safeU = (u ?? '').slice(0, 2) + '****';
    return d ? `${safeU}@${d}` : safeU;
  }, [email]);

  const verify = useMutation({
    mutationFn: async () => {
      const otp = digits.join('');
      if (purpose === 'register') return authService.verifyRegisterOtp(email, otp);
      return authService.verifyForgotOtp(email, otp);
    },
    onMutate: () => setError(''),
    onSuccess: () => {
      toast.success('Xác thực OTP thành công');
      navigate(`/reset-password?purpose=${encodeURIComponent(purpose)}&email=${encodeURIComponent(email)}`);
    },
    onError: (e: unknown) => {
      const message =
        e instanceof AxiosError
          ? (e.response?.data as { detail?: string; message?: string } | undefined)?.detail ??
            (e.response?.data as { detail?: string; message?: string } | undefined)?.message ??
            'Mã OTP không chính xác, vui lòng kiểm tra lại'
          : 'Mã OTP không chính xác, vui lòng kiểm tra lại';
      setError(message);
      toast.error(message);
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  const resend = useMutation({
    mutationFn: async () => {
      if (purpose === 'register') return authService.requestRegisterOtp(email);
      return authService.requestForgotOtp(email);
    },
    onSuccess: () => {
      setDigits(Array.from({ length: 6 }, () => ''));
      setError('');
      setSecondsLeft(59);
      inputsRef.current[0]?.focus();
      toast.success('Đã gửi lại mã OTP');
    },
    onError: (e: unknown) => {
      const message =
        e instanceof AxiosError
          ? (e.response?.data as { detail?: string; message?: string } | undefined)?.detail ??
            (e.response?.data as { detail?: string; message?: string } | undefined)?.message ??
            'Gửi lại OTP thất bại'
          : 'Gửi lại OTP thất bại';
      toast.error(message);
      console.error(e);
    },
  });

  useEffect(() => {
    inputsRef.current[0]?.focus();
  }, []);

  useEffect(() => {
    if (secondsLeft <= 0) return;
    const timer = window.setTimeout(() => setSecondsLeft((prev) => prev - 1), 1000);
    return () => window.clearTimeout(timer);
  }, [secondsLeft]);

  function setDigit(i: number, value: string) {
    const v = value.replace(/\D/g, '').slice(-1);
    setDigits((prev) => {
      const next = [...prev];
      next[i] = v;
      return next;
    });
    if (error) setError('');
    if (v && i < 5) inputsRef.current[i + 1]?.focus();
  }

  function onKeyDown(i: number, e: React.KeyboardEvent<HTMLInputElement>) {
    if (e.key === 'Backspace' && !digits[i] && i > 0) {
      inputsRef.current[i - 1]?.focus();
    }
  }

  function onPaste(e: React.ClipboardEvent<HTMLInputElement>) {
    const text = e.clipboardData.getData('text').replace(/\D/g, '').slice(0, 6);
    if (!text) return;
    e.preventDefault();

    const next = text.split('');
    setDigits((prev) => prev.map((_, i) => next[i] ?? ''));

    const last = Math.min(text.length, 6) - 1;
    inputsRef.current[Math.max(0, last)]?.focus();
  }

  const otpValue = digits.join('');

  return (
    <div className="min-h-screen bg-gray-50 flex items-center justify-center p-6">
      <Card className="w-full max-w-md rounded-2xl border border-gray-200 shadow-sm">
        <CardHeader className="text-center space-y-3">
          <div className="mx-auto h-24 w-24 rounded-2xl bg-white shadow grid place-items-center">
            <ShieldCheck className="h-20 w-20 text-orange-600" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-bold text-black">Xác thực mã OTP</CardTitle>
            <p className="text-sm text-muted-foreground">
              Vui lòng nhập mã OTP gồm 6 chữ số đã được gửi đến {masked}
            </p>
          </div>
        </CardHeader>
        <CardContent className="space-y-6">
          <div className="flex justify-center gap-2">
            {digits.map((d, i) => (
              <input
                key={i}
                ref={(el) => {
                  inputsRef.current[i] = el;
                }}
                value={d}
                onChange={(e) => setDigit(i, e.target.value)}
                onKeyDown={(e) => onKeyDown(i, e)}
                onPaste={onPaste}
                inputMode="numeric"
                className={[
                  'h-14 w-12 rounded-lg border bg-white text-center text-lg font-semibold focus:outline-none focus:ring-2',
                  error ? 'border-red-500 focus:ring-red-500' : 'border-input focus:ring-black',
                ].join(' ')}
              />
            ))}
          </div>
          {error ? <p className="text-center text-sm text-red-500">{error}</p> : null}

          <div className="text-center text-sm text-muted-foreground">
            {secondsLeft > 0 ? (
              <span>Bạn không nhận được mã? Gửi lại sau ({secondsLeft}s)</span>
            ) : (
              <button
                type="button"
                className="font-medium text-orange-600 hover:underline disabled:text-muted-foreground"
                disabled={resend.isPending}
                onClick={() => resend.mutate()}
              >
                {resend.isPending ? 'Đang gửi lại...' : 'Gửi lại mã OTP'}
              </button>
            )}
          </div>

          <div className="flex gap-1">
            <Button variant="secondary" className="h-12 w-[45%]" onClick={() => navigate(-1)}>
              Hủy
            </Button>
            <Button
              className="h-12 w-[55%] bg-black text-white hover:bg-black/90"
              disabled={otpValue.length !== 6 || verify.isPending}
              onClick={() => verify.mutate()}
            >
              {verify.isPending ? 'Đang xác nhận...' : 'Xác nhận'}
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
