// DeleteCampaignCommandHandler.cs
using Application.Interfaces;
using Domain.Common;
using Domain.Common.Errors;
using Domain.Entities;
using MediatR;

namespace Application.Features.Campaigns.Commands.DeleteCampaign;

public sealed class DeleteCampaignCommandHandler : IRequestHandler<DeleteCampaignCommand, Result>
{
    private readonly IGenericRepository<Campaign> _repo;
    private readonly IUnitOfWork _uow;

    public DeleteCampaignCommandHandler(IGenericRepository<Campaign> repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<Result> Handle(DeleteCampaignCommand r, CancellationToken ct)
    {
        var campaign = await _repo.GetByIdAsync(r.Id, ct);
        if (campaign is null)
            return Result.Failure(CampaignErrors.NotFound);

        _repo.Delete(campaign);
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }
}