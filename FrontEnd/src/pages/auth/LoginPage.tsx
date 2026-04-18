import { useEffect, useMemo, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { AxiosError } from 'axios';
import { Eye, EyeOff } from 'lucide-react';
import { toast } from 'sonner';
import { useMutation } from '@tanstack/react-query';
import { authService } from '@/services/authService';
import { SESSION_EXPIRED_MESSAGE_KEY } from '@/services/interceptors';
import { saveTokens } from '@/shared/auth/token';
import { setAuthUser } from '@/shared/auth/user';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Checkbox } from '@/components/ui/checkbox';
import { Input } from '@/components/ui/input';
import logo from "@/assets/images/logo.png";

/**
 * UI spec: minimalist login card centered, with brand logo + title.
 * This page calls POST /api/auth/login.
 */
export function LoginPage() {
  const navigate = useNavigate();
  const [showPassword, setShowPassword] = useState(false);
  const [rememberMe, setRememberMe] = useState(true);

  const [identifier, setIdentifier] = useState('');
  const [password, setPassword] = useState('');

  const title = useMemo(() => 'Đăng nhập EduPay Portal', []);

  useEffect(() => {
    const sessionExpiredMessage = sessionStorage.getItem(SESSION_EXPIRED_MESSAGE_KEY);
    if (!sessionExpiredMessage) {
      return;
    }

    toast.error(sessionExpiredMessage);
    sessionStorage.removeItem(SESSION_EXPIRED_MESSAGE_KEY);
  }, []);

  const login = useMutation({
    mutationFn: () => authService.login({ identifier, password, rememberMe }),
    onSuccess: (res) => {
      saveTokens(res.accessToken, res.refreshToken, rememberMe);
      setAuthUser(res.user, rememberMe);
      toast.success('Đăng nhập thành công');
      navigate('/app', { replace: true });
    },
    onError: (err: unknown) => {
      const message =
        err instanceof AxiosError
          ? (err.response?.data as { detail?: string; message?: string } | undefined)?.detail ??
            (err.response?.data as { detail?: string; message?: string } | undefined)?.message ??
            'Đăng nhập thất bại'
          : 'Đăng nhập thất bại';
      toast.error(message);
      // For debugging, log full error in console.
      // eslint-disable-next-line no-console
      console.error(err);
    },
  });

  return (
    <div className="min-h-screen bg-gray-50 flex items-center justify-center p-6">
      <Card className="w-full max-w-xl rounded-2xl border border-gray-200 shadow-sm p-6">
        <CardHeader className="space-y-5 text-center pt-2">
          <div className="mx-auto p-3 rounded-3xl border border-gray-100 bg-white shadow-md inline-flex items-center justify-center">
            <img src={logo} alt="EduPay Logo" className="h-16 w-auto" />
          </div>
          <div className="space-y-1">
            <CardTitle className="text-2xl">
              <span className="text-black font-bold">Đăng nhập</span>{" "}
              <span className="text-orange-600 font-bold">EduPay Portal</span>
            </CardTitle>
            <p className="text-sm text-muted-foreground">
              Đăng nhập để tiếp tục sử dụng hệ thống quản lý giáo dục
            </p>
          </div>
        </CardHeader>

        <CardContent className="space-y-5 pt-2">
          <div className="space-y-2 text-left">
            <label className="text-sm font-semibold">
              Email hoặc Số điện thoại
            </label>
            <Input
              value={identifier}
              onChange={(e) => setIdentifier(e.target.value)}
              placeholder="name@example.com hoặc 0123456789"
              className="h-12 focus-visible:ring-black"
              onKeyDown={(e) => {
                if (e.key === 'Enter' && !login.isPending) {
                  login.mutate();
                }
              }}
            />
          </div>

          <div className="space-y-2 text-left">
            <label className="text-sm font-semibold">Mật khẩu</label>
            <div className="relative">
              <Input
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                placeholder="Nhập mật khẩu"
                type={showPassword ? "text" : "password"}
                className="h-12 pr-10 focus-visible:ring-black"
                onKeyDown={(e) => {
                  if (e.key === 'Enter' && !login.isPending) {
                    login.mutate();
                  }
                }}
              />
              <button
                type="button"
                onClick={() => setShowPassword((v) => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground hover:text-foreground"
                aria-label="Toggle password visibility"
              >
                {showPassword ? (
                  <EyeOff className="h-4 w-4" />
                ) : (
                  <Eye className="h-4 w-4" />
                )}
              </button>
            </div>
          </div>

          <div className="flex items-center justify-between">
            <label className="flex items-center gap-2 text-sm">
              <Checkbox
                checked={rememberMe}
                onCheckedChange={(v) => setRememberMe(Boolean(v))}
                className="border-black data-[state=checked]:bg-black data-[state=checked]:text-white data-[state=checked]:border-black"
              />
              Ghi nhớ đăng nhập
            </label>
            <Link
              to="/forgot-password"
              className="text-sm text-black hover:underline"
            >
              Quên mật khẩu?
            </Link>
          </div>

          <Button
            className="h-12 w-full rounded-lg bg-black text-white hover:bg-black/90"
            onClick={() => login.mutate()}
            disabled={login.isPending}
          >
            {login.isPending ? "Đang đăng nhập..." : "Đăng nhập"}
          </Button>

          <div className="text-sm text-muted-foreground">
            Chưa có tài khoản?{" "}
            <Link to="/register" className="text-black hover:underline">
              Đăng ký
            </Link>
          </div>

          {/* Keep a hidden title for accessibility */}
          <h1 className="sr-only">{title}</h1>
        </CardContent>
      </Card>
    </div>
  );
}
