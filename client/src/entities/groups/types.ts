type GroupNameDto = {
  name_Rus: string;
  name_Eng: string;
};

type Group = {
  id: string;
  name: GroupNameDto;
  path: string;
  parentId?: string;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
};
