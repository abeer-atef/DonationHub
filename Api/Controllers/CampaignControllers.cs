
using System.Security.Claims;
using Api.Contracts;
using Api.Extensions;
using Application.Features.Campaigns.Commands.CreateCampaign;
using Application.Features.Campaigns.Commands.DeleteCampaign;
using Application.Features.Campaigns.Commands.UpdateCampaign;
using Application.Features.Campaigns.Queries.GetCampaignByID;
using Application.Features.Campaigns.Queries.GetCampaigns;
using Application.Features.Campaigns.Queries.GetSuccessStories;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/campaigns")]
public class CampaignsController : ControllerBase
{
    private readonly IMediator _mediator;
    public CampaignsController(IMediator mediator) => _mediator = mediator;

    private Guid CurrentUserId => User.GetUserId();

    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => (await _mediator.Send(new GetCampaignsQuery(Request.GetLanguage()), ct)).ToActionResult();

    [HttpGet("success-stories"), AllowAnonymous]
    public async Task<IActionResult> GetSuccessStories(CancellationToken ct)
        => (await _mediator.Send(new GetSuccessStoriesQuery(Request.GetLanguage()), ct)).ToActionResult();

    [HttpGet("{id:guid}"), AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => (await _mediator.Send(new GetCampaignQuery(id, Request.GetLanguage()), ct)).ToActionResult();

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(CreateCampaignRequest body, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateCampaignCommand(
            body.TitleAr, body.TitleEn, body.DescriptionAr, body.DescriptionEn,
            body.GoalAmount, body.EndDate, body.CategoryId, CurrentUserId), ct);

        return result.IsFailure
            ? result.ToProblem()
            : CreatedAtAction(nameof(GetById), new { id = result.Value().Id }, result.Value());
    }

    [HttpPut("{id:guid}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(Guid id, UpdateCampaignRequest body, CancellationToken ct)
        => (await _mediator.Send(new UpdateCampaignCommand(
            id, body.TitleAr, body.TitleEn, body.DescriptionAr, body.DescriptionEn,
            body.GoalAmount, body.EndDate, body.CategoryId, body.RowVersion), ct)).ToActionResult();

    [HttpDelete("{id:guid}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => (await _mediator.Send(new DeleteCampaignCommand(id), ct)).ToActionResult();


}