import { defaultLanguage } from "./constants"
import type { DictionaryKey, UiLanguage } from "./types"

const dictionary: Record<UiLanguage, Record<DictionaryKey, string>> = {
  az: {
    "nav.listings": "Elanlar",
    "nav.requests": "Hissə sorğuları",
    "nav.sellers": "Mağazalar",
    "nav.createListing": "Elan yerləşdir",
    "nav.createRequest": "Sorğu yarat",
    "nav.login": "Daxil ol",
    "nav.register": "Qeydiyyat",
    "nav.account": "Hesab",
    "nav.storeDashboard": "Mağaza paneli",
    "search.placeholder": "OEM, hissə kodu, model və ya açar söz yazın",
    "search.filters": "Filtrlər",
    "common.viewDetails": "Ətraflı bax",
    "common.sendOffer": "Təklif göndər",
    "common.create": "Yarat",
    "common.cancel": "Ləğv et",
    "common.loading": "Yüklənir",
    "common.empty": "Məlumat yoxdur",
  },
  ru: {
    "nav.listings": "Объявления",
    "nav.requests": "Запросы запчастей",
    "nav.sellers": "Магазины",
    "nav.createListing": "Разместить объявление",
    "nav.createRequest": "Создать запрос",
    "nav.login": "Войти",
    "nav.register": "Регистрация",
    "nav.account": "Аккаунт",
    "nav.storeDashboard": "Панель магазина",
    "search.placeholder": "OEM, код детали, модель или ключевое слово",
    "search.filters": "Фильтры",
    "common.viewDetails": "Подробнее",
    "common.sendOffer": "Отправить предложение",
    "common.create": "Создать",
    "common.cancel": "Отмена",
    "common.loading": "Загрузка",
    "common.empty": "Нет данных",
  },
  en: {
    "nav.listings": "Listings",
    "nav.requests": "Part requests",
    "nav.sellers": "Sellers",
    "nav.createListing": "Create listing",
    "nav.createRequest": "Create request",
    "nav.login": "Log in",
    "nav.register": "Register",
    "nav.account": "Account",
    "nav.storeDashboard": "Store dashboard",
    "search.placeholder": "Search OEM, part code, model, or keyword",
    "search.filters": "Filters",
    "common.viewDetails": "View details",
    "common.sendOffer": "Send offer",
    "common.create": "Create",
    "common.cancel": "Cancel",
    "common.loading": "Loading",
    "common.empty": "No data",
  },
}

export function t(key: DictionaryKey, language: UiLanguage) {
  return dictionary[language]?.[key] ?? dictionary[defaultLanguage][key]
}

