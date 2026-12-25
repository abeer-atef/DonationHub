using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns.Commands.CreateCampaign;

public sealed class CreateCampaignCommandHandler
    : IRequestHandler<CreateCampaignCommand, Result<CreatedCampaignDto>>
{
    private readonly IAppDbContext _db;
    private readonly IGenericRepository<Campaign> _repo;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public CreateCampaignCommandHandler(IAppDbContext db, IGenericRepository<Campaign> repo,
        IUnitOfWork uow, TimeProvider time)
    {
        _db = db; _repo = repo; _uow = uow; _time = time;
    }

    public async Task<Result<CreatedCampaignDto>> Handle(CreateCampaignCommand r, CancellationToken ct)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == r.CategoryId, ct);
        if (!categoryExists)
            return Result.Failure<CreatedCampaignDto>(CategoryErrors.NotFound);

        var now = _time.GetUtcNow().UtcDateTime;

        var created = Campaign.Create(r.TitleAr, r.TitleEn, r.DescriptionAr, r.DescriptionEn,
            r.GoalAmount, r.EndDate, r.CategoryId, r.CreatedByUserId, now);
        if (created.IsFailure)
            return Result.Failure<CreatedCampaignDto>(created.Error);

        var campaign = created.Value();
        await _repo.AddAsync(campaign, ct);
        await _uow.SaveChangesAsync(ct);

        return Result.Success(CreateCampaignMapper.ToCampaignAdminDto(campaign, now));
    }
}