"use client"

import { RequestCreateForm } from "@/components/requests/part-request-create-form"

export default function PublicRequestCreatePage() {
  return (
    <div className="bg-slate-50 px-3 py-5 sm:px-5 lg:px-8">
      <RequestCreateForm mode="public" />
    </div>
  )
}
