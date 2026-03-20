using UniversidadPagos.Data;
using UniversidadPagos.Models;

namespace UniversidadPagos.Services
{
    public class AuthService
    {
        // ── Singleton ─────────────────────────────────────────────────
        private static AuthService? _instance;
        public static AuthService Instance => _instance ??= new AuthService();

        // ── Sesión actual ─────────────────────────────────────────────
        public Alumno? AlumnoActual { get; private set; }
        public Usuario? UsuarioActual { get; private set; }

        public bool EstaAutenticado => AlumnoActual != null;

        private AuthService() { }

        // ─────────────────────────────────────────────────────────────
        //  LOGIN
        // ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Intenta iniciar sesión con matrícula y contraseña.
        /// Devuelve el Alumno si las credenciales son válidas, null si no.
        /// </summary>
        public async Task<Alumno?> LoginAsync(string matricula, string contrasena)
        {
            var db = DatabaseContext.Instance;

            // 1. Verificar credenciales en la tabla Usuario
            var usuario = await db.ObtenerUsuarioPorCredencialesAsync(
                matricula.Trim(), contrasena);

            if (usuario == null) return null;

            // 2. Obtener el Alumno asociado a esa matrícula
            var alumno = await db.ObtenerAlumnoPorMatriculaAsync(matricula.Trim());

            if (alumno == null) return null;

            // 3. Guardar sesión en memoria
            UsuarioActual = usuario;
            AlumnoActual = alumno;

            return alumno;
        }

        // ─────────────────────────────────────────────────────────────
        //  LOGOUT
        // ─────────────────────────────────────────────────────────────
        public void Logout()
        {
            AlumnoActual = null;
            UsuarioActual = null;
        }
    }
}