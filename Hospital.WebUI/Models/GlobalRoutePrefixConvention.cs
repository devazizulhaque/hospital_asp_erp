using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Hospital.WebUI.Models
{
    public class GlobalRoutePrefixConvention : IApplicationModelConvention
    {
        private readonly AttributeRouteModel _routePrefix;
        private readonly string[] _excludedRoutes;

        public GlobalRoutePrefixConvention(string prefix, params string[] excludedRoutes)
        {
            _routePrefix = new AttributeRouteModel(new RouteAttribute(prefix));
            _excludedRoutes = excludedRoutes.Select(r => r.TrimStart('/').ToLowerInvariant()).ToArray();
        }

        public void Apply(ApplicationModel application)
        {
            foreach (ControllerModel controller in application.Controllers)
            {
                foreach (SelectorModel selector in controller.Selectors)
                {
                    if (selector.AttributeRouteModel?.Template is string template)
                    {
                        // Skip excluded routes
                        if (_excludedRoutes.Any(excluded => template.ToLowerInvariant().StartsWith(excluded)))
                        {
                            continue;
                        }

                        // Combine prefix with existing route
                        selector.AttributeRouteModel = AttributeRouteModel.CombineAttributeRouteModel(
                            _routePrefix,
                            selector.AttributeRouteModel);
                    }
                    else
                    {
                        // Apply prefix to controllers without explicit routes
                        selector.AttributeRouteModel = _routePrefix;
                    }
                }
            }
        }
    }
}
