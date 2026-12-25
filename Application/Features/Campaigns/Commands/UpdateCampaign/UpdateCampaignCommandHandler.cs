using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Campaigns.Commands.UpdateCampaign;

public sealed class UpdateCampaignCommandHandler
    : IRequestHandler<UpdateCampaignCommand, Result<UpdatedCampaignDto>>
{
    private readonly IAppDbContext _db;
    private readonly IGenericRepository<Campaign> _repo;
    private readonly IUnitOfWork _uow;
    private readonly TimeProvider _time;

    public UpdateCampaignCommandHandler(IAppDbContext db, IGenericRepository<Campaign> repo,
        IUnitOfWork uow, TimeProvider time)
    {
        _db = db; _repo = repo; _uow = uow; _time = time;
    }

    public async Task<Result<UpdatedCampaignDto>> Handle(UpdateCampaignCommand r, CancellationToken ct)
    {
        var campaign = await _repo.GetByIdAsync(r.Id, ct);
        if (campaign is null)
            return Result.Failure<UpdatedCampaignDto>(CampaignErrors.NotFound);

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == r.CategoryId, ct);
        if (!categoryExists)
            return Result.Failure<UpdatedCampaignDto>(CategoryErrors.NotFound);

        var now = _time.GetUtcNow().UtcDateTime;

        var update = campaign.Update(r.TitleAr, r.TitleEn, r.DescriptionAr, r.DescriptionEn,
            r.CategoryId, r.EndDate, r.GoalAmount, now);
        if (update.IsFailure)
            return Result.Failure<UpdatedCampaignDto>(update.Error);

        _uow.SetOriginalRowVersion(campaign, Convert.FromBase64String(r.RowVersion));

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure<UpdatedCampaignDto>(CampaignErrors.ConcurrencyConflict);
        }

        return Result.Success(UpdateCampaignMapper.ToCampaignAdminDto(campaign, now));
    }
}