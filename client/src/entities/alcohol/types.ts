type Alcohol = {
  id: string;
  name: string;
  abv?: number;
  alcoInfo?: AlcoInfoDto;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
};

type AlcoInfoDto = {
  brand: string;
  country_Origin: string;
  country_Spill: string;
  price: number;
};
