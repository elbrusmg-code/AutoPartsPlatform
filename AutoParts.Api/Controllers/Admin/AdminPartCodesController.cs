using AutoParts.Api.Common.Constants;
using AutoParts.Api.Common.Extensions;
using AutoParts.Business.Features.PartCodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoParts.Api.Controllers.Admin;

[ApiController, Authorize(Policy = AuthorizationPolicies.AdminOnly), Route("api/admin/part-codes")]
public class AdminPartCodesController(IPartCodeService service) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> List([FromQuery] string? query, CancellationToken ct) => Ok(await service.ListAsync(query, ct));
    [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id, CancellationToken ct) => (await service.GetAsync(id,ct)) is { } x ? Ok(x) : NotFound();
    [HttpPost] public async Task<IActionResult> Create(UpsertPartCodeItemRequest r,CancellationToken ct) => await Execute(async uid => Created(string.Empty, await service.CreateAsync(r,uid,ct)));
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpsertPartCodeItemRequest r,CancellationToken ct) => await Execute(async uid => (await service.UpdateAsync(id,r,uid,ct)) is { } x ? Ok(x) : NotFound());
    [HttpPatch("{id:int}/status")] public async Task<IActionResult> Status(int id,ChangePartCodeStatusRequest r,CancellationToken ct) => await Execute(async uid => (await service.ChangeStatusAsync(id,r,uid,ct)) is { } x ? Ok(x) : NotFound());
    [HttpPost("{id:int}/aliases")] public async Task<IActionResult> Alias(int id,AddPartCodeAliasRequest r,CancellationToken ct) => await Execute(async uid => (await service.AddAliasAsync(id,r,uid,ct)) is { } x ? Ok(x) : NotFound());
    [HttpDelete("{id:int}/aliases/{aliasId:int}")] public async Task<IActionResult> DeleteAlias(int id,int aliasId,CancellationToken ct) => await Execute(async uid => await service.RemoveAliasAsync(id,aliasId,uid,ct)?NoContent():NotFound());
    [HttpPost("{id:int}/fitments")] public async Task<IActionResult> Fitment(int id,AddPartCodeFitmentRequest r,CancellationToken ct) => await Execute(async uid => (await service.AddFitmentAsync(id,r,uid,ct)) is { } x ? Ok(x) : NotFound());
    [HttpDelete("{id:int}/fitments/{fitmentId:int}")] public async Task<IActionResult> DeleteFitment(int id,int fitmentId,CancellationToken ct) => await Execute(async uid => await service.RemoveFitmentAsync(id,fitmentId,uid,ct)?NoContent():NotFound());
    private async Task<IActionResult> Execute(Func<int,Task<IActionResult>> action)
    {
        var uid=User.GetUserId(); if(!uid.HasValue)return Unauthorized();
        try{return await action(uid.Value);}catch(DbUpdateException){return Conflict(new{message="Bu kod və ya alias artıq kataloqda mövcuddur."});}catch(ArgumentException e){return BadRequest(new{message=e.Message});}
    }
}
