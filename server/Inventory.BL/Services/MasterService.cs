using FluentValidation;
using Inventory.BL.DTOs;
using Inventory.BL.Interfaces;
using Inventory.Core.Exceptions;
using Inventory.Core.Models;
using Inventory.Core.Pagination;
using Inventory.DAL.Interfaces;

namespace Inventory.BL.Services;

public sealed class MasterService : IMasterService
{
    private readonly IMasterRepository _repository;
    private readonly IValidator<MasterRequestDto> _validator;

    public MasterService(IMasterRepository repository, IValidator<MasterRequestDto> validator)
    {
        _repository = repository;
        _validator = validator;
    }

    public async Task<PagedResponse<MasterResponseDto>> GetPagedAsync(
        string masterKey,
        PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _repository.GetPagedAsync(masterKey, request, cancellationToken);
        return new PagedResponse<MasterResponseDto>
        {
            Items = result.Items.Select(Map).ToArray(),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<MasterResponseDto> GetByIdAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(masterKey, id, cancellationToken);
        return item is null
            ? throw new NotFoundException($"The requested {masterKey} record was not found.")
            : Map(item);
    }

    public async Task<long> CreateAsync(
        string masterKey,
        MasterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var model = Map(request);
        return await _repository.CreateAsync(masterKey, model, null, cancellationToken);
    }

    public async Task UpdateAsync(
        string masterKey,
        long id,
        MasterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        var updated = await _repository.UpdateAsync(masterKey, id, Map(request), null, cancellationToken);
        if (!updated)
            throw new NotFoundException($"The requested {masterKey} record was not found.");
    }

    public async Task DeleteAsync(
        string masterKey,
        long id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(masterKey, id, cancellationToken);
        if (!deleted)
            throw new NotFoundException($"The requested {masterKey} record was not found.");
    }

    private static MasterRequest Map(MasterRequestDto request) =>
        new()
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ExtraData = request.ExtraData,
            IsActive = request.IsActive
        };

    private static MasterResponseDto Map(MasterDto item) =>
        new()
        {
            Id = item.Id,
            Code = item.Code,
            Name = item.Name,
            Description = item.Description,
            ExtraData = item.ExtraData,
            CreatedDate = item.CreatedDate,
            UpdatedDate = item.UpdatedDate,
            IsActive = item.IsActive
        };
}
