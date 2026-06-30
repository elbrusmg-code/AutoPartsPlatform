export const publicTexts = {
  az: {
    nav: {
      brand: "AvtoHissə",
      allListings: "Bütün elanlar",
      sellers: "Mağazalar",
      partRequest: "Hissə sorğusu",
      placeListing: "Elan yerləşdir",
    },
    auth: {
      login: "Giriş",
      register: "Qeydiyyat",
      logout: "Çıxış",
      account: "Hesabım",
      favorites: "Seçilmişlər",
      checking: "Yoxlanılır...",
      required: "Bu xana vacibdir",
      invalidEmail: "Email düzgün deyil",
      password: "Şifrə",
      confirmPassword: "Şifrə təkrar",
      loginFailed: "Giriş alınmadı. Email və şifrəni yoxlayın.",
      registerFailed: "Qeydiyyat alınmadı. Məlumatları yoxlayın.",
      loginRequired: "Əvvəlcə hesaba daxil olun.",
      loginTitle: "Hesabınıza daxil olun",
      loginSubtitle:
        "Seçilmiş elanlarınızı saxlamaq və satıcılarla əlaqə saxlamaq üçün giriş edin.",
      registerTitle: "Müştəri hesabı yaradın",
      registerSubtitle:
        "Elanları izləmək, seçilmişləri saxlamaq və gələcək müştəri funksiyalarından istifadə etmək üçün hesab yaradın.",
      createAccount: "Hesab yarat",
      alreadyHaveAccount: "Artıq hesabınız var?",
      noAccount: "Hesabınız yoxdur?",
      signIn: "Daxil olun",
      signUp: "Qeydiyyatdan keçin",
      benefits: {
        saveFavorites: "Seçilmiş elanları saxlayın",
        contactSellers: "Satıcılarla rahat əlaqə saxlayın",
        manageRequests: "Sorğularınızı idarə edin",
      },
      sellerInfoTitle: "Mağaza kimi satış etmək istəyirsiniz?",
      sellerInfoDescription:
        "Əvvəl şəxsi hesab yaradın. Sonra hesab panelindən mağaza müraciəti göndərə biləcəksiniz.",
    },
    home: {
      latestListings: "Son elanlar",
    },
    listings: {
      noName: "Adsız elan",
      details: "Ətraflı bax",
      noImage: "Şəkil yoxdur",
      selected: "Seçilmiş",
    },
    sellers: {
      noName: "Adsız satıcı",
      seller: "Satıcı",
      viewSeller: "Satıcıya bax",
      verified: "Yoxlanılıb",
      listingsComing: "Elan sayı sonra əlavə olunacaq",
    },
    account: {
      title: "Hesabım",
      subtitle:
        "Profil məlumatlarınızı, seçilmiş elanları və gələcək müştəri funksiyalarını buradan izləyə bilərsiniz.",
      profile: "Profil məlumatları",
      quickLinks: "Sürətli keçidlər",
      viewListings: "Elanlara bax",
      goToFavorites: "Seçilmişlərə keç",
      createRequest: "Sorğu yarat",
      requests: "Sorğularım",
      messages: "Mesajlarım",
      future: "Sonra əlavə ediləcək",
      active: "Aktiv",
      inactive: "Deaktiv",
    },
    favorites: {
      title: "Seçilmiş elanlar",
      description:
        "Bəyəndiyiniz elanları burada saxlayın və sonra rahat baxın.",
      emptyTitle: "Hələ seçilmiş elanınız yoxdur.",
      emptyDescription:
        "Elanları gəzərək bəyəndiklərinizi seçilmişlərə əlavə edin.",
      loadError: "Seçilmiş elanları yükləmək mümkün olmadı",
      retryLater: "Bir az sonra yenidən cəhd edin.",
      retry: "Yenidən yoxla",
      add: "Seçilmişlərə əlavə et",
      remove: "Seçilmişlərdən çıxar",
      added: "Seçilmişlərə əlavə olundu.",
      removed: "Seçilmişlərdən çıxarıldı.",
    },
    common: {
      support: "Dəstək",
      nextStage: "Növbəti mərhələdə aktiv olacaq.",
      operationFailed: "Əməliyyat alınmadı. Yenidən cəhd edin.",
      dashboard: "Panel",
    },
  },
} as const

export const publicText = publicTexts.az
