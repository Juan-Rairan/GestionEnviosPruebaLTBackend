using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public record ConfiguracionTarifaria(ParametrosTarifarios Parametros, long Version);
