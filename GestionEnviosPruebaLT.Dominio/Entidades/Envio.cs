using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;
using GestionEnviosPruebaLT.Dominio.Servicios;

namespace GestionEnviosPruebaLT.Dominio.Entidades;

public class Envio
{
    public ParticipanteEnvio Remitente { get; }
    public ParticipanteEnvio Destinatario { get; }
    public ParticipanteEnvio TitularFactura => Remitente;
    public Paquete Paquete { get; }
    public Liquidacion Liquidacion { get; }

    public Envio(
        ParticipanteEnvio remitente,
        ParticipanteEnvio destinatario,
        Paquete paquete,
        ParametrosTarifarios parametros)
    {
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);
        ArgumentNullException.ThrowIfNull(paquete);
        ArgumentNullException.ThrowIfNull(parametros);

        Remitente = remitente;
        Destinatario = destinatario;
        Paquete = paquete;
        Liquidacion = LiquidadorEnvio.CalcularLiquidacion(paquete, parametros);
    }
}
