export type PublicPlatformSettings = {
  site: { name: string; description: string }
  contact: { supportEmail?: string | null; phone?: string | null; whatsapp?: string | null; address?: string | null; workingHours?: string | null }
  banner: { enabled: boolean; title?: string | null; message?: string | null; severity: "info" | "warning" | "danger"; linkLabel?: string | null; linkUrl?: string | null }
  promotions: { homepagePromotedFeedEnabled: boolean; maxHomepagePromotedCards: number }
}
