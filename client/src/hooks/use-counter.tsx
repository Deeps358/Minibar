import { useState } from "react";

export function useCounter() {
  const [counter, setCounter] = useState(0);

  const isWin = counter >= 10;

  function click() {
    setCounter(counter + 1);
  }

  return { counter, click, isWin };
}
