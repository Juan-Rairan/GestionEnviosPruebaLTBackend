using System.Security.Cryptography;
using System.Text;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Aplicacion;

public class GestorSesionesPruebas
{
    private readonly SesionesEnMemoria _sesiones = new SesionesEnMemoria();
    private readonly GestorSesiones _gestor;
    private readonly IniciarSesionComando _credenciales = new IniciarSesionComando("usuarioPrueba", "clavePrueba");

    public GestorSesionesPruebas()
    {
        _gestor = new GestorSesiones(_sesiones, new SeguridadDePrueba());
    }

    [Theory]
    [InlineData("inexistente", "clavePrueba")]
    [InlineData("usuarioPrueba", "incorrecta")]
    public async Task IniciarSesion_ConCredencialesInvalidas_DebeRechazarSinCrearSesion(string usuario, string clave)
    {
        IniciarSesionComando solicitud = new IniciarSesionComando(usuario, clave);

        await Assert.ThrowsAsync<CredencialesInvalidasExcepcion>(() =>
            _gestor.IniciarSesionAsync(solicitud, CancellationToken.None));

        Assert.Null(_sesiones.HashRegistrado);
    }

    [Fact]
    public async Task IniciarSesion_ConUsuarioValido_DebeGuardarElHashYDevolverLosRoles()
    {
        Sesion sesion = await _gestor.IniciarSesionAsync(_credenciales, CancellationToken.None);

        Assert.Equal(_credenciales.Usuario, sesion.Acceso.Usuario);
        Assert.Equal("Operador", Assert.Single(sesion.Acceso.Roles));
        Assert.Equal(SHA256.HashData(Encoding.UTF8.GetBytes(sesion.TokenRenovacion)), _sesiones.HashRegistrado);
        Assert.Equal(sesion.ExpiracionRenovacion, sesion.Acceso.ExpiracionSesion);
    }

    [Fact]
    public async Task RenovarSesion_ConCambioDeRol_DebeActualizarPermisosSinExtenderLaSesion()
    {
        Sesion inicial = await _gestor.IniciarSesionAsync(_credenciales, CancellationToken.None);
        _sesiones.Rol = "Coordinador";

        Sesion? renovada = await _gestor.RenovarSesionAsync(inicial.TokenRenovacion, CancellationToken.None);

        Assert.NotNull(renovada);
        Assert.Equal("Coordinador", Assert.Single(renovada.Acceso.Roles));
        Assert.NotEqual(inicial.TokenRenovacion, renovada.TokenRenovacion);
        Assert.Equal(inicial.ExpiracionRenovacion, renovada.ExpiracionRenovacion);
        Assert.Null(await _gestor.RenovarSesionAsync(inicial.TokenRenovacion, CancellationToken.None));
    }

    [Fact]
    public async Task RenovarSesion_ConSesionVencida_NoDebeEmitirAcceso()
    {
        Sesion inicial = await _gestor.IniciarSesionAsync(_credenciales, CancellationToken.None);
        _sesiones.Expiracion = DateTime.UnixEpoch;

        Sesion? resultado = await _gestor.RenovarSesionAsync(inicial.TokenRenovacion, CancellationToken.None);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task CerrarSesion_ConSesionActiva_DebeImpedirLaRenovacion()
    {
        Sesion sesion = await _gestor.IniciarSesionAsync(_credenciales, CancellationToken.None);

        await _gestor.CerrarSesionAsync(sesion.TokenRenovacion, CancellationToken.None);

        Assert.Null(await _gestor.RenovarSesionAsync(sesion.TokenRenovacion, CancellationToken.None));
    }

    private class SesionesEnMemoria : IRepositorioSesiones
    {
        private readonly CuentaUsuario _cuenta = new CuentaUsuario(1, "usuarioPrueba", "hashPrueba");
        public byte[]? HashRegistrado { get; private set; }
        public string Rol { get; set; } = "Operador";
        public DateTime Expiracion { get; set; }

        public Task<CuentaUsuario?> ConsultarUsuarioAsync(string usuario, CancellationToken cancelacion)
            => Task.FromResult(usuario == _cuenta.Usuario ? _cuenta : null);

        public Task<string[]> ConsultarRolesAsync(long idUsuario, CancellationToken cancelacion)
            => Task.FromResult<string[]>(idUsuario == _cuenta.IdUsuario ? [Rol] : []);

        public Task RegistrarSesionAsync(long idUsuario, byte[] hash, DateTime expiracion, CancellationToken cancelacion)
        {
            Assert.Equal(_cuenta.IdUsuario, idUsuario);
            HashRegistrado = hash;
            Expiracion = expiracion;
            return Task.CompletedTask;
        }

        public Task<SesionVigente?> RotarTokenAsync(byte[] anterior, byte[] nuevo, CancellationToken cancelacion)
        {
            if (HashRegistrado is null || !HashRegistrado.SequenceEqual(anterior))
            {
                return Task.FromResult<SesionVigente?>(null);
            }

            HashRegistrado = nuevo;
            return Task.FromResult<SesionVigente?>(new SesionVigente(_cuenta.IdUsuario, _cuenta.Usuario, Expiracion));
        }

        public Task CerrarSesionAsync(byte[] hash, CancellationToken cancelacion)
        {
            if (HashRegistrado?.SequenceEqual(hash) == true)
            {
                HashRegistrado = null;
            }
            return Task.CompletedTask;
        }
    }

    private class SeguridadDePrueba : ISeguridadSesion
    {
        private int _consecutivo;

        public bool VerificarClave(CuentaUsuario cuenta, string clave) => clave == "clavePrueba";
        public string GenerarTokenRenovacion() => $"renovacion-{++_consecutivo}";
        public byte[] CalcularHash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));
        public DateTime CalcularExpiracionSesion() => DateTime.UtcNow.AddHours(8);

        public Acceso GenerarAcceso(SesionVigente sesion, string[] roles)
            => new Acceso(sesion.Usuario, roles, "accesoPrueba", DateTime.UtcNow.AddMinutes(15), sesion.Expiracion);
    }
}
