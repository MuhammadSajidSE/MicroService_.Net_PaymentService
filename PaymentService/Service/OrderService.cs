namespace PaymentService.Service
{
    public class OrderService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiGatewayUrl;

        public OrderService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiGatewayUrl = config["ServiceUrls:ApiGateway"];
        }
        public async Task<string> GetAllOrderFromGateway()
        {
            // Call the User service via API Gateway
            var response = await _httpClient.GetAsync($"{_apiGatewayUrl}/Order/AllOrder");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
