import { useMemo, useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { Eye, EyeOff, Lock } from 'lucide-react';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/authService';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';

/**
 * Reset password screen:
 * - used for both register (create password) and forgot password flows.
 * Query params:
 * - purpose=register|forgot
 * - email=...
 */
export function ResetPasswordPage() {
  const navigate = useNavigate();
  const [params] = useSearchParams();

  const purpose = params.get('purpose') ?? 'forgot';
  const email = params.get('email') ?? '';

  const [show1, setShow1] = useState(false);
  const [show2, setShow2] = useState(false);
  const [p1, setP1] = useState('');
  const [p2, setP2] = useState('');
  const [submitError, setSubmitError] = useState('');

  const strength = useMemo(() => {
    const lengthOk = p1.length >= 8;
    const upperOk = /[A-Z]/.test(p1);
    const lowerOk = /[a-z]/.test(p1);
    const digitOrSpecialOk = /[0-9\W]/.test(p1);

    const score = [lengthOk, upperOk, lowerOk, digitOrSpecialOk].filter(Boolean).length;
    return { lengthOk, upperOk, lowerOk, digitOrSpecialOk, score };
  }, [p1]);

  const canSubmit = p1 && p2 && p1 === p2 && strength.score >= 3;

  const submit = useMutation({
    mutationFn: async () => {
      if (purpose === 'register') {
        return authService.completeRegister(email, p1);
      }
      return authService.resetPassword(email, p1);
    },
    onMutate: () => setSubmitError(''),
    onSuccess: () => {
      toast.success(purpose === 'register' ? 'Đăng ký tài khoản thành công' : 'Đổi mật khẩu thành công');
      navigate('/login', { replace: true });
    },
    onError: (e: unknown) => {
      const message =
        e instanceof AxiosError
          ? (e.response?.data as { detail?: string; message?: string } | undefined)?.detail ??
            (e.response?.data as { detail?: string; message?: string } | undefined)?.message ??
            'Thao tác thất bại'
          : 'Thao tác thất bại';
      setSubmitError(message);
      toast.error(message);
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  return (
    <div className="min-h-screen bg-gray-50 flex items-center justify-center p-6">
      <Card className="w-full max-w-md rounded-2xl border border-none shadow-sm">
        <CardHeader className="text-center space-y-3">
          <div className="mx-auto h-24 w-24 rounded-2xl bg-white shadow grid place-items-center">
            <Lock className="h-20 w-20 text-green-600" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-bold text-black">Thiết lập mật khẩu mới</CardTitle>
            <p className="text-sm text-muted-foreground">
              Vui lòng nhập mật khẩu mới và xác nhận lại để hoàn tất
            </p>
          </div>
        </CardHeader>
        <CardContent className="space-y-5">
          <div className="space-y-2 text-left">
            <label className="text-sm font-semibold">Mật khẩu mới</label>
            <div className="relative">
              <Input
                value={p1}
                onChange={(e) => {
                  setP1(e.target.value.replace(/\s/g, ''));
                  if (submitError) setSubmitError('');
                }}
                type={show1 ? 'text' : 'password'}
                placeholder="Nhập mật khẩu mới"
                className="h-12 pr-10 focus-visible:ring-black"
              />
              <button
                type="button"
                onClick={() => setShow1((v) => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
                aria-label="Toggle password visibility"
              >
                {show1 ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>

            {/* Password strength bar */}
            <div className="h-2 w-full rounded-full bg-muted">
              <div
                className={[
                  'h-2 rounded-full transition-all',
                  strength.score <= 1 ? 'bg-red-500' : strength.score === 2 ? 'bg-orange-500' : 'bg-green-500',
                ].join(' ')}
                style={{ width: `${(strength.score / 4) * 100}%` }}
              />
            </div>

            <ul className="text-xs text-muted-foreground space-y-1">
              <li className={strength.lengthOk ? 'text-green-600' : ''}>- Ít nhất 8 ký tự.</li>
              <li className={strength.upperOk && strength.lowerOk ? 'text-green-600' : ''}>
                - Có chữ hoa và chữ thường.
              </li>
              <li className={strength.digitOrSpecialOk ? 'text-green-600' : ''}>
                - Có ít nhất 1 chữ số hoặc ký tự đặc biệt.
              </li>
            </ul>
          </div>

          <div className="space-y-2 text-left">
            <label className="text-sm font-semibold">Xác nhận mật khẩu</label>
            <div className="relative">
              <Input
                value={p2}
                onChange={(e) => {
                  setP2(e.target.value.replace(/\s/g, ''));
                  if (submitError) setSubmitError('');
                }}
                type={show2 ? 'text' : 'password'}
                placeholder="Nhập lại mật khẩu mới"
                className={[
                  'h-12 pr-10 focus-visible:ring-black',
                  p2 && p1 !== p2 ? 'border-red-500 focus-visible:ring-red-500' : '',
                ].join(' ')}
                onPaste={(e) => e.preventDefault()}
              />
              <button
                type="button"
                onClick={() => setShow2((v) => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
                aria-label="Toggle password visibility"
              >
                {show2 ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>
            {p2 && p1 !== p2 ? (
              <div className="text-xs text-red-500">Mật khẩu không khớp</div>
            ) : null}
          </div>

          {submitError ? <div className="text-sm text-red-500">{submitError}</div> : null}

          <Button
            className="h-12 w-full bg-black text-white hover:bg-black/90"
            disabled={!canSubmit || submit.isPending}
            onClick={() => submit.mutate()}
          >
            {submit.isPending ? 'Đang xử lý...' : 'Xác nhận thay đổi'}
          </Button>
        </CardContent>
      </Card>
    </div>
  );
}
