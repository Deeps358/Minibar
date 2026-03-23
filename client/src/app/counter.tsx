"use client";

import { Button } from "@/components/ui/button";
import { useState } from "react";

export default function Counter() {
  const [counter, setCounter] = useState(0);
  const isWin = counter >= 10;

  function handleClick() {
    setCounter(counter + 1);
  }

  return (
    <div className="flex flex-col gap-5">
      <CoolCount count={counter} />
      <Button onClick={handleClick} className="w-fit">
        Увеличить
      </Button>

      {isWin && <span>Иди работай</span>}
    </div>
  );
}

type Props = {
  count: number;
};

function CoolCount({ count }: Props) {
  return <span className="text-red-500">{count}</span>;
}
