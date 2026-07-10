"use client"

import Link from "next/link"
import { zodResolver } from "@hookform/resolvers/zod"
import { ArrowRight, LockKeyhole, Mail } from "lucide-react"
import { useRouter, useSearchParams } from "next/navigation"
import { Suspense, useState } from "react"
import { useForm } from "react-hook-form"
import { z } from "zod"

import { AuthShell } from "@/components/public/auth-shell"
import { Alert, AlertDescription, AlertTitle } from "@/components/ui/alert"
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
import {
  getFriendlyAuthError,
  getUserRole,
  isAdminRole,
} from "@/features/public-auth/api"
import { useLoginCustomer } from "@/features/public-auth/hooks"
import {
  getMySellerProfile,
  resolveApplicationStatus,
} from "@/features/customer-seller-application/api"
import { publicText } from "@/lib/public-texts"

const loginSchema = z.object({
  email: z
    .string()
    .min(1, publicText.auth.required)
    .email(publicText.auth.invalidEmail),
  password: z.string().min(1, publicText.auth.required),
})

type LoginFormValues = z.infer<typeof loginSchema>

export default function PublicLoginPage() {
  return (
    <Suspense fallback={<LoginPageShell />}>
      <PublicLoginContent />
    </Suspense>
  )
}

function PublicLoginContent() {
  const router = useRouter()
  const searchParams = useSearchParams()
  const loginMutation = useLoginCustomer()
  const [errorMessage, setErrorMessage] = useState<string | null>(null)
  const [adminSignedIn, setAdminSignedIn] = useState(false)
  const registered = searchParams.get("registered") === "1"
  const returnUrl = getSafeReturnUrl(searchParams.get("returnUrl"))
  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  })

  async function onSubmit(values: LoginFormValues) {
    if (loginMutation.isPending) {
      return
    }

    setErrorMessage(null)
    setAdminSignedIn(false)

    try {
      const result = await loginMutation.mutateAsync(values)
      const role = getUserRole(result.user)

      if (isAdminRole(role)) {
        setAdminSignedIn(true)
        return
      }

      if (returnUrl) {
        router.replace(returnUrl)
        return
      }

      try {
        const sellerProfile = await getMySellerProfile()
        router.replace(resolveApplicationStatus(sellerProfile) === "approved" ? "/seller" : "/account")
      } catch {
        router.replace("/account")
      }
    } catch (error) {
      setErrorMessage(getFriendlyAuthError(error, publicText.auth.loginFailed))
    }
  }

  return (
    <AuthShell
      eyebrow="Müştəri hesabı"
      title={publicText.auth.loginTitle}
      subtitle={publicText.auth.loginSubtitle}
      benefits={[
        publicText.auth.benefits.saveFavorites,
        publicText.auth.benefits.contactSellers,
        publicText.auth.benefits.manageRequests,
      ]}
    >
      <Card className="rounded-xl border-slate-200 bg-white shadow-[0_14px_40px_rgba(15,23,42,0.09)]">
        <CardHeader className="border-b border-slate-100 pb-4">
          <div className="flex items-center gap-3">
            <span className="flex size-10 items-center justify-center rounded-xl bg-blue-50 text-blue-700 ring-1 ring-blue-100">
              <LockKeyhole className="size-5" />
            </span>
            <div>
              <CardTitle className="text-xl font-bold text-slate-950">
                {publicText.auth.login}
              </CardTitle>
              <CardDescription>Hesab məlumatlarınızı daxil edin.</CardDescription>
            </div>
          </div>
        </CardHeader>
        <CardContent className="space-y-4 p-5">
          {registered ? (
            <Alert className="border-emerald-200 bg-emerald-50 text-emerald-900">
              <AlertTitle>Qeydiyyat tamamlandı</AlertTitle>
              <AlertDescription>
                İndi hesabınıza daxil ola bilərsiniz.
              </AlertDescription>
            </Alert>
          ) : null}

          {errorMessage ? (
            <Alert variant="destructive">
              <AlertTitle>Giriş alınmadı</AlertTitle>
              <AlertDescription>{errorMessage}</AlertDescription>
            </Alert>
          ) : null}

          {adminSignedIn ? (
            <Alert className="border-blue-200 bg-blue-50 text-blue-950">
              <AlertTitle>Admin hesabı aşkarlandı</AlertTitle>
              <AlertDescription>
                Bu hesab müştəri panelinə yönləndirilmədi. Admin panelə keçə
                bilərsiniz.
              </AlertDescription>
              <Button asChild size="sm" className="mt-3 bg-blue-700 text-white">
                <Link href="/admin">Admin panelə keç</Link>
              </Button>
            </Alert>
          ) : null}

          <Form {...form}>
            <form className="space-y-4" onSubmit={form.handleSubmit(onSubmit)}>
              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Email</FormLabel>
                    <FormControl>
                      <div className="relative">
                        <Mail className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
                        <Input
                          autoComplete="email"
                          className="h-11 border-slate-200 bg-slate-50 pl-9 focus-visible:ring-blue-200"
                          placeholder="email@example.com"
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
                    <FormLabel>{publicText.auth.password}</FormLabel>
                    <FormControl>
                      <div className="relative">
                        <LockKeyhole className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
                        <Input
                          autoComplete="current-password"
                          className="h-11 border-slate-200 bg-slate-50 pl-9 focus-visible:ring-blue-200"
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
                className="h-11 w-full bg-blue-700 text-white hover:bg-blue-800"
                disabled={loginMutation.isPending}
                type="submit"
              >
                {loginMutation.isPending ? publicText.auth.checking : "Daxil ol"}
                <ArrowRight className="size-4" />
              </Button>
            </form>
          </Form>

          <p className="text-center text-sm text-slate-600">
            {publicText.auth.noAccount}{" "}
            <Link href="/register" className="font-semibold text-blue-700">
              {publicText.auth.signUp}
            </Link>
          </p>
        </CardContent>
      </Card>
    </AuthShell>
  )
}

function LoginPageShell() {
  return (
    <section className="bg-[#f5f7fb] px-4 py-6 sm:px-6 lg:px-8">
      <div className="mx-auto h-[500px] max-w-5xl rounded-xl border border-slate-200 bg-white" />
    </section>
  )
}

function getSafeReturnUrl(value: string | null) {
  if (!value || !value.startsWith("/") || value.startsWith("//")) {
    return null
  }

  return value.startsWith("/admin") ? null : value
}
