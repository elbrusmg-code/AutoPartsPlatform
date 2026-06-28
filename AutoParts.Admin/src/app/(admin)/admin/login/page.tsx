"use client"

import { zodResolver } from "@hookform/resolvers/zod"
import { LockKeyhole, Mail } from "lucide-react"
import { useRouter } from "next/navigation"
import { useForm } from "react-hook-form"
import { toast } from "sonner"
import { z } from "zod"

import { Button } from "@/components/ui/button"
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card"
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form"
import { Input } from "@/components/ui/input"
import { setCurrentAdminSnapshot } from "@/features/auth/auth-store"
import { useLoginAdmin } from "@/features/auth/hooks"
import { getApiErrorMessage } from "@/lib/api-client"
import { setAccessToken } from "@/lib/token-storage"

const loginSchema = z.object({
  email: z.string().email("Düzgün email daxil edin."),
  password: z.string().min(1, "Şifrə tələb olunur."),
})

type LoginFormValues = z.infer<typeof loginSchema>

export default function AdminLoginPage() {
  const router = useRouter()
  const loginMutation = useLoginAdmin()
  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  })

  async function onSubmit(values: LoginFormValues) {
    try {
      const result = await loginMutation.mutateAsync(values)
      const role = result.user?.role ?? ""

      if (role !== "Admin" && role !== "SuperAdmin") {
        toast.error("Bu panelə yalnız admin istifadəçilər daxil ola bilər.")
        return
      }

      setAccessToken(result.tokens.accessToken)
      setCurrentAdminSnapshot(result.user)
      toast.success("Admin panelə xoş gəlmisiniz.")
      router.replace("/admin")
    } catch (error) {
      toast.error(getApiErrorMessage(error))
    }
  }

  return (
    <main className="flex min-h-screen items-center justify-center bg-[radial-gradient(circle_at_top,rgba(37,99,235,0.08),transparent_34%),linear-gradient(180deg,#f8fafc_0%,#eef2f7_100%)] px-4 py-10">
      <Card className="w-full max-w-md border-slate-200 bg-white/95 shadow-xl shadow-slate-200/70">
        <CardHeader className="space-y-2">
          <div className="flex size-11 items-center justify-center rounded-lg bg-slate-950 text-white shadow-sm">
            <LockKeyhole className="size-5" />
          </div>
          <CardTitle className="text-2xl font-semibold tracking-normal text-slate-950">
            Admin panel
          </CardTitle>
          <CardDescription className="text-slate-500">
            Auto parts platform idarəetməsi
          </CardDescription>
        </CardHeader>
        <CardContent>
          <Form {...form}>
            <form className="space-y-5" onSubmit={form.handleSubmit(onSubmit)}>
              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Email</FormLabel>
                    <FormControl>
                      <div className="relative">
                        <Mail className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
                        <Input
                          autoComplete="email"
                          className="h-10 border-slate-200 bg-slate-50 pl-9"
                          placeholder="admin@example.com"
                          type="email"
                          {...field}
                        />
                      </div>
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <FormField
                control={form.control}
                name="password"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Password</FormLabel>
                    <FormControl>
                      <div className="relative">
                        <LockKeyhole className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-slate-400" />
                        <Input
                          autoComplete="current-password"
                          className="h-10 border-slate-200 bg-slate-50 pl-9"
                          placeholder="••••••••"
                          type="password"
                          {...field}
                        />
                      </div>
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              <Button
                className="h-10 w-full bg-blue-700 text-white hover:bg-blue-800"
                disabled={loginMutation.isPending}
                type="submit"
              >
                {loginMutation.isPending ? "Yoxlanılır..." : "Daxil ol"}
              </Button>
            </form>
          </Form>
        </CardContent>
      </Card>
    </main>
  )
}
