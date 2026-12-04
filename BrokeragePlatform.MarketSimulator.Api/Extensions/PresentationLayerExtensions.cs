namespace BrokeragePlatform.MarketSimulator.Api.Extensions
{
    public static class PresentationLayerExtensions
    {
        public static IServiceCollection AddCors(this IServiceCollection services,string name) 
        {
            services.AddCors(options =>
            {
                options.AddPolicy(name: name,
                                  policy =>
                                  {
                                      policy.WithOrigins("http://example.com",
                                                          "http://www.contoso.com");
                                  });
            });

            return services;
        }
    }
}
