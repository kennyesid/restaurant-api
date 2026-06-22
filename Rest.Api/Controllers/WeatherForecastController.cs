using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;

using System.IO;

using iText.Kernel.Pdf;
using iText.Signatures;

using Org.BouncyCastle.X509;
using iText.Commons.Bouncycastle.Cert;
using Org.BouncyCastle.X509;
using iText.Commons.Bouncycastle.Cert;
using iText.Commons.Bouncycastle.Crypto;
using iText.Bouncycastleconnector;
using iText.Bouncycastle.X509;

using iText.Layout.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.IO.Font;

using iText.IO.Font;
using iText.Kernel.Font;

namespace Rest.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpPost("procesar-firma-completa")]
        public IActionResult ProcesarFirma([FromBody] SolicitudFirmaDto request)
        {
            request.RutaPdf = @"C:\\Users\\YesiD\\Downloads\\FIRMA-DIGITAL\\sample-local-pdf.pdf";
            request.PasswordPlano = "valuePlano";
            // NOTA: Usamos la carpeta del servidor para que sea dinámico y funcione en cualquier máquina
            string carpetaServidor = @"C:\Users\YesiD\Downloads\FIRMA-DIGITAL";
            string rutaPdfOriginal = request.RutaPdf; // Viene del frontend (ej: "C:\...\Downloads\FIRMA-DIGITAL\documento.pdf")
            string rutaPfxGenerado = Path.Combine(carpetaServidor, "certificado_temporal.pfx");

            string idUnico = DateTime.Now.ToString("HHmmssfff");

            // Construimos la ruta con ese ID
            string nombreArchivo = $"documento_firmado_{idUnico}.pdf";
            string rutaPdfFirmado = Path.Combine(carpetaServidor, nombreArchivo);


            //string rutaPdfFirmado = Path.Combine(carpetaServidor, "documento_firmado.pdf");

            PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

            //"C:\\Users\\YesiD\\Downloads\\FIRMA-DIGITAL\\Caveat_Brush,Pinyon_Script\\Pinyon_Script\\PinyonScript-Regular.ttf"

            //string rutaFuente = @"C:\\Users\\YesiD\\Downloads\\FIRMA-DIGITAL\\Caveat_Brush,Pinyon_Script\\Pinyon_Script\\PinyonScript-Regular.ttf";
            //PdfFont font = PdfFontFactory.CreateFont(rutaFuente, PdfEncodings.WINANSI, PdfFontFactory.EmbeddingStrategy.FORCE_EMBEDDED);

            try
            {
                // =========================================================================
                // PASO 1: VALIDAR EL PDF ORIGINAL
                // =========================================================================
                if (!System.IO.File.Exists(rutaPdfOriginal))
                    return NotFound($"No se encontró el PDF en la ruta: {rutaPdfOriginal}");

                // =========================================================================
                // PASO 2: CREAR EL .PFX EN C# NATIVO (Equivalente a tus comandos PowerShell)
                // =========================================================================
                using (RSA rsa = RSA.Create(2048))
                {
                    var nombreCertificado = new X500DistinguishedName("CN=Yesid Alejandro Sacaca Carrasco, O=P.dev, C=BO");
                    var certRequest = new CertificateRequest(nombreCertificado, rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    certRequest.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));

                    // Creamos el certificado válido por 1 año
                    using (X509Certificate2 certSelfSigned = certRequest.CreateSelfSigned(DateTimeOffset.Now, DateTimeOffset.Now.AddYears(1)))
                    {
                        // Exportamos a bytes en formato PFX usando la contraseña del frontend
                        byte[] pfxBytes = certSelfSigned.Export(X509ContentType.Pfx, request.PasswordPlano);

                        // Lo guardamos en el disco del servidor
                        System.IO.File.WriteAllBytes(rutaPfxGenerado, pfxBytes);
                    }
                }

                // =========================================================================
                // PASO 3: APLICAR LA SEGURIDAD CRIPTOGRÁFICA AL PDF (iText 8)
                // =========================================================================
                //var cert2 = new X509Certificate2(rutaPfxGenerado, request.PasswordPlano, X509KeyStorageFlags.Exportable);

                // 2. Usamos el adaptador oficial de iText 8 para convertir el certificado sin tocar BouncyCastle manualmente
                var cert2 = new X509Certificate2(
                                rutaPfxGenerado,
                                request.PasswordPlano,
                                X509KeyStorageFlags.Exportable
                            );
                var bcCert = new X509CertificateParser()
                                .ReadCertificate(cert2.RawData);

                // 2. Convertimos el certificado de .NET al formato de iText 8 usando el wrapper básico
                IX509Certificate[] chain = new IX509Certificate[]
{
                                new X509CertificateBC(bcCert)
};

                using (PdfReader reader = new PdfReader(rutaPdfOriginal))
                using (FileStream os = new FileStream(rutaPdfFirmado, FileMode.Create))
                {
                    //StampingProperties properties = new StampingProperties().UseAppendMode();
                    //PdfSigner signer = new PdfSigner(reader, os, properties);
                    PdfSigner signer = new PdfSigner(
                                                reader,
                                                os,
                                                new StampingProperties()
                                            );

                    // Aspecto visual opcional en el PDF
                    //iText.Layout.Element.Image img = new iText.Layout.Element.Image(iText.IO.Image.ImageDataFactory.Create(@"C:\Users\YesiD\Downloads\FIRMA-DIGITAL\YPFBRefinacion.png"));
                    iText.IO.Image.ImageData img = iText.IO.Image.ImageDataFactory.Create(@"C:\Users\YesiD\Downloads\FIRMA-DIGITAL\YPFBRefinacion.png");
                    PdfSignatureAppearance appearance = signer.GetSignatureAppearance();
                    appearance.SetReason("Firma Automática de Sistema")
                              .SetLocation("Santa Cruz, Bolivia")
                              .SetPageNumber(1)
                              .SetPageRect(new iText.Kernel.Geom.Rectangle(36, 700, 250, 40))
                              .SetLayer2Font(font)
                              .SetLayer2FontSize(7)
                              .SetSignatureGraphic(img)
                              .SetRenderingMode(PdfSignatureAppearance.RenderingMode.GRAPHIC_AND_DESCRIPTION);

                    // 3. OBTENER LA LLAVE PRIVADA NATIVA Y FIRMAR
                    var rsaPrivateKey = cert2.GetRSAPrivateKey();

                    // Instanciamos nuestra clase auxiliar adaptada
                    iText.Signatures.IExternalSignature pks = new FirmaNativaNet(rsaPrivateKey);

                    // Estampamos el candado en el documento
                    signer.SignDetached(pks, chain, null, null, null, 0, PdfSigner.CryptoStandard.CMS);
                }

                // Tip Pro: Una vez firmado el PDF, eliminamos el .pfx temporal por seguridad
                if (System.IO.File.Exists(rutaPfxGenerado)) System.IO.File.Delete(rutaPfxGenerado);

                return Ok(new { success = true, mensaje = "¡PDF generado y firmado exitosamente!", rutaResultado = rutaPdfFirmado });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }
    }
}
public class FirmaNativaNet : IExternalSignature
{
    private readonly RSA _rsa;

    public FirmaNativaNet(RSA rsa)
    {
        _rsa = rsa;
    }

    public string GetDigestAlgorithmName()
    {
        return DigestAlgorithms.SHA256;
    }

    public string GetSignatureAlgorithmName()
    {
        return "RSA";
    }

    public ISignatureMechanismParams? GetSignatureMechanismParameters()
    {
        return null;
    }

    public byte[] Sign(byte[] message)
    {
        return _rsa.SignData(
            message,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );
    }
}
public class SolicitudFirmaDto
{
    public string RutaPdf { get; set; }        // Ruta donde está el archivo
    public string PasswordPlano { get; set; }   // Contraseña inventada
}