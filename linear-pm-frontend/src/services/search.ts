import { http } from '@/lib/http';
import type { GlobalSearchResponse } from '@/types';

export const searchService = {
  global: (query: string) =>
    http<GlobalSearchResponse>(`/search/global?query=${encodeURIComponent(query)}`),
};







