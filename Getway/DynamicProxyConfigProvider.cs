using Domain.Models;
using Getway.DataAcess;
using Getway.DTO;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;
using System.Collections.ObjectModel;
using System.Net;
using System.Threading.Tasks;
using Yarp.ReverseProxy.Configuration;

namespace Getway
{
    public class DynamicProxyConfigProvider : IProxyConfigProvider
    {
        private readonly IMemoryCache cache;
        private readonly IConfigmanager CFManager;
        private readonly CancellationTokenSource _changeToken = new();
        private List<RouteConfig> routes;
        private List<ClusterConfig> clusters;

        // برای notify کردن تغییرات
        private readonly CancellationTokenSource _configChangeToken = new();

        public DynamicProxyConfigProvider(IMemoryCache cache, IConfigmanager CFManager)
        {
            this.cache = cache;
            this.CFManager = CFManager;
        }

        private void LoadFromDb()
        {
            var projects = CFManager.GetConfig().Result;

            routes = new List<RouteConfig>();
            clusters = new List<ClusterConfig>();   

            foreach (var project in projects)
            {
                foreach(var microservice in project.Microservices)
                {
                    var metadata = new Dictionary<string, string>
                    {
                        ["isautorize"] = "true",
                    };

                    routes.Add(new RouteConfig
                    {
                        RouteId = $"{project.Name}_{microservice.Name}",
                        ClusterId = $"{project.Name}_{microservice.Name}_Cluster",
                        Match = new RouteMatch { Path = $"/{project.Name}/{microservice.Name}/"+ "{**catch-all}" },
                        Metadata = metadata
                    });

                    var dicmicro = new Dictionary<string, DestinationConfig>();
                    foreach (var server in microservice.Server)
                    {
                        dicmicro.Add($"{microservice.Name}_{server.Name}", new DestinationConfig { Address = $"{server.Address}/:{microservice.DestinationPort.ToString()}/{microservice.DestinationPath}" });
                    }

                    clusters.Add(new ClusterConfig
                    {
                        ClusterId = $"{project.Name}_{microservice.Name}_Cluster",
                        Destinations = new ReadOnlyDictionary<string, DestinationConfig>(dicmicro),
                        HealthCheck = new HealthCheckConfig { Active = new ActiveHealthCheckConfig { Enabled = true, Interval = TimeSpan.FromHours(1) } },
                        LoadBalancingPolicy = ((LoadBalancingPolicyType)microservice.LoadBalancingPolicy).ToString(),
                        SessionAffinity = new SessionAffinityConfig { Enabled = false },
                    });
                }
            }
        }

        public IProxyConfig GetConfig()
        {
            LoadFromDb();
            return new DynamicProxyConfig(routes, clusters, new CancellationChangeToken(_configChangeToken.Token));
        }

        // متد برای آپدیت داینامیک (اگر نیاز داری)
        public void UpdateConfig(List<RouteConfig> newRoutes, List<ClusterConfig> newClusters)
        {
            routes = newRoutes;
            clusters = newClusters;

            // اطلاع‌رسانی تغییر
            var oldToken = _configChangeToken;
            oldToken.Cancel();
            oldToken.Dispose();

            // آپدیت کش
            cache.Set("Routes", routes, TimeSpan.FromMinutes(5));
            cache.Set("Clusters", clusters, TimeSpan.FromMinutes(5));
        }

        private class DynamicProxyConfig : IProxyConfig
        {
            public DynamicProxyConfig(IReadOnlyList<RouteConfig> routes,IReadOnlyList<ClusterConfig> clusters,IChangeToken changeToken)
            {
                Routes = routes;
                Clusters = clusters;
                ChangeToken = changeToken;
            }

            public IReadOnlyList<RouteConfig> Routes { get; }
            public IReadOnlyList<ClusterConfig> Clusters { get; }
            public IChangeToken ChangeToken { get; }
        }
    }
}