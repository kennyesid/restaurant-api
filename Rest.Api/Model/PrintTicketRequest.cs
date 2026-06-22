namespace Rest.Api.Model
{
    public class PrintTicketRequest
    {
        public string BusinessName { get; set; } = "MI NEGOCIO S.A.";
        public string Nit { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public string MethodPayment { get; set; } = "";
        public string OrdenType { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public List<TicketItem> Items { get; set; } = new();
        public decimal Total { get; set; }
        public string Footer { get; set; } = "Gracias por su compra.";
    }
}
