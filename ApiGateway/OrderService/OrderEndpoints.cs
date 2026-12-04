namespace OrderService
{
    public class OrderEndpoints
    {
        public static void MapOrderEndpoints(IEndpointRouteBuilder app)
        {
            // GET: /api/orders
            app.MapGet("/api/orders/GetOrders", () =>
            {
                var orders = new[]
                {
                    new { Id = 1, ProductName = "Laptop", Qty = 2 },
                    new { Id = 2, ProductName = "Mouse", Qty = 5 },
                    new { Id = 3, ProductName = "Keyboard", Qty = 3 },
                    new { Id = 4, ProductName = "Monitor", Qty = 2 },
                    new { Id = 5, ProductName = "Headphones", Qty = 4 },
                    new { Id = 6, ProductName = "Mobile", Qty = 3 },
                    new { Id = 7, ProductName = "Charger", Qty = 6 },
                    new { Id = 8, ProductName = "USB Cable", Qty = 10 },
                    new { Id = 9, ProductName = "Webcam", Qty = 2 },
                    new { Id = 10, ProductName = "Speaker", Qty = 4 }
                };

                return Results.Ok(orders);
            });
        }
    }
}