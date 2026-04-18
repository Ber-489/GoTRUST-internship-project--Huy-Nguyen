import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Mail } from 'lucide-react';
import { AxiosError } from 'axios';
import { toast } from 'sonner';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/authService';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Input } from '@/components/ui/input';

/**
 * Forgot password step 1: request OTP to email.
 * Calls POST /api/auth/forgot/request-otp then navigates to OTP screen.
 */
export function ForgotPasswordPage() {
  const navigate = useNavigate();
  const [email, setEmail] = useState('');
  const [error, setError] = useState('');
  const isValidEmail = /\S+@\S+\.\S+/.test(email);

  const send = useMutation({
    mutationFn: () => authService.requestForgotOtp(email.trim()),
    onMutate: () => setError(''),
    onSuccess: () => {
      toast.success('Đã gửi mã OTP tới email của bạn');
      navigate(`/otp?purpose=forgot&email=${encodeURIComponent(email.trim())}`);
    },
    onError: (e: unknown) => {
      const message =
        e instanceof AxiosError
          ? (e.response?.data as { detail?: string; message?: string } | undefined)?.detail ??
            (e.response?.data as { detail?: string; message?: string } | undefined)?.message ??
            'Gửi OTP thất bại'
          : 'Gửi OTP thất bại';
      setError(message);
      toast.error(message);
      // eslint-disable-next-line no-console
      console.error(e);
    },
  });

  return (
    <div className="min-h-screen bg-gray-50 flex items-center justify-center p-6">
      <Card className="w-full max-w-lg rounded-2xl border border-gray-200 shadow-sm p-6">
        <CardHeader className="space-y-5 text-center pt-2">
          <div className="mx-auto h-24 w-24 rounded-2xl bg-white shadow grid place-items-center">
            <Mail className="h-16 w-16 text-blue-600" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl font-bold text-black">
              Quên mật khẩu
            </CardTitle>
            <p className="text-sm text-muted-foreground">
              Nhập email hoặc số điện thoại để nhận mã OTP đặt lại mật khẩu
            </p>
          </div>
        </CardHeader>
        <CardContent className="space-y-5 pt-2">
          <div className="space-y-2 text-left">
            <label className="text-sm font-semibold">
              Email hoặc số điện thoại
            </label>
            <Input
              className={[
                'h-12 bg-gray-50 focus-visible:ring-black',
                error ? 'border-red-500 focus-visible:ring-red-500' : '',
              ].join(' ')}
              placeholder="Nhập email"
              value={email}
              onChange={(e) => {
                setEmail(e.target.value);
                if (error) setError('');
              }}
              onBlur={() => {
                if (email && !isValidEmail) {
                  setError('Email không đúng định dạng.');
                }
              }}
              onKeyDown={(e) => {
                if (e.key === 'Enter' && isValidEmail && !send.isPending) {
                  send.mutate();
                }
              }}
            />
            {error ? <p className="text-xs text-red-500">{error}</p> : null}
          </div>

          <div className="flex gap-3">
            <Button
              asChild
              className="h-12 w-1/2 bg-gray-100 text-black hover:bg-gray-200"
            >
              <Link to="/login">← Quay lại</Link>
            </Button>
            <Button
              className="h-12 w-1/2 bg-black text-white hover:bg-black/90"
              disabled={!email || !isValidEmail || send.isPending}
              onClick={() => {
                if (!isValidEmail) {
                  setError('Email không đúng định dạng.');
                  return;
                }
                send.mutate();
              }}
            >
              {send.isPending ? "Đang gửi..." : "Gửi mã OTP"}
            </Button>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
