using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.Entidades;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

public class RegistrarEnvioManejador : IRegistrarEnvio
{
    private readonly IRepositorioParametrosTarifarios _tarifas;
    private readonly IRepositorioVentas _ventas;

    public RegistrarEnvioManejador(IRepositorioParametrosTarifarios tarifas, IRepositorioVentas ventas)
    {
        _tarifas = tarifas;
        _ventas = ventas;
    }

    public async Task<VentaRegistrada> RegistrarEnvioAsync(
        RegistrarEnvioComando comando, long idUsuario, CancellationToken cancelacion)
    {
        ConfiguracionTarifaria vigente = await _tarifas.ConsultarTarifasVigentesAsync(cancelacion);
        if (comando.VersionTarifas != vigente.Version)
        {
            throw new ConflictoExcepcion("Las tarifas cambiaron. Confirme nuevamente la cotización.");
        }

        Envio envio = new Envio(
            comando.Remitente.CrearParticipante(),
            comando.Destinatario.CrearParticipante(),
            comando.Paquete.CrearPaquete(),
            vigente.Parametros);

        NumerosVenta numeros = await _ventas.RegistrarVentaAsync(envio, idUsuario, vigente.Version, cancelacion);
        return new VentaRegistrada(numeros.NumeroRemesa, numeros.NumeroFactura, envio.Paquete.Volumen, envio.Liquidacion);
    }
}
