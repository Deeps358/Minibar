"use client";

import { Button } from "@/shared/components/ui/button";
import { useCounter } from "@/shared/hooks/use-counter";

export default function Counter() {
  const { counter, click, isWin } = useCounter();

  return (
    <div className="flex flex-col gap-5">
      <CoolCount count={counter} />
      <Button onClick={click} className="w-fit">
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
