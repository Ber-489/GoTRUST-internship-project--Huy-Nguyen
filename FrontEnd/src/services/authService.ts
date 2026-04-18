import { http } from '@/shared/api/http';

/**
 * Auth API client for login/logout, register OTP flow,
 * and forgot-password OTP flow.
 * Refresh-token flow is handled by HTTP interceptor.
 */

export type LoginRequest = {
  identifier: string;
  password: string;
  rememberMe: boolean;
};

export type UserProfileDto = {
  id: string;
  fullName: string;
  email: string;
  role: string;
  phoneNumber?: string | null;
  isActive?: boolean;
};

export type LoginResponse = {
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
  user: UserProfileDto;
};

export const authService = {
  async login(body: LoginRequest): Promise<LoginResponse> {
    const res = await http.post<LoginResponse>('/auth/login', body);
    return res.data;
  },

  async logout(refreshToken?: string | null): Promise<void> {
    await http.post('/auth/logout', { refreshToken: refreshToken ?? null });
  },

  async requestRegisterOtp(email: string): Promise<void> {
    await http.post('/auth/register/request-otp', { email });
  },

  async verifyRegisterOtp(email: string, otp: string): Promise<void> {
    await http.post('/auth/register/verify-otp', { email, otp });
  },

  async completeRegister(email: string, newPassword: string): Promise<void> {
    await http.post('/auth/register/complete', { email, newPassword });
  },

  async requestForgotOtp(email: string): Promise<void> {
    await http.post('/auth/forgot/request-otp', { email });
  },

  async verifyForgotOtp(email: string, otp: string): Promise<void> {
    await http.post('/auth/forgot/verify-otp', { email, otp });
  },

  async resetPassword(email: string, newPassword: string): Promise<void> {
    await http.post('/auth/forgot/reset-password', { email, newPassword });
  },
};
