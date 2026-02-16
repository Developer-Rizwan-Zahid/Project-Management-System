using LinearPMBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LinearPMBackend.Controllers
{
    // NOTE: Filter endpoints have been moved to TasksController and ProjectsController
    // to avoid route conflicts. This controller is kept for FilterService dependency
    // but endpoints are now in their respective resource controllers.
    [ApiController]
    [Route("filters")]
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = true)] // Hide from Swagger to avoid conflicts
    public class FiltersController : ControllerBase
    {
        private readonly FilterService _filters;

        public FiltersController(FilterService filters)
        {
            _filters = filters;
        }

        // Endpoints moved to:
        // - GET /tasks/filter -> TasksController.FilterTasks
        // - GET /projects/filter -> ProjectsController.FilterProjects
    }
}




