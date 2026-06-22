namespace Rest.Api.Model
{
    public class ProductDetailProduct
    {
        public long Id { get; set; }
        public int ProductId { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string ReasonModification { get; set; } = "";
        public int Quantity { get; set; }
        public List<string>? ProductFittings { get; set; } = new();
        public bool State { get; set; }
    }

    public class OrderDetail
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public List<ProductDetailProduct>? ProductDetailProduct { get; set; } = new();
        public string ReasonModification { get; set; } = "";
        public bool IsCountable { get; set; }
        public List<string>? ProductFittings { get; set; } = new();
    }

    public class OrderPrintRequest
    {
        public List<OrderDetail>? Detail { get; set; } = new();
        public string PaymentType { get; set; } = "";
        public int UserId { get; set; }
        public int UserCustomerId { get; set; }
        public string UserName { get; set; } = "";
        public string UserDocument { get; set; } = "";
        public int OrderNumber { get; set; }
        public int OrderStatus { get; set; }
        public int TenantId { get; set; }
        public bool State { get; set; }
        public decimal Total { get; set; }
        public string OrderType { get; set; } = "";
        public string Shift { get; set; } = "";
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
