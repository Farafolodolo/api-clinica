using System.Text;
using System.Text.Json;

namespace ApiClinica.Services;

/// <summary>
/// Cliente HTTP para comunicarse con el microservicio de Pagos y Recetas (Componente 3).
/// Cuando el médico guarda una consulta, esta clase envía la petición al microservicio
/// para crear el pago pendiente y la receta.
/// </summary>
public class PagosServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<PagosServiceClient> _logger;

    public PagosServiceClient(HttpClient http, ILogger<PagosServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    /// <summary>
    /// Envía al microservicio la orden de crear un Pago pendiente y una Receta.
    /// </summary>
    public async Task CrearPagoYRecetaAsync(int idConsulta, decimal? monto, string? metodoPago,
        string? prescripcion, string? indicacionesExtra)
    {
        var payload = new
        {
            id_consulta = idConsulta,
            monto = monto ?? 0,
            metodo_pago = metodoPago ?? "Efectivo",
            prescripcion = prescripcion ?? "",
            indicaciones_extra = indicacionesExtra ?? ""
        };

        var json = JsonSerializer.Serialize(payload);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            var response = await _http.PostAsync("/api/consulta-completada", content);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Microservicio de pagos respondió con {StatusCode}: {Body}",
                    response.StatusCode, body);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al comunicarse con el microservicio de pagos");
        }
    }
}
