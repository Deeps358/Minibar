"use client";

import { useEffect, useState } from "react";
import { alcoholApi } from "@/entities/alcohol/api";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card";
import { Badge } from "@/shared/components/ui/badge";

const PAGE_SIZE = 9;

export default function Alcohol() {
  const [alcohols, setAlcohols] = useState<Alcohol[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [page, setPage] = useState(1);

  useEffect(() => {
    alcoholApi
      .getAlcohol({ page: page, size: PAGE_SIZE })
      .then((data) => {
        setAlcohols(data);
        setError(null);
      })
      .catch((err) => {
        setError(err instanceof Error ? err.message : "Неизвестная ошибка");
      })
      .finally(() => {
        setIsLoading(false);
      });
  }, []);

  if (isLoading) {
    return <div className="text-center py-8">Загрузка...</div>;
  }

  return (
    <div className="container mx-auto py-8 px-4">
      <h1 className="text-3xl font-bold mb-8">Алкоголь</h1>
      {error && (
        <div className="bg-destructive/15 text-destructive text-center py-4 rounded-lg mb-8">
          {error}
        </div>
      )}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {alcohols?.map((alcohol) => (
          <Card key={alcohol.id}>
            <CardHeader>
              <CardTitle>{alcohol.name}</CardTitle>
              <CardDescription>
                {alcohol.alcoInfo?.brand && (
                  <span className="block">Бренд: {alcohol.alcoInfo.brand}</span>
                )}
                {alcohol.abv && (
                  <span className="block">Крепость: {alcohol.abv}%</span>
                )}
              </CardDescription>
            </CardHeader>
            <CardContent>
              <div className="flex items-center justify-between">
                {alcohol.alcoInfo?.price && (
                  <span className="font-semibold">
                    {alcohol.alcoInfo.price} ₽
                  </span>
                )}
                <Badge variant={alcohol.isActive ? "default" : "secondary"}>
                  {alcohol.isActive ? "Активен" : "Неактивен"}
                </Badge>
              </div>
              {alcohol.alcoInfo?.country_Origin && (
                <p className="text-sm text-muted-foreground mt-2">
                  Страна происхождения: {alcohol.alcoInfo.country_Origin}
                </p>
              )}
              {alcohol.alcoInfo?.country_Origin && (
                <p className="text-sm text-muted-foreground mt-2">
                  Страна разлива: {alcohol.alcoInfo.country_Spill}
                </p>
              )}
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
