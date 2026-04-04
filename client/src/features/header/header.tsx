import Link from "next/link";
import Image from "next/image";
import {
  Avatar,
  AvatarFallback,
  AvatarImage,
} from "@/shared/components/ui/avatar";
import { routes } from "@/shared/routes";
import { SidebarTrigger } from "@/shared/components/ui/sidebar";

export default function Header() {
  return (
    <header className="sticky top-0 z-10 flex items-center justify-between border-b bg-background px-4 py-2">
      <div className="flex items-center gap-6">
        <SidebarTrigger className="md:hidden" />
        <Link href={routes.home} className="flex items-center gap-2">
          <Image
            src="/PapuBarmen2.jpg"
            alt="Minibar logo"
            width={40}
            height={40}
            className="rounded-full"
          />
          <span className="text-lg font-semibold">Minibar</span>
        </Link>
        <nav className="flex items-center gap-4">
          <Link
            href={routes.counter}
            className="text-sm text-muted-foreground hover:text-foreground"
          >
            Counter
          </Link>
          <Link
            href={routes.todo}
            className="text-sm text-muted-foreground hover:text-foreground"
          >
            Todo
          </Link>
        </nav>
      </div>
      <Avatar>
        <AvatarImage src="/avatar.jpg" alt="User avatar" />
        <AvatarFallback>U</AvatarFallback>
      </Avatar>
    </header>
  );
}
