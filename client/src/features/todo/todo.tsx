"use client";

import { Button } from "@/shared/components/ui/button";
import { Input } from "@/shared/components/ui/input";
import { Card, CardContent, CardHeader, CardTitle } from "@/shared/components/ui/card";
import { Badge } from "@/shared/components/ui/badge";
import { useState } from "react";
import { Checkbox } from "@/shared/components/ui/checkbox";

type Todo = {
  id: number;
  text: string;
  completed: boolean;
};

export default function Todo() {
  const [todos, setTodos] = useState<Todo[]>([
    { id: 1, text: "Подготовить ингридиенты", completed: true },
    { id: 2, text: "Смешать", completed: false },
    { id: 3, text: "Подать клиенту", completed: false },
  ]);

  const [input, setInput] = useState("");

  const addTodo = () => {
    const newTodo: Todo = {
      id: todos.length + 1,
      text: input,
      completed: false,
    };

    const newTodos = [...todos, newTodo];

    setTodos(newTodos);
  };

  const toggleTodo = (id: number) => {
    setTodos((prevTodos) =>
      prevTodos.map((todo) => {
        if (todo.id === id) {
          return { ...todo, completed: !todo.completed };
        }
        return todo;
      }),
    );
  };

  return (
    <Card className="w-full max-w-2xl mx-auto">
      <CardHeader>
        <CardTitle>Список дел</CardTitle>
      </CardHeader>
      <CardContent className="space-y-3">
        <div className="flex gap-2 pt-3 py-4">
          <Input
            placeholder="Название"
            className="flex-1"
            value={input}
            onChange={(event) => setInput(event.target.value)}
          />
          <Button onClick={addTodo}>Добавить в список</Button>
        </div>

        {todos.map((todo) => (
          <Card
            key={todo.id}
            className="items-center flex rounded-lg border bg-card"
          >
            <CardContent className="flex items-center justify-between w-full py-3">
              <div className="flex items-center gap-3">
                <Checkbox
                  checked={todo.completed}
                  onClick={() => toggleTodo(todo.id)}
                />
                <CardTitle
                  className={
                    todo.completed ? "line-through text-muted-foreground" : ""
                  }
                >
                  {todo.text}
                </CardTitle>
              </div>
              <Badge variant={todo.completed ? "secondary" : "default"}>
                {todo.completed ? "Выполнено" : "В процессе"}
              </Badge>
            </CardContent>
          </Card>
        ))}
      </CardContent>
    </Card>
  );
}
