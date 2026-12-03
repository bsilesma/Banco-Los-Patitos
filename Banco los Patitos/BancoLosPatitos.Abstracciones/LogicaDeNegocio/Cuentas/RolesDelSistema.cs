namespace BancoLosPatitos.Abstracciones.LogicaDeNegocio.Cuentas
{
    // Nombres de los roles de Identity; se usan al registrar, al iniciar sesión y al autorizar.
    public static class RolesDelSistema
    {
        public const string Administrador = "Administrador";
        public const string Cajero = "Cajero";

        // Formato que espera AuthorizeAttribute.Roles: nombres separados por coma.
        public const string AdministradorOCajero = Administrador + "," + Cajero;
    }
}
