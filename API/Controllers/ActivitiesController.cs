using System;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers;

public class ActivitiesController(AppDbContext context) : BaseApiController
{
    /* Old style of dependency 
    private readonly AppDbContext context;
    public ActivitiesController(AppDbContext __context)
    {
        this.context=__context;
    } */


    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await context.Activities.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActitvityDetail(string id)
    {
        var activity= await context.Activities.FindAsync(id);
        if(activity ==null) return NotFound();
        return activity;
    }

}
