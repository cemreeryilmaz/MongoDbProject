using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.BannerDtos;
using Travel.Web.DTOs.RouteDtos;
using Travel.Web.Services.RouteServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RouteController(IRouteService _routeService, IMapper _mapper) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var routes = await _routeService.GetAllAsync();
            return View(routes);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string city)
        {
            if (string.IsNullOrEmpty(city))
            {
                var routes = await _routeService.GetAllAsync();
                return View(routes);
            }
            else
            {
                var routesByCity = await _routeService.GetlAllByCityAsync(city);
                return View(routesByCity);
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRouteDto createRouteDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createRouteDto);
            }
            await _routeService.CreateAsync(createRouteDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(string id)
        {
            var route = await _routeService.GetByIdAsync(id);
            var updateRoute = _mapper.Map<UpdateRouteDto>(route);
            return View(updateRoute);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateRouteDto updateRouteDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateRouteDto);
            }

            await _routeService.UpdateAsync(updateRouteDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _routeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
