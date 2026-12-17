import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { UserDto, AuthResult } from '@/api/types';

export const useAuthStore = defineStore('auth', () => {
  const user = ref<UserDto | null>(null);
  const accessToken = ref<string | null>(null);
  const refreshToken = ref<string | null>(null);

  const setAuth = (result: AuthResult) => {
    user.value = result.user;
    accessToken.value = result.accessToken;
    refreshToken.value = result.refreshToken;
  };

  const logout = () => {
    user.value = null; accessToken.value = null; refreshToken.value = null;
  };

  return { user, accessToken, refreshToken, setAuth, logout };
});