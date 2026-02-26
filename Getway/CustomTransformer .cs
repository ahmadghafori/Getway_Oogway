using Getway.Policy;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace Getway
{
    public class CustomTransformer : ITransformProvider
    {
        public void Apply(TransformBuilderContext context)
        {
            context.AddRequestTransform(async transformContext =>
            {
                // کدهای قبل از ارسال
                var httpcontext = transformContext.HttpContext;
                if (httpcontext is null)
                {
                    await GatewayResponses.HasNullValue(transformContext, "HttpContext");
                    return;
                }

                var routeconfig = httpcontext.GetEndpoint()?.Metadata.GetMetadata<Yarp.ReverseProxy.Model.RouteModel>();

                if (routeconfig is null)
                {
                    await GatewayResponses.HasNullValue(transformContext, "RouteConfig");
                    return;
                }

                var clustername = routeconfig.Config.RouteId;
                if (string.IsNullOrEmpty(clustername))
                {
                    await GatewayResponses.HasNullValue(transformContext, "ClusterName");
                    return;
                }

                var config = clustername.Split("_");
                if (config.Length != 2)
                {
                    await GatewayResponses.RouteIdFaild(transformContext);
                    return;
                }


                var project = config.FirstOrDefault();
                var microservice = config.LastOrDefault();

                var controllername = httpcontext.GetRouteData()?.Values.FirstOrDefault().Value.ToString();
                if (string.IsNullOrEmpty(controllername))
                {
                    await GatewayResponses.HasNullValue(transformContext, "ControllerName");
                    return;
                }


                var method = httpcontext.Request.Method;
                if (string.IsNullOrEmpty(method))
                {
                    await GatewayResponses.HasNullValue(transformContext, "Method");
                    return;
                }

                //project - microservice - controllername - method
                bool ISAutorize = false;
                var metadata = routeconfig.Config.Metadata;
                if(metadata is not null)
                {
                    if(metadata.TryGetValue("isautorize", out var autorize))
                    {
                        ISAutorize = autorize is null ? false : autorize.ToLower().Equals("true") ? true : false;
                    }
                }

                if (ISAutorize)
                {
                    if (httpcontext.Response.Headers.TryGetValue("Authorization", out var token))
                    {
                        var ISAccess = await AuthorizationHandler.GetAccess(project, microservice, controllername, method,token);
                        if (!ISAccess)
                        {
                            await GatewayResponses.Forbidden(transformContext);
                            return;
                        }
                    }
                    else
                    {
                        await GatewayResponses.Unauthorized(transformContext);
                        return;
                    }
                }

                transformContext.ProxyRequest.Headers.Add("X-Gateway-Proxy", "Getway");
            });

            context.AddResponseTransform(async transformContext =>
            {
                // کدهای بعد از دریافت
                transformContext.HttpContext.Response.Headers["X-Proxied-By"] = "Getway";
            });
        }

        public void ValidateCluster(TransformClusterValidationContext context)
        {
            // خالی بذار
        }

        public void ValidateRoute(TransformRouteValidationContext context)
        {
            // خالی بذار
        }
    }
}
