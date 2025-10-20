using CityTransport.Data.Interfaces;
using CityTransport.Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace CityTransport.API.Areas.Public.Controllers;

[Area("Public")]
[Route("public/api/[controller]")]
[ApiController]
public class RoutesController(IRouteRepository repo) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<BusRoute>> GetAll() => Ok(repo.GetAllRoutes());

    [HttpGet("{id:int}")]
    public ActionResult<BusRoute> GetById(int id)
    {
        var route = repo.GetRouteById(id);
        return route is null ? NotFound() : Ok(route);
    }
}
