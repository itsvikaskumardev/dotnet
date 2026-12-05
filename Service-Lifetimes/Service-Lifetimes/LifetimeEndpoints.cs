using Microsoft.AspNetCore.Http.HttpResults;
using Service_Lifetimes.Services;

namespace Service_Lifetimes
{
    // Extension class for registering Minimal API endpoints cleanly outside Program.cs
    public static class LifetimeEndpoints
    {
        // Extension method on IEndpointRouteBuilder so Program.cs can call app.MapLifeTimeEndpoint()
        public static IEndpointRouteBuilder MapLifeTimeEndpoint(this IEndpointRouteBuilder app)
        {
            // Inject IMyService twice in the same HTTP request (service1 and service2)
            // so we can compare their instance IDs in one response:
            // - Singleton: _Service1s and _Service2s are identical across all requests.
            // - Scoped:    _Service1s and _Service2s match within one request, but change on the next request.
            // - Transient: _Service1s and _Service2s are always different, even within the same request.
            app.MapGet("/getGuid", (IMyService service1, IMyService service2) =>
            {
                return Results.Ok(new
                {
                    _Service1s = service1.GetInstanceId(), // beacseu of transiet 2 bar service call kregi ..
                    _Service2s = service2.GetInstanceId()
                });
            });

            return app;
        }
    }
}
