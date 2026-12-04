namespace ProductService
{
    public class ProductEndpoints
    {
        public static void MapProductEndpoints(IEndpointRouteBuilder app)
        {
            // GET: /api/products
            app.MapGet("/api/products/GetProducts", () =>
            {
                var products = new[]
                {
                    new { Id = 1, Name = "Laptop", SKU = "ELEC-001", Price = 55000, Stock = 20 },
                    new { Id = 2, Name = "Mouse", SKU = "ELEC-002", Price = 599, Stock = 100 },
                    new { Id = 3, Name = "Keyboard", SKU = "ELEC-003", Price = 1299, Stock = 50 },
                    new { Id = 4, Name = "Monitor", SKU = "ELEC-004", Price = 12000, Stock = 15 },
                    new { Id = 5, Name = "Headphones", SKU = "ELEC-005", Price = 1999, Stock = 40 },
                    new { Id = 6, Name = "Mobile", SKU = "ELEC-006", Price = 25000, Stock = 30 },
                    new { Id = 7, Name = "Charger", SKU = "ELEC-007", Price = 799, Stock = 75 },
                    new { Id = 8, Name = "USB Cable", SKU = "ELEC-008", Price = 299, Stock = 150 },
                    new { Id = 9, Name = "Webcam", SKU = "ELEC-009", Price = 3499, Stock = 25 },
                    new { Id = 10, Name = "Speaker", SKU = "ELEC-010", Price = 2499, Stock = 35 }
                };

                return Results.Ok(products);
            });
        }
    }
}