using System;
using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ESCPOS_NET;
using ESCPOS_NET.Emitters;
using ESCPOS_NET.Utilities;
using System.IO.Ports;
using Rest.Api.Model;

namespace Rest.Api.Services
{
    public class PrinterService : IDisposable
    {
        private readonly ILogger<PrinterService> _logger;
        private readonly IConfiguration _configuration;
        private readonly EPSON _emitter;
        private SerialPort? _serialPort;

        public PrinterService(ILogger<PrinterService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            _emitter = new EPSON();

            // 3. Leemos el puerto dinámicamente. Si no existe, usa "COM1" por defecto.
            var portName = _configuration.GetValue<string>("PrinterSettings:PortName") ?? "COM18";

            try
            {
                _serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One);
                _serialPort.Open();
                _logger.LogInformation($"✅ Impresora conectada dinámicamente en {portName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ No se pudo conectar a la impresora en {portName}");
            }
        }

        //public PrinterService(ILogger<PrinterService> logger)
        //{
        //    _logger = logger;
        //    _emitter = new EPSON();

        //    var portName = "COM18";

        //    try
        //    {
        //        _serialPort = new SerialPort(portName, 9600, Parity.None, 8, StopBits.One);
        //        _serialPort.Open();
        //        _logger.LogInformation($"✅ Impresora conectada en {portName}");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"❌ No se pudo conectar a la impresora en {portName}");
        //    }
        //}

        public async Task<bool> PrintSampleAsync()
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                _logger.LogError("No se puede imprimir, la impresora no está conectada.");
                return false;
            }

            try
            {
                // 1. Creas el constructor de comandos
                var builder = new ByteArrayBuilder();

                // 2. Añades los comandos ESC/POS usando el emisor
                builder.Append(_emitter.Initialize());
                builder.Append(_emitter.CenterAlign());
                //builder.Append(_emitter.Initialize());

                // Saltos de línea arriba (espacio antes del ticket)
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine("MI NEGOCIO S.A."));
                builder.Append(_emitter.PrintLine("¡Prueba Exitosa!"));
                builder.Append(_emitter.PrintLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}"));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine("Gracias por su compra."));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.PrintLine(""));
                builder.Append(_emitter.FeedLines(5));
                builder.Append(_emitter.FullCut()); // Corta el papel

                // 3. Obtienes el array de bytes para enviar
                var bytesToSend = builder.ToArray();

                // 4. Envías el comando a la impresora
                await _serialPort.BaseStream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

                _logger.LogInformation("✅ Impresión enviada correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error durante la impresión.");
                return false;
            }
        }

        // Método para liberar el puerto cuando se cierra la aplicación
        public void Dispose()
        {
            _serialPort?.Close();
            _serialPort?.Dispose();
        }

        public async Task<bool> PrintTicketAsync(OrderPrintRequest request)
        {
            try
            {
                if (_serialPort == null || !_serialPort.IsOpen)
                {
                    _logger.LogError("❌ La impresora no está conectada o el puerto no está abierto.");
                    return false;
                }

                var builder = new ByteArrayBuilder();

                // 1. Generas el contenido del ticket una sola vez
                var ticketContent = BuildTicketContent(request);
                byte[] textBytes = Encoding.UTF8.GetBytes(ticketContent);

                //builder.Append(new byte[] { 0x1B, 0x45, 0x01 });

                // 2. Agregas este bucle 'for' para que repita el proceso 2 veces en el buffer
                for (int i = 0; i < 2; i++)
                {
                    builder.Append(_emitter.Initialize());
                    builder.Append(_emitter.PrintLine(""));

                    builder.Append(textBytes);           // Imprime el ticket
                    builder.Append(_emitter.FeedLines(2)); // Avanza el papel para que el corte no pise las letras
                    builder.Append(_emitter.FullCut());    // ✂️ CORTE: Cortará la primera copia, y luego la segunda
                }

                // 3. Envías todo el bloque junto a la impresora
                var bytesToSend = builder.ToArray();
                await _serialPort.BaseStream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

                _logger.LogInformation("✅ Ticket impreso y cortado 2 veces correctamente.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error durante la impresión.");
                return false;
            }
        }

        private string BuildTicketContent(OrderPrintRequest order)
        {
            try
            {
                var sb = new StringBuilder();

                // Constantes de control temporales para el String
                //const string BOLD_ON = "[BOLD_ON]";
                //const string BOLD_OFF = "[BOLD_OFF]";

                // Configuración de anchos
                const int quantityWidth = 5;
                const int maxProductLength = 25;
                const int priceWidth = 10;
                const int totalWidth = quantityWidth + maxProductLength + priceWidth + 2;

                // Encabezado
                sb.AppendLine(new string('=', totalWidth));
                // 💡 Nombre del negocio en negrita
                sb.AppendLine($"{CentrarTexto("LA COCINA DE YESHUA", totalWidth)}");
                sb.AppendLine(new string('=', totalWidth));

                // Datos del pedido (Relevantes para despacho y cocina)
                sb.AppendLine($"Pedido #: {order.OrderNumber}");
                sb.AppendLine($"Tipo: {order.OrderType.ToUpper()}");
                sb.AppendLine($"Pago: {order.PaymentType.ToUpper()}");
                sb.AppendLine($"Fecha: {order.CreatedAt:dd/MM/yyyy HH:mm:ss}");

                // Cliente
                if (!string.IsNullOrEmpty(order.UserName))
                    sb.AppendLine($"Cliente: {order.UserName.ToUpper()}");
                if (!string.IsNullOrEmpty(order.UserDocument))
                    sb.AppendLine($"Documento: {order.UserDocument.ToUpper()}");

                sb.AppendLine(new string('-', totalWidth));

                // Cabecera de productos
                sb.AppendLine($"{"CANT".PadRight(quantityWidth)} {"PRODUCTO".PadRight(maxProductLength)} {"PRECIO".PadLeft(priceWidth)}");
                sb.AppendLine(new string('-', totalWidth));

                // Productos principales
                decimal subtotal = 0;
                foreach (var item in order.Detail.Where(x => x.IsCountable))
                {
                    string quantity = item.Quantity.ToString().PadRight(quantityWidth);
                    string productName = TruncateProduct(item.Name, maxProductLength);
                    string price = $"{item.Price:F2}".PadLeft(priceWidth);

                    // 💡 El producto principal y su cantidad en negrita para facilitar la lectura en cocina
                    sb.AppendLine($"{quantity} {productName.PadRight(maxProductLength)} {price}");
                    subtotal += item.Price * item.Quantity;

                    // Productos detalle (hijos) - Sin negrita para mantener jerarquía visual
                    foreach (var detail in item.ProductDetailProduct)
                    {
                        if (detail.Quantity > 0)
                        {
                            string detailQuantity = detail.Quantity.ToString().PadRight(quantityWidth);
                            string detailName = "   " + TruncateProduct(detail.Name, maxProductLength - 4);
                            string detailPrice = $"{detail.Price:F2}".PadLeft(priceWidth);
                            sb.AppendLine($"{detailQuantity} {detailName.PadRight(maxProductLength)} {detailPrice}");
                        }

                        // Modificaciones (extras)
                        if (!string.IsNullOrEmpty(detail.ReasonModification))
                        {
                            string modName = "      " + TruncateProduct(detail.ReasonModification, maxProductLength - 6);
                            sb.AppendLine($"{"".PadRight(quantityWidth)} {modName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
                        }

                        // Fittings (guarniciones)
                        foreach (var fitting in detail.ProductFittings)
                        {
                            string fittingName = "      " + TruncateProduct(fitting, maxProductLength - 6);
                            sb.AppendLine($"{"".PadRight(quantityWidth)} {fittingName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
                        }
                    }

                    // Modificación del item principal
                    if (!string.IsNullOrEmpty(item.ReasonModification))
                    {
                        string modName = "   " + TruncateProduct(item.ReasonModification, maxProductLength - 4);
                        sb.AppendLine($"{"".PadRight(quantityWidth)} {modName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
                    }
                }

                sb.AppendLine(new string('-', totalWidth));

                // Totales (El valor más relevante de la transacción)
                string totalLine = $"{"".PadRight(quantityWidth)} {"TOTAL".PadRight(maxProductLength)} {order.Total:F2}".PadLeft(totalWidth);
                sb.AppendLine($"{totalLine}");

                sb.AppendLine(new string('=', totalWidth));
                sb.AppendLine("");

                // Footer
                sb.AppendLine(CentrarTexto("Gracias por su compra", totalWidth));
                sb.AppendLine(CentrarTexto("Vuelva pronto", totalWidth));
                sb.AppendLine("");

                return sb.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error durante la generación del ticket.");
                return null;
            }
        }

        //private string BuildTicketContent(OrderPrintRequest order)
        //{
        //    try
        //    {
        //        var sb = new StringBuilder();

        //        // Configuración de anchos
        //        const int quantityWidth = 5;          // Ancho para cantidad
        //        const int maxProductLength = 30;      // Ancho para producto
        //        const int priceWidth = 10;            // Ancho para precio
        //        const int totalWidth = quantityWidth + maxProductLength + priceWidth + 2;

        //        // Encabezado
        //        sb.AppendLine(new string('=', totalWidth));
        //        sb.AppendLine(CentrarTexto("LA COCINA DE YESHUA", totalWidth));
        //        sb.AppendLine(new string('=', totalWidth));

        //        // Datos del pedido
        //        sb.AppendLine($"Orden #: {order.OrderNumber}");
        //        sb.AppendLine($"Tipo: {order.OrderType}");
        //        //sb.AppendLine($"Turno: {order.Shift}");
        //        sb.AppendLine($"Pago: {order.PaymentType.ToUpper()}");
        //        sb.AppendLine($"Fecha: {order.CreatedAt:dd/MM/yyyy HH:mm:ss}");

        //        // Cliente
        //        if (!string.IsNullOrEmpty(order.UserName))
        //            sb.AppendLine($"Cliente: {order.UserName}");
        //        if (!string.IsNullOrEmpty(order.UserDocument))
        //            sb.AppendLine($"Documento: {order.UserDocument}");

        //        sb.AppendLine(new string('-', totalWidth));

        //        // Cabecera de productos (CANTIDAD | PRODUCTO | PRECIO)
        //        sb.AppendLine($"{"CANT".PadRight(quantityWidth)} {"PRODUCTO".PadRight(maxProductLength)} {"PRECIO".PadLeft(priceWidth)}");
        //        sb.AppendLine(new string('-', totalWidth));

        //        // Productos principales
        //        decimal subtotal = 0;
        //        foreach (var item in order.Detail.Where(x => x.IsCountable))
        //        {
        //            string quantity = item.Quantity.ToString().PadRight(quantityWidth);
        //            string productName = TruncateProduct(item.Name, maxProductLength);
        //            string price = $"{item.Price:F2}".PadLeft(priceWidth);

        //            sb.AppendLine($"{quantity} {productName.PadRight(maxProductLength)} {price}");
        //            subtotal += item.Price * item.Quantity;

        //            // Productos detalle (hijos) - indentados
        //            foreach (var detail in item.ProductDetailProduct)
        //            {
        //                if (detail.Quantity > 0)
        //                {
        //                    string detailQuantity = detail.Quantity.ToString().PadRight(quantityWidth);
        //                    string detailName = "   " + TruncateProduct(detail.Name, maxProductLength - 4);
        //                    string detailPrice = $"{detail.Price:F2}".PadLeft(priceWidth);
        //                    sb.AppendLine($"{detailQuantity} {detailName.PadRight(maxProductLength)} {detailPrice}");
        //                }

        //                // Modificaciones (extras)
        //                if (!string.IsNullOrEmpty(detail.ReasonModification))
        //                {
        //                    string modName = "      " + TruncateProduct(detail.ReasonModification, maxProductLength - 6);
        //                    sb.AppendLine($"{"".PadRight(quantityWidth)} {modName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
        //                }

        //                // Fittings (guarniciones)
        //                foreach (var fitting in detail.ProductFittings)
        //                {
        //                    string fittingName = "      " + TruncateProduct(fitting, maxProductLength - 6);
        //                    sb.AppendLine($"{"".PadRight(quantityWidth)} {fittingName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
        //                }
        //            }

        //            // Modificación del item principal
        //            if (!string.IsNullOrEmpty(item.ReasonModification))
        //            {
        //                string modName = "   " + TruncateProduct(item.ReasonModification, maxProductLength - 4);
        //                sb.AppendLine($"{"".PadRight(quantityWidth)} {modName.PadRight(maxProductLength)} {"".PadLeft(priceWidth)}");
        //            }
        //        }

        //        sb.AppendLine(new string('-', totalWidth));

        //        // Totales
        //        //sb.AppendLine($"{"".PadRight(quantityWidth)} {"SUBTOTAL".PadRight(maxProductLength)} {subtotal:F2}".PadLeft(totalWidth));

        //        //decimal iva = subtotal * 0.13m;
        //        //sb.AppendLine($"{"".PadRight(quantityWidth)} {"IVA (13%)".PadRight(maxProductLength)} {iva:F2}".PadLeft(totalWidth));

        //        sb.AppendLine($"{"".PadRight(quantityWidth)} {"TOTAL".PadRight(maxProductLength)} {order.Total:F2}".PadLeft(totalWidth));

        //        sb.AppendLine(new string('=', totalWidth));
        //        sb.AppendLine("");

        //        // Footer
        //        sb.AppendLine(CentrarTexto("Gracias por su compra", totalWidth));
        //        sb.AppendLine(CentrarTexto("Vuelva pronto", totalWidth));
        //        sb.AppendLine("");
        //        //sb.AppendLine(new string('=', totalWidth));

        //        return sb.ToString();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "❌ Error durante la impresión.");
        //        return null;
        //    }
        //}

        private string CentrarTexto(string texto, int anchoTotal)
        {
            if (string.IsNullOrEmpty(texto)) return "";

            int espacios = (anchoTotal - texto.Length) / 2;
            if (espacios < 0) espacios = 0;

            return new string(' ', espacios) + texto;
        }

        private string TruncateProduct(string product, int maxLength)
        {
            if (string.IsNullOrEmpty(product)) return "";
            if (product.Length <= maxLength) return product;

            return product.Substring(0, maxLength - 3) + "...";
        }

        //private string BuildTicketContent(PrintTicketRequest request)
        //{
        //    var sb = new StringBuilder();

        //    // Configuración de anchos (más ancho, menos espacio en los bordes)
        //    const int maxProductLength = 32;     // Aumentado para ocupar más ancho
        //    const int quantityWidth = 6;
        //    const int priceWidth = 10;
        //    const int totalWidth = maxProductLength + quantityWidth + priceWidth;

        //    // Línea superior sin espacios laterales
        //    sb.AppendLine(new string('=', totalWidth));

        //    // Business Name - centrado
        //    sb.AppendLine(CentrarTexto(request.BusinessName, totalWidth));
        //    sb.AppendLine(new string('=', totalWidth));

        //    // NIT
        //    if (!string.IsNullOrEmpty(request.Nit))
        //        sb.AppendLine($"NIT: {request.Nit}");

        //    // Customer Name (si existe)
        //    if (!string.IsNullOrEmpty(request.CustomerName))
        //        sb.AppendLine($"Cliente: {request.CustomerName}");

        //    // Método de pago y Tipo de orden en la misma línea (separados)
        //    string paymentMethod = !string.IsNullOrEmpty(request.MethodPayment) ? $"Pago: {request.MethodPayment}" : "";
        //    string orderType = !string.IsNullOrEmpty(request.OrdenType) ? $"Tipo: {request.OrdenType}" : "";

        //    if (!string.IsNullOrEmpty(paymentMethod) && !string.IsNullOrEmpty(orderType))
        //        sb.AppendLine($"{paymentMethod.PadRight(25)}{orderType}");
        //    else if (!string.IsNullOrEmpty(paymentMethod))
        //        sb.AppendLine(paymentMethod);
        //    else if (!string.IsNullOrEmpty(orderType))
        //        sb.AppendLine(orderType);

        //    // Fecha y hora (con CustomerName entre medio si existe - ya lo mostramos arriba)
        //    sb.AppendLine($"Fecha: {request.Date:dd/MM/yyyy HH:mm:ss}");

        //    sb.AppendLine(new string('-', totalWidth));

        //    // Cabecera de productos (alineada a la izquierda)
        //    sb.AppendLine($"{"PRODUCTO".PadRight(maxProductLength)}{"CANT".PadRight(quantityWidth)}{"PRECIO".PadLeft(priceWidth)}");
        //    sb.AppendLine(new string('-', totalWidth));

        //    // Productos
        //    foreach (var item in request.Items)
        //    {
        //        string productName = TruncateProduct(item.Product, maxProductLength);
        //        string quantity = item.Quantity.ToString().PadRight(quantityWidth);
        //        string price = $"{item.Price:F2}".PadLeft(priceWidth);

        //        sb.AppendLine($"{productName.PadRight(maxProductLength)}{quantity}{price}");
        //    }

        //    sb.AppendLine(new string('-', totalWidth));

        //    // Total (alineado a la derecha)
        //    string totalText = $"TOTAL: {request.Total:F2}";
        //    sb.AppendLine(totalText.PadLeft(totalWidth));

        //    sb.AppendLine(new string('=', totalWidth));
        //    sb.AppendLine("");

        //    // Footer (centrado)
        //    if (!string.IsNullOrEmpty(request.Footer))
        //    {
        //        foreach (var line in request.Footer.Split('\n'))
        //        {
        //            sb.AppendLine(CentrarTexto(line.Trim(), totalWidth));
        //        }
        //    }

        //    sb.AppendLine("");
        //    sb.AppendLine(new string('=', totalWidth));
        //    sb.AppendLine("");

        //    return sb.ToString();
        //}

        //private string CentrarTexto(string texto, int anchoTotal)
        //{
        //    if (string.IsNullOrEmpty(texto)) return "";

        //    int espacios = (anchoTotal - texto.Length) / 2;
        //    if (espacios < 0) espacios = 0;

        //    return new string(' ', espacios) + texto;
        //}

        //private string TruncateProduct(string product, int maxLength)
        //{
        //    if (product.Length <= maxLength)
        //        return product;

        //    return product.Substring(0, maxLength - 3) + "...";
        //}

        //////////  FIN DE LA PRUEBAS ///////////



        //private string BuildTicketContent(PrintTicketRequest request)
        //{
        //    var sb = new StringBuilder();

        //    sb.AppendLine(request.BusinessName);
        //    if (!string.IsNullOrEmpty(request.Nit))
        //        sb.AppendLine($"NIT: {request.Nit}");
        //    sb.AppendLine("============================================");
        //    sb.AppendLine($"Fecha: {request.Date:dd/MM/yyyy HH:mm}");
        //    sb.AppendLine("============================================");
        //    sb.AppendLine("PROD".PadRight(15) + "CANT".PadRight(26) + "PRECIO");
        //    sb.AppendLine("--------------------------------------------");

        //    foreach (var item in request.Items)
        //    {
        //        sb.AppendLine($"{item.Product.PadRight(15)}{item.Quantity.ToString().PadRight(6)} {item.Price:F2}");
        //    }

        //    sb.AppendLine("============================================");
        //    sb.AppendLine($"TOTAL: {request.Total:F2}");
        //    sb.AppendLine("============================================");
        //    sb.AppendLine("");
        //    //sb.AppendLine(request.Footer);
        //    sb.AppendLine("");

        //    return sb.ToString();
        //}
    }
}

// Modelo de datos para el ticket
public class ReceiptData
{
    public string TicketNumber { get; set; }
    public DateTime Date { get; set; }
    public string CustomerName { get; set; }
    public List<ReceiptItem> Items { get; set; }
    public decimal Total { get; set; }
    public decimal Payment { get; set; }
    public decimal Change { get; set; }
}

public class ReceiptItem
{
    public int Quantity { get; set; }
    public string Description { get; set; }
    public decimal Total { get; set; }
}