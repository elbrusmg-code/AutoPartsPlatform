using AutoParts.Business.Common.Localization;
using AutoParts.Business.Common.Models;
using AutoParts.Business.Features.Sellers.Dtos;
using AutoParts.Business.Features.Sellers.Interfaces;
using AutoParts.Business.Features.Sellers.Mappings;
using AutoParts.Core.Entities.Sellers;
using AutoParts.Data.Repositories.Interfaces;
using AutoParts.Data.UnitOfWork.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Business.Features.Sellers.Services;

public class SellerService : ISellerService
{
    private readonly ISellerRepository _sellerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBusinessLocalizer _localizer;
    private readonly SellerSlugService _slugService;

    public SellerService(
        ISellerRepository sellerRepository,
        IUnitOfWork unitOfWork,
        IBusinessLocalizer localizer,
        SellerSlugService slugService)
    {
        _sellerRepository = sellerRepository;
        _unitOfWork = unitOfWork;
        _localizer = localizer;
        _slugService = slugService;
    }

    public async Task<ServiceResult<List<SellerProfileCardDto>>> GetLatestAsync(
        int take = 12,
        CancellationToken cancellationToken = default)
    {
        var sellers = await _sellerRepository.GetLatestVerifiedSellersAsync(
            NormalizeTake(take),
            cancellationToken);

        return ServiceResult<List<SellerProfileCardDto>>.Success(
            sellers.Select(seller => seller.ToCardDto()).ToList(),
            _localizer["Sellers.Loaded"]);
    }

    public async Task<ServiceResult<SellerProfileDetailDto>> GetDetailAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        var seller = await _sellerRepository.GetDetailByIdAsync(id, cancellationToken);

        if (seller is null)
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        return ServiceResult<SellerProfileDetailDto>.Success(
            seller.ToDetailDto(),
            _localizer["Sellers.DetailLoaded"]);
    }

    public async Task<ServiceResult<SellerProfileDetailDto>> GetDetailBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        var seller = await _sellerRepository.GetBySlugAsync(slug.Trim(), cancellationToken);

        if (seller is null)
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        return ServiceResult<SellerProfileDetailDto>.Success(
            seller.ToDetailDto(),
            _localizer["Sellers.DetailLoaded"]);
    }

    public async Task<ServiceResult<SellerProfileDetailDto>> GetByUserIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        var seller = await _sellerRepository.GetByUserIdAsync(userId, cancellationToken);

        if (seller is null)
            return ServiceResult<SellerProfileDetailDto>.Failure(_localizer["Sellers.NotFound"]);

        return ServiceResult<SellerProfileDetailDto>.Success(
            seller.ToDetailDto(),
            _localizer["Sellers.DetailLoaded"]);
    }

    public async Task<ServiceResult<SellerProfileMutationResultDto>> CreateAsync(
        CreateSellerProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateCreateRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerProfileMutationResultDto>.Failure(validationErrors);

        var existingSeller = await _sellerRepository.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existingSeller is not null)
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Sellers.UserAlreadyHasSellerProfile"]);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var slug = await _slugService.GenerateUniqueSlugAsync(
                string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug,
                cancellationToken: cancellationToken);

            var seller = request.ToEntity(slug);

            await _unitOfWork.Repository<SellerProfile>().AddAsync(seller, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var sellerBrands = CreateSellerBrands(seller.Id, request.BrandIds);
            if (sellerBrands.Count > 0)
                await _unitOfWork.Repository<SellerBrand>().AddRangeAsync(sellerBrands, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<SellerProfileMutationResultDto>.Success(
                seller.ToMutationResultDto(),
                _localizer["Sellers.Created"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<SellerProfileMutationResultDto>> UpdateAsync(
        int id,
        UpdateSellerProfileRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        var seller = await LoadTrackedSellerAsync(id, cancellationToken);

        if (seller is null)
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Sellers.NotFound"]);

        if (!CanMutateSeller(seller, request.UserId))
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Sellers.InvalidOwner"]);

        var validationErrors = ValidateUpdateRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerProfileMutationResultDto>.Failure(validationErrors);

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var slug = await _slugService.GenerateUniqueSlugAsync(
                string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug,
                id,
                cancellationToken);

            seller.ApplyUpdate(request, slug);
            _unitOfWork.Repository<SellerProfile>().Update(seller);

            await ReplaceSellerBrandsAsync(seller.Id, request.BrandIds, cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ServiceResult<SellerProfileMutationResultDto>.Success(
                seller.ToMutationResultDto(),
                _localizer["Sellers.Updated"]);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ServiceResult<SellerProfileMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(
        int id,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var seller = await _unitOfWork.Repository<SellerProfile>()
            .GetByIdAsync(id, cancellationToken);

        if (seller is null)
            return ServiceResult<bool>.Failure(_localizer["Sellers.NotFound"]);

        if (!CanMutateSeller(seller, userId))
            return ServiceResult<bool>.Failure(_localizer["Sellers.InvalidOwner"]);

        try
        {
            _unitOfWork.Repository<SellerProfile>().Remove(seller);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<bool>.Success(true, _localizer["Sellers.Deleted"]);
        }
        catch
        {
            return ServiceResult<bool>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<SellerBranchDto>>> GetBranchesAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default)
    {
        if (!await SellerExistsAsync(sellerProfileId, cancellationToken))
            return ServiceResult<List<SellerBranchDto>>.Failure(_localizer["Sellers.NotFound"]);

        var branches = await _sellerRepository.GetBranchesBySellerAsync(
            sellerProfileId,
            cancellationToken);

        return ServiceResult<List<SellerBranchDto>>.Success(
            branches.Select(branch => branch.ToBranchDto()).ToList(),
            _localizer["Sellers.BranchesLoaded"]);
    }

    public async Task<ServiceResult<SellerBranchMutationResultDto>> CreateBranchAsync(
        CreateSellerBranchRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateCreateBranchRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(validationErrors);

        var seller = await GetOwnedSellerAsync(
            request.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (seller is null)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Sellers.InvalidOwner"]);

        try
        {
            if (request.IsMain)
                await ClearOtherMainBranchesAsync(request.SellerProfileId, excludeBranchId: null, cancellationToken);

            var branch = request.ToBranchEntity();

            await _unitOfWork.Repository<SellerBranch>().AddAsync(branch, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<SellerBranchMutationResultDto>.Success(
                branch.ToBranchMutationResultDto(),
                _localizer["Sellers.BranchCreated"]);
        }
        catch
        {
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<SellerBranchMutationResultDto>> UpdateBranchAsync(
        int branchId,
        UpdateSellerBranchRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Common.ValidationFailed"]);

        var branch = await _unitOfWork.Repository<SellerBranch>()
            .Query()
            .FirstOrDefaultAsync(item => item.Id == branchId, cancellationToken);

        if (branch is null)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Sellers.BranchNotFound"]);

        var seller = await GetOwnedSellerAsync(
            branch.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (seller is null)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Sellers.InvalidOwner"]);

        var validationErrors = ValidateUpdateBranchRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<SellerBranchMutationResultDto>.Failure(validationErrors);

        try
        {
            if (request.IsMain)
                await ClearOtherMainBranchesAsync(branch.SellerProfileId, branch.Id, cancellationToken);

            branch.ApplyUpdate(request);
            _unitOfWork.Repository<SellerBranch>().Update(branch);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<SellerBranchMutationResultDto>.Success(
                branch.ToBranchMutationResultDto(),
                _localizer["Sellers.BranchUpdated"]);
        }
        catch
        {
            return ServiceResult<SellerBranchMutationResultDto>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<bool>> DeleteBranchAsync(
        int branchId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var branch = await _unitOfWork.Repository<SellerBranch>()
            .Query()
            .FirstOrDefaultAsync(item => item.Id == branchId, cancellationToken);

        if (branch is null)
            return ServiceResult<bool>.Failure(_localizer["Sellers.BranchNotFound"]);

        var seller = await GetOwnedSellerAsync(
            branch.SellerProfileId,
            userId,
            cancellationToken);

        if (seller is null)
            return ServiceResult<bool>.Failure(_localizer["Sellers.InvalidOwner"]);

        try
        {
            _unitOfWork.Repository<SellerBranch>().Remove(branch);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResult<bool>.Success(true, _localizer["Sellers.BranchDeleted"]);
        }
        catch
        {
            return ServiceResult<bool>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    public async Task<ServiceResult<List<SellerWorkingHourDto>>> GetWorkingHoursAsync(
        int sellerProfileId,
        CancellationToken cancellationToken = default)
    {
        if (!await SellerExistsAsync(sellerProfileId, cancellationToken))
            return ServiceResult<List<SellerWorkingHourDto>>.Failure(_localizer["Sellers.NotFound"]);

        var workingHours = await _unitOfWork.Repository<SellerWorkingHour>()
            .Query()
            .AsNoTracking()
            .Where(workingHour => workingHour.SellerProfileId == sellerProfileId)
            .OrderBy(workingHour => workingHour.DayOfWeek)
            .ToListAsync(cancellationToken);

        return ServiceResult<List<SellerWorkingHourDto>>.Success(
            workingHours.Select(workingHour => workingHour.ToWorkingHourDto()).ToList(),
            _localizer["Sellers.WorkingHoursLoaded"]);
    }

    public async Task<ServiceResult<List<SellerWorkingHourDto>>> UpdateWorkingHoursAsync(
        UpdateSellerWorkingHoursRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationErrors = ValidateWorkingHoursRequest(request);
        if (validationErrors.Count > 0)
            return ServiceResult<List<SellerWorkingHourDto>>.Failure(validationErrors);

        var seller = await GetOwnedSellerAsync(
            request.SellerProfileId,
            request.UserId,
            cancellationToken);

        if (seller is null)
            return ServiceResult<List<SellerWorkingHourDto>>.Failure(_localizer["Sellers.InvalidOwner"]);

        try
        {
            var existingWorkingHours = await _unitOfWork.Repository<SellerWorkingHour>()
                .Query()
                .Where(workingHour => workingHour.SellerProfileId == request.SellerProfileId)
                .ToListAsync(cancellationToken);

            var existingByDay = existingWorkingHours.ToDictionary(
                workingHour => workingHour.DayOfWeek);

            foreach (var input in request.WorkingHours)
            {
                if (existingByDay.TryGetValue(input.DayOfWeek, out var workingHour))
                {
                    workingHour.ApplyUpdate(input);
                    _unitOfWork.Repository<SellerWorkingHour>().Update(workingHour);
                    continue;
                }

                await _unitOfWork.Repository<SellerWorkingHour>().AddAsync(
                    input.ToWorkingHourEntity(request.SellerProfileId),
                    cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updatedWorkingHours = await _unitOfWork.Repository<SellerWorkingHour>()
                .Query()
                .AsNoTracking()
                .Where(workingHour => workingHour.SellerProfileId == request.SellerProfileId)
                .OrderBy(workingHour => workingHour.DayOfWeek)
                .ToListAsync(cancellationToken);

            return ServiceResult<List<SellerWorkingHourDto>>.Success(
                updatedWorkingHours.Select(workingHour => workingHour.ToWorkingHourDto()).ToList(),
                _localizer["Sellers.WorkingHoursUpdated"]);
        }
        catch
        {
            return ServiceResult<List<SellerWorkingHourDto>>.Failure(_localizer["Common.UnexpectedError"]);
        }
    }

    private async Task<SellerProfile?> LoadTrackedSellerAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return null;

        return await _unitOfWork.Repository<SellerProfile>()
            .Query()
            .Include(seller => seller.Brands)
            .FirstOrDefaultAsync(seller => seller.Id == id, cancellationToken);
    }

    private async Task<SellerProfile?> GetOwnedSellerAsync(
        int sellerProfileId,
        int userId,
        CancellationToken cancellationToken)
    {
        if (sellerProfileId <= 0 || userId <= 0)
            return null;

        var seller = await _sellerRepository.GetQueryable()
            .FirstOrDefaultAsync(item => item.Id == sellerProfileId, cancellationToken);

        if (seller is null)
            return null;

        return seller.OwnerUserId == userId ? seller : null;
    }

    private async Task<bool> SellerExistsAsync(
        int sellerProfileId,
        CancellationToken cancellationToken)
    {
        if (sellerProfileId <= 0)
            return false;

        return await _sellerRepository.GetQueryable()
            .AnyAsync(seller => seller.Id == sellerProfileId, cancellationToken);
    }

    private async Task ClearOtherMainBranchesAsync(
        int sellerProfileId,
        int? excludeBranchId,
        CancellationToken cancellationToken)
    {
        var mainBranches = await _unitOfWork.Repository<SellerBranch>()
            .Query()
            .Where(branch => branch.SellerProfileId == sellerProfileId &&
                branch.IsMain &&
                (!excludeBranchId.HasValue || branch.Id != excludeBranchId.Value))
            .ToListAsync(cancellationToken);

        foreach (var branch in mainBranches)
        {
            branch.IsMain = false;
            _unitOfWork.Repository<SellerBranch>().Update(branch);
        }
    }

    private async Task ReplaceSellerBrandsAsync(
        int sellerProfileId,
        IEnumerable<int> brandIds,
        CancellationToken cancellationToken)
    {
        var existingBrands = await _unitOfWork.Repository<SellerBrand>()
            .Query()
            .Where(sellerBrand => sellerBrand.SellerProfileId == sellerProfileId)
            .ToListAsync(cancellationToken);

        if (existingBrands.Count > 0)
            _unitOfWork.Repository<SellerBrand>().RemoveRange(existingBrands);

        var newBrands = CreateSellerBrands(sellerProfileId, brandIds);
        if (newBrands.Count > 0)
            await _unitOfWork.Repository<SellerBrand>().AddRangeAsync(newBrands, cancellationToken);
    }

    private List<string> ValidateCreateRequest(CreateSellerProfileRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return ValidateCommonRequest(
            request.UserId,
            request.Name,
            request.SellerProfileTypeId,
            request.CityId,
            request.PhoneNumber,
            request.WhatsAppNumber,
            request.Email);
    }

    private List<string> ValidateCreateBranchRequest(CreateSellerBranchRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = ValidateBranchRequest(
            request.UserId,
            request.SellerProfileId,
            request.Name);

        return errors;
    }

    private List<string> ValidateUpdateBranchRequest(UpdateSellerBranchRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0)
            errors.Add(_localizer["Sellers.InvalidOwner"]);

        if (string.IsNullOrWhiteSpace(request.Name))
            errors.Add(_localizer["Sellers.BranchNameRequired"]);

        return errors;
    }

    private List<string> ValidateBranchRequest(
        int userId,
        int sellerProfileId,
        string? name)
    {
        var errors = new List<string>();

        if (userId <= 0)
            errors.Add(_localizer["Sellers.InvalidOwner"]);

        if (sellerProfileId <= 0)
            errors.Add(_localizer["Sellers.NotFound"]);

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(_localizer["Sellers.BranchNameRequired"]);

        return errors;
    }

    private List<string> ValidateWorkingHoursRequest(UpdateSellerWorkingHoursRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        var errors = new List<string>();

        if (request.UserId <= 0)
            errors.Add(_localizer["Sellers.InvalidOwner"]);

        if (request.SellerProfileId <= 0)
            errors.Add(_localizer["Sellers.NotFound"]);

        if (request.WorkingHours is null)
        {
            errors.Add(_localizer["Sellers.InvalidWorkingHours"]);
            return errors;
        }

        var days = new HashSet<int>();

        foreach (var workingHour in request.WorkingHours)
        {
            if (workingHour is null ||
                workingHour.DayOfWeek < 1 ||
                workingHour.DayOfWeek > 7 ||
                !days.Add(workingHour.DayOfWeek))
            {
                errors.Add(_localizer["Sellers.InvalidWorkingHours"]);
                break;
            }

            if (workingHour.IsClosed)
                continue;

            if (!workingHour.OpensAt.HasValue ||
                !workingHour.ClosesAt.HasValue ||
                workingHour.OpensAt.Value >= workingHour.ClosesAt.Value)
            {
                errors.Add(_localizer["Sellers.InvalidWorkingHours"]);
                break;
            }
        }

        return errors;
    }

    private List<string> ValidateUpdateRequest(UpdateSellerProfileRequest? request)
    {
        if (request is null)
            return new List<string> { _localizer["Common.ValidationFailed"] };

        return ValidateCommonRequest(
            request.UserId,
            request.Name,
            request.SellerProfileTypeId,
            request.CityId,
            request.PhoneNumber,
            request.WhatsAppNumber,
            request.Email);
    }

    private List<string> ValidateCommonRequest(
        int userId,
        string? name,
        int sellerProfileTypeId,
        int cityId,
        string? phoneNumber,
        string? whatsAppNumber,
        string? email)
    {
        var errors = new List<string>();

        if (userId <= 0)
            errors.Add(_localizer["Sellers.InvalidOwner"]);

        if (string.IsNullOrWhiteSpace(name))
            errors.Add(_localizer["Sellers.NameRequired"]);

        if (sellerProfileTypeId <= 0)
            errors.Add(_localizer["Sellers.TypeRequired"]);

        if (cityId <= 0)
            errors.Add(_localizer["Sellers.CityRequired"]);

        if (!HasContactInformation(phoneNumber, whatsAppNumber, email))
            errors.Add(_localizer["Sellers.ContactRequired"]);

        return errors;
    }

    private static bool HasContactInformation(
        string? phoneNumber,
        string? whatsAppNumber,
        string? email)
    {
        return !string.IsNullOrWhiteSpace(phoneNumber) ||
            !string.IsNullOrWhiteSpace(whatsAppNumber) ||
            !string.IsNullOrWhiteSpace(email);
    }

    private static List<SellerBrand> CreateSellerBrands(int sellerProfileId, IEnumerable<int> brandIds)
    {
        return brandIds
            .Where(brandId => brandId > 0)
            .Distinct()
            .Select(brandId => new SellerBrand
            {
                SellerProfileId = sellerProfileId,
                BrandId = brandId
            })
            .ToList();
    }

    private static bool CanMutateSeller(SellerProfile seller, int userId)
    {
        if (userId <= 0)
            return false;

        // Older/local seller rows may not have an owner until auth current-user flow is wired.
        return !seller.OwnerUserId.HasValue || seller.OwnerUserId.Value == userId;
    }

    private static int NormalizeTake(int take)
    {
        if (take < 1)
            return 12;

        return take > 50 ? 50 : take;
    }
}
