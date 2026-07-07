using AutoParts.Business.Features.Sellers.Dtos;
using AutoParts.Core.Entities.Sellers;

namespace AutoParts.Business.Features.Sellers.Mappings;

public static class SellerMappingExtensions
{
    public static SellerBranchDto ToBranchDto(this SellerBranch branch)
    {
        return new SellerBranchDto
        {
            Id = branch.Id,
            SellerProfileId = branch.SellerProfileId,
            Name = branch.Name,
            CityId = branch.CityId,
            CityName = branch.City?.Name,
            Address = branch.AddressLine,
            PhoneNumber = branch.PhoneNumber,
            WhatsAppNumber = branch.WhatsAppNumber,
            IsMain = branch.IsMain
        };
    }

    public static SellerWorkingHourDto ToWorkingHourDto(this SellerWorkingHour workingHour)
    {
        return new SellerWorkingHourDto
        {
            Id = workingHour.Id,
            SellerProfileId = workingHour.SellerProfileId,
            DayOfWeek = workingHour.DayOfWeek,
            OpenTime = workingHour.OpensAt,
            CloseTime = workingHour.ClosesAt,
            IsClosed = workingHour.IsClosed
        };
    }

    public static SellerBrandDto ToBrandDto(this SellerBrand sellerBrand)
    {
        return new SellerBrandDto
        {
            Id = sellerBrand.Id,
            SellerProfileId = sellerBrand.SellerProfileId,
            BrandId = sellerBrand.BrandId,
            BrandName = sellerBrand.Brand?.Name
        };
    }

    public static SellerProfileCardDto ToCardDto(this SellerProfile seller)
    {
        return new SellerProfileCardDto
        {
            Id = seller.Id,
            UserId = seller.OwnerUserId.GetValueOrDefault(),
            Name = seller.Name,
            Slug = seller.Slug,
            Description = seller.Description,
            LogoUrl = seller.LogoUrl,
            SellerProfileTypeId = seller.SellerProfileTypeId,
            SellerTypeName = seller.SellerProfileType?.Name,
            CityId = seller.CityId,
            CityName = seller.City?.Name,
            PhoneNumber = seller.PhoneNumber,
            WhatsAppNumber = seller.WhatsAppNumber,
            IsVerified = seller.IsVerified,
            CreatedAt = seller.CreatedAt
        };
    }

    public static SellerProfileDetailDto ToDetailDto(this SellerProfile seller)
    {
        return new SellerProfileDetailDto
        {
            Id = seller.Id,
            UserId = seller.OwnerUserId.GetValueOrDefault(),
            Name = seller.Name,
            Slug = seller.Slug,
            Description = seller.Description,
            LogoUrl = seller.LogoUrl,
            BannerUrl = seller.CoverImageUrl,
            SellerProfileTypeId = seller.SellerProfileTypeId,
            SellerTypeName = seller.SellerProfileType?.Name,
            CityId = seller.CityId,
            CityName = seller.City?.Name,
            Address = seller.AddressLine,
            PhoneNumber = seller.PhoneNumber,
            WhatsAppNumber = seller.WhatsAppNumber,
            Email = seller.Email,
            WebsiteUrl = seller.WebsiteUrl,
            InstagramUrl = seller.InstagramUrl,
            FacebookUrl = seller.FacebookUrl,
            TikTokUrl = seller.TikTokUrl,
            Latitude = seller.Latitude,
            Longitude = seller.Longitude,
            IsVerified = seller.IsVerified,
            IsPremium = seller.IsPremium,
            IsActive = seller.IsActive,
            Status = seller.Status.ToString(),
            RejectionReason = seller.RejectionReason,
            ViewCount = seller.ViewCount,
            PhoneClickCount = seller.PhoneClickCount,
            WhatsAppClickCount = seller.WhatsAppClickCount,
            CreatedAt = seller.CreatedAt,
            Branches = seller.Branches
                .OrderByDescending(branch => branch.IsMain)
                .ThenBy(branch => branch.Name)
                .Select(branch => branch.ToBranchDto())
                .ToList(),
            WorkingHours = seller.WorkingHours
                .OrderBy(workingHour => workingHour.DayOfWeek)
                .Select(workingHour => workingHour.ToWorkingHourDto())
                .ToList(),
            Brands = seller.Brands
                .OrderBy(sellerBrand => sellerBrand.Brand?.Name)
                .Select(sellerBrand => sellerBrand.ToBrandDto())
                .ToList()
        };
    }

    public static SellerProfile ToEntity(this CreateSellerProfileRequest request, string slug)
    {
        return new SellerProfile
        {
            OwnerUserId = request.UserId,
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description?.Trim(),
            LogoUrl = request.LogoUrl?.Trim(),
            CoverImageUrl = request.BannerUrl?.Trim(),
            SellerProfileTypeId = request.SellerProfileTypeId,
            CityId = request.CityId,
            AddressLine = request.Address?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty,
            WhatsAppNumber = request.WhatsAppNumber?.Trim(),
            Email = request.Email?.Trim(),
            WebsiteUrl = request.WebsiteUrl?.Trim()
        };
    }

    public static SellerBranch ToBranchEntity(this CreateSellerBranchRequest request)
    {
        return new SellerBranch
        {
            SellerProfileId = request.SellerProfileId,
            Name = request.Name.Trim(),
            CityId = request.CityId,
            AddressLine = request.Address?.Trim(),
            PhoneNumber = request.PhoneNumber?.Trim(),
            WhatsAppNumber = request.WhatsAppNumber?.Trim(),
            IsMain = request.IsMain,
            IsActive = true
        };
    }

    public static void ApplyUpdate(this SellerProfile seller, UpdateSellerProfileRequest request, string slug)
    {
        seller.Name = request.Name.Trim();
        seller.Slug = slug;
        seller.Description = request.Description?.Trim();
        seller.LogoUrl = request.LogoUrl?.Trim();
        seller.CoverImageUrl = request.BannerUrl?.Trim();
        seller.SellerProfileTypeId = request.SellerProfileTypeId;
        seller.CityId = request.CityId;
        seller.AddressLine = request.Address?.Trim();
        seller.PhoneNumber = request.PhoneNumber?.Trim() ?? string.Empty;
        seller.WhatsAppNumber = request.WhatsAppNumber?.Trim();
        seller.Email = request.Email?.Trim();
        seller.WebsiteUrl = request.WebsiteUrl?.Trim();
        seller.InstagramUrl = request.InstagramUrl?.Trim();
        seller.FacebookUrl = request.FacebookUrl?.Trim();
        seller.TikTokUrl = request.TikTokUrl?.Trim();
        seller.Latitude = request.Latitude;
        seller.Longitude = request.Longitude;
    }

    public static void ApplyUpdate(this SellerBranch branch, UpdateSellerBranchRequest request)
    {
        branch.Name = request.Name.Trim();
        branch.CityId = request.CityId;
        branch.AddressLine = request.Address?.Trim();
        branch.PhoneNumber = request.PhoneNumber?.Trim();
        branch.WhatsAppNumber = request.WhatsAppNumber?.Trim();
        branch.IsMain = request.IsMain;
    }

    public static SellerProfileMutationResultDto ToMutationResultDto(this SellerProfile seller)
    {
        return new SellerProfileMutationResultDto
        {
            Id = seller.Id,
            Slug = seller.Slug
        };
    }

    public static SellerBranchMutationResultDto ToBranchMutationResultDto(this SellerBranch branch)
    {
        return new SellerBranchMutationResultDto
        {
            Id = branch.Id,
            SellerProfileId = branch.SellerProfileId
        };
    }

    public static SellerWorkingHour ToWorkingHourEntity(
        this SellerWorkingHourInputDto input,
        int sellerProfileId)
    {
        return new SellerWorkingHour
        {
            SellerProfileId = sellerProfileId,
            DayOfWeek = input.DayOfWeek,
            OpensAt = input.IsClosed ? null : input.OpensAt,
            ClosesAt = input.IsClosed ? null : input.ClosesAt,
            IsClosed = input.IsClosed
        };
    }

    public static void ApplyUpdate(this SellerWorkingHour workingHour, SellerWorkingHourInputDto input)
    {
        workingHour.DayOfWeek = input.DayOfWeek;
        workingHour.OpensAt = input.IsClosed ? null : input.OpensAt;
        workingHour.ClosesAt = input.IsClosed ? null : input.ClosesAt;
        workingHour.IsClosed = input.IsClosed;
    }
}
