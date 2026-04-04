import { apiClient } from "@/shared/api/axios-instance";

export type GetAllGroupsDto = {
  groups: Group[];
  page?: number | null;
  size?: number | null;
  groupCount?: number | null;
};

export type GetGroupsRequest = {
  page: number;
  size: number;
};

export const groupsApi = {
  getGroups: async (request: GetGroupsRequest): Promise<Group[]> => {
    const response = await apiClient.get<GetAllGroupsDto>("/Group/get", {
      params: request,
    });

    return response.data.groups || [];
  },
};
