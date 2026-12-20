using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace GestionEnviosPruebaLT.Infraestructura.Seguridad;

internal class SeguridadSesion : ISeguridadSesion
{
    private readonly ConfiguracionJwt _configuracion;
    private readonly IPasswordHasher<string> _verificador;

    public SeguridadSesion(ConfiguracionJwt configuracion, IPasswordHasher<string> verificador)
    {
        _configuracion = configuracion;
        _verificador = verificador;
    }

    public bool VerificarClave(CuentaUsuario cuenta, string clave)
    {
        return _verificador.VerifyHashedPassword(cuenta.Usuario, cuenta.ClaveHash, clave)
            != PasswordVerificationResult.Failed;
    }

    public string GenerarTokenRenovacion() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(48));

    public byte[] CalcularHash(string token) => SHA256.HashData(Encoding.UTF8.GetBytes(token));

    public DateTime CalcularExpiracionSesion() => DateTime.UtcNow.AddHours(_configuracion.HorasRenovacion);

    public Acceso GenerarAcceso(SesionVigente sesion, string[] roles)
    {
        DateTime ahora = DateTime.UtcNow;
        DateTime expiracion = ahora.AddMinutes(_configuracion.MinutosAcceso);
        if (expiracion > sesion.Expiracion)
        {
            expiracion = sesion.Expiracion;
        }

        if (expiracion <= ahora)
        {
            throw new SesionInvalidaExcepcion();
        }

        List<Claim> atributos = [
            new Claim(JwtRegisteredClaimNames.Sub, sesion.IdUsuario.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, sesion.Usuario),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        ];
        atributos.AddRange(roles.Select(rol => new Claim("role", rol)));
        SymmetricSecurityKey clave = new SymmetricSecurityKey(_configuracion.ClaveFirma);
        JwtSecurityToken token = new JwtSecurityToken(_configuracion.Emisor, _configuracion.Audiencia,
            atributos, ahora, expiracion, new SigningCredentials(clave, SecurityAlgorithms.HmacSha256));

        return new Acceso(sesion.Usuario, roles, new JwtSecurityTokenHandler().WriteToken(token),
            token.ValidTo, sesion.Expiracion);
    }
}
