namespace AutoParts.Core.Enums;

public enum PartCodeSourceType { InternalSeed = 1, Admin = 2, ExternalProvider = 3 }
public enum PartCodeVerificationStatus { Unverified = 1, AdminReviewed = 2, ProviderVerified = 3, Rejected = 4 }
public enum PartCodeAliasType { OEM = 1, Alternative = 2, Manufacturer = 3, SearchKeyword = 4 }
