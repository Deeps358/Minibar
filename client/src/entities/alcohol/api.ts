import { apiClient } from "@/shared/api/axios-instance";

export type CreateAlcoholRequest = {
  name: string;
  abv?: string;
  alcoInfo?: AlcoInfoDto;
  groupId: string;
  isActiove: boolean;
};

export type GetAlcoholRequest = {
  page: number;
  size: number;
};

export type Envelope<T = unknown> = {
  result: T | null;
  error: ApiError | null;
  isError: boolean;
  timeGenerated: string;
};

export type ApiError = {
  messages: ErrorMessage[];
  type: ErrorType;
};

export type ErrorMessage = {
  code: string;
  message: string;
  invalidField?: string | null;
};

export type ErrorType = "validation" | "not_found" | "failure" | "conflict";

export type GetAllAlcoholDto = {
  alcohols: Alcohol[];
  page?: number | null;
  size?: number | null;
  alcoCount?: number | null;
};

export const alcoholApi = {
  getAlcohol: async (request: GetAlcoholRequest): Promise<Alcohol[]> => {
    const response = await apiClient.get<GetAllAlcoholDto>("/Alcohol/get", {
      params: request,
    });

    return response.data.alcohols || [];
  },

  createAlcohol: async (request: CreateAlcoholRequest) => {
    const response = await apiClient.post("/Alcohol/create", request);

    return response.data;
  },
};
