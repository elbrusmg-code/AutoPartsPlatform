"use client"

import Link from "next/link"
import { zodResolver } from "@hookform/resolvers/zod"
import { ArrowRight, Info, LockKeyhole, Mail, Phone, User } from "lucide-react"
import { useRouter } from "next/navigation"
import { useState } from "react"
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
} from "@/features/public-auth/api"
import { useRegisterCustomer } from "@/features/public-auth/hooks"
import { publicText } from "@/lib/public-texts"

const registerSchema = z
  .object({
    firstName: z.string().min(1, publicText.auth.required),
    lastName: z.string().min(1, publicText.auth.required),
    email: z
      .string()
      .min(1, publicText.auth.required)
      .email(publicText.auth.invalidEmail),
    phoneNumber: z.string().optional(),
    password: z.string().min(6, "Şifrə ən azı 6 simvol olmalıdır"),
    confirmPassword: z.string().min(1, publicText.auth.required),
  })
  .refine((value) => value.password === value.confirmPassword, {
    message: "Şifrələr eyni deyil",
    path: ["confirmPassword"],
  })

type RegisterFormValues = z.infer<typeof registerSchema>

export default function PublicRegisterPage() {
  const router = useRouter()
  const registerMutation = useRegisterCustomer()
  const [errorMessage, setErrorMessage] = useState<string | null>(null)
  const form = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: {
      firstName: "",
      lastName: "",
      email: "",
      phoneNumber: "",
      password: "",
      confirmPassword: "",
    },
  })

  async function onSubmit(values: RegisterFormValues) {
    setErrorMessage(null)

    try {
      const result = await registerMutation.mutateAsync({
        ...values,
        fullName: `${values.firstName.trim()} ${values.lastName.trim()}`.trim(),
      })
      router.replace(result.user ? "/account" : "/login?registered=1")
    } catch (error) {
      setErrorMessage(getFriendlyAuthError(error, publicText.auth.registerFailed))
    }
  }

  return (
    <AuthShell
      eyebrow="Yeni müştəri hesabı"
      title={publicText.auth.registerTitle}
      subtitle={publicText.auth.registerSubtitle}
      panelTitle={publicText.auth.sellerInfoTitle}
      panelDescription={publicText.auth.sellerInfoDescription}
      benefits={[
        publicText.auth.benefits.saveFavorites,
        publicText.auth.benefits.contactSellers,
        publicText.auth.benefits.manageRequests,
      ]}
    >
      <Card className="rounded-xl border-slate-200 bg-white shadow-[0_14px_40px_rgba(15,23,42,0.09)]">
        <CardHeader className="border-b border-slate-100 pb-4">
          <CardTitle className="text-xl font-bold text-slate-950">
            {publicText.auth.createAccount}
          </CardTitle>
          <CardDescription>
            Normal qeydiyyat müştəri hesabı yaradır. Mağaza müraciəti ayrıca
            mərhələdə hesab panelindən olacaq.
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4 p-5">
          {errorMessage ? (
            <Alert variant="destructive">
              <AlertTitle>Qeydiyyat alınmadı</AlertTitle>
              <AlertDescription>{errorMessage}</AlertDescription>
            </Alert>
          ) : null}

          <Form {...form}>
            <form className="space-y-4" onSubmit={form.handleSubmit(onSubmit)}>
              <div className="grid gap-4 sm:grid-cols-2">
                <FormField
                  control={form.control}
                  name="firstName"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Ad</FormLabel>
                      <FormControl>
                        <div className="relative">
                          <User className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
                          <Input
                            autoComplete="given-name"
                            className="h-11 border-slate-200 bg-slate-50 pl-9 focus-visible:ring-blue-200"
                            placeholder="Ad"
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
                  name="lastName"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Soyad</FormLabel>
                      <FormControl>
                        <Input
                          autoComplete="family-name"
                          className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                          placeholder="Soyad"
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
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
                  name="phoneNumber"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>Telefon</FormLabel>
                      <FormControl>
                        <div className="relative">
                          <Phone className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-slate-400" />
                          <Input
                            autoComplete="tel"
                            className="h-11 border-slate-200 bg-slate-50 pl-9 focus-visible:ring-blue-200"
                            placeholder="+994 50 123 45 67"
                            {...field}
                          />
                        </div>
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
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
                            autoComplete="new-password"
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

                <FormField
                  control={form.control}
                  name="confirmPassword"
                  render={({ field }) => (
                    <FormItem>
                      <FormLabel>{publicText.auth.confirmPassword}</FormLabel>
                      <FormControl>
                        <Input
                          autoComplete="new-password"
                          className="h-11 border-slate-200 bg-slate-50 focus-visible:ring-blue-200"
                          placeholder="••••••••"
                          type="password"
                          {...field}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              </div>

              <div className="rounded-lg border border-blue-100 bg-blue-50 px-4 py-3 text-sm leading-6 text-slate-700">
                <div className="flex items-start gap-2">
                  <Info className="mt-1 size-4 shrink-0 text-blue-700" />
                  <div>
                    <p className="font-bold text-slate-950">
                      {publicText.auth.sellerInfoTitle}
                    </p>
                    <p className="mt-1">{publicText.auth.sellerInfoDescription}</p>
                  </div>
                </div>
              </div>

              <Button
                className="h-11 w-full bg-blue-700 text-white hover:bg-blue-800"
                disabled={registerMutation.isPending}
                type="submit"
              >
                {registerMutation.isPending
                  ? "Hesab yaradılır..."
                  : publicText.auth.createAccount}
                <ArrowRight className="size-4" />
              </Button>
            </form>
          </Form>

          <p className="text-center text-sm text-slate-600">
            {publicText.auth.alreadyHaveAccount}{" "}
            <Link href="/login" className="font-semibold text-blue-700">
              {publicText.auth.signIn}
            </Link>
          </p>
        </CardContent>
      </Card>
    </AuthShell>
  )
}
