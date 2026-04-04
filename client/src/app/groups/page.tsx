"use client";

import { useEffect, useState } from "react";
import { groupsApi } from "@/entities/groups/api";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/shared/components/ui/card";
import { Badge } from "@/shared/components/ui/badge";

const PAGE_SIZE = 9;

export default function Groups() {
  const [groups, setGroups] = useState<Group[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [page, setPage] = useState(1);

  useEffect(() => {
    groupsApi
      .getGroups({ page: page, size: PAGE_SIZE })
      .then((data) => {
        setGroups(data);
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
      <h1 className="text-3xl font-bold mb-8">Группы алкоголя</h1>
      {error && (
        <div className="bg-destructive/15 text-destructive text-center py-4 rounded-lg mb-8">
          {error}
        </div>
      )}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {groups?.map((group) => (
          <Card key={group.id}>
            <CardHeader>
              <CardTitle>{group.name.name_Rus}</CardTitle>
              <CardDescription>
                {group.name?.name_Eng && (
                  <span className="block">Eng: {group.name.name_Eng}</span>
                )}
                {group.path && (
                  <span className="block">Путь: {group.path}</span>
                )}
              </CardDescription>
            </CardHeader>
            <CardContent>
              <div className="flex items-center justify-between">
                <span className="text-xs text-gray-500">ID: {group.id}</span>
                <Badge variant={group.isActive ? "default" : "secondary"}>
                  {group.isActive ? "Активна" : "Неактивна"}
                </Badge>
              </div>
              {group.parentId && (
                <p className="text-sm text-muted-foreground mt-2">
                  Родительская группа: {group.parentId.slice(0, 8)}...
                </p>
              )}
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
