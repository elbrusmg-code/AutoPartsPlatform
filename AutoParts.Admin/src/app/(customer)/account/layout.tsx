import { CustomerShell } from "@/components/customer/customer-shell"

export default function AccountLayout({
  children,
}: {
  children: React.ReactNode
}) {
  return <CustomerShell>{children}</CustomerShell>
}
