using UniversidadPagos.Models;

namespace UniversidadPagos.Data
{
    /// <summary>
    /// Base de datos simulada (hardcoded).
    /// Incluye alumnos con distintos escenarios:
    ///   - Alumno normal (sin bloqueo)
    ///   - Alumno con materia en oportunidad especial (bloqueado)
    ///   - Alumno con documentos faltantes (bloqueado)
    ///   - Alumno con ambos bloqueos
    /// </summary>
    public static class SimulatedDatabase
    {
        // ─────────────────────────────────────────
        //  TIPOS DE USUARIO
        // ─────────────────────────────────────────
        public static List<TipoUsuario> TiposUsuario { get; } = new()
        {
            new() { Id = 1, Descripcion = "Alumno" },
            new() { Id = 2, Descripcion = "Administrador" },
        };

        // ─────────────────────────────────────────
        //  USUARIOS (login)
        // ─────────────────────────────────────────
        public static List<Usuario> Usuarios { get; } = new()
        {
            new() { Id = 1, TipoUsuarioId = 1, Matricula = "20230001", Correo = "garcia@itm.edu.mx",    Contrasena = "1234" },
            new() { Id = 2, TipoUsuarioId = 1, Matricula = "20230002", Correo = "lopez@itm.edu.mx",     Contrasena = "1234" },
            new() { Id = 3, TipoUsuarioId = 1, Matricula = "20230003", Correo = "martinez@itm.edu.mx",  Contrasena = "1234" },
            new() { Id = 4, TipoUsuarioId = 1, Matricula = "20230004", Correo = "rodriguez@itm.edu.mx", Contrasena = "1234" },
            new() { Id = 5, TipoUsuarioId = 2, Matricula = "ADMIN001",  Correo = "admin@itm.edu.mx",    Contrasena = "admin" },
        };

        // ─────────────────────────────────────────
        //  CARRERAS
        // ─────────────────────────────────────────
        public static List<Carrera> Carreras { get; } = new()
        {
            new() { Id = 1, Nombre = "Ingeniería en Sistemas Computacionales" },
            new() { Id = 2, Nombre = "Ingeniería Industrial" },
            new() { Id = 3, Nombre = "Ingeniería Mecatrónica" },
            new() { Id = 4, Nombre = "Ingeniería en Gestión Empresarial" },
        };

        // ─────────────────────────────────────────
        //  PERIODOS
        // ─────────────────────────────────────────
        public static List<Periodo> Periodos { get; } = new()
        {
            new() { Id = 1, Nombre = "Enero–Junio 2024",      FechaInicio = new DateTime(2024,1,15),  FechaFin = new DateTime(2024,6,30) },
            new() { Id = 2, Nombre = "Agosto–Diciembre 2024", FechaInicio = new DateTime(2024,8,12),  FechaFin = new DateTime(2024,12,20) },
            new() { Id = 3, Nombre = "Enero–Junio 2025",      FechaInicio = new DateTime(2025,1,13),  FechaFin = new DateTime(2025,6,27) },
            new() { Id = 4, Nombre = "Agosto–Diciembre 2025", FechaInicio = new DateTime(2025,8,11),  FechaFin = new DateTime(2025,12,19) },
        };

        // ─────────────────────────────────────────
        //  ALUMNOS
        //  Id 1 → sin bloqueo
        //  Id 2 → materia especial (bloqueado)
        //  Id 3 → documentos faltantes (bloqueado)
        //  Id 4 → ambos bloqueos
        // ─────────────────────────────────────────
        public static List<Alumno> Alumnos { get; } = new()
        {
            new() { Id = 1, Matricula = "20230001", Nombres = "Carlos",  Apellidos = "García Ramírez",   CarreraId = 1, Semestre = 8, PromedioGeneral = 88.5m },
            new() { Id = 2, Matricula = "20230002", Nombres = "Ana",     Apellidos = "López Torres",      CarreraId = 2, Semestre = 6, PromedioGeneral = 75.2m },
            new() { Id = 3, Matricula = "20230003", Nombres = "Miguel",  Apellidos = "Martínez Flores",   CarreraId = 3, Semestre = 4, PromedioGeneral = 82.0m },
            new() { Id = 4, Matricula = "20230004", Nombres = "Sofía",   Apellidos = "Rodríguez Vega",    CarreraId = 4, Semestre = 2, PromedioGeneral = 69.8m },
        };

        // ─────────────────────────────────────────
        //  ALUMNO–PERIODO
        // ─────────────────────────────────────────
        public static List<AlumnoPeriodo> AlumnoPeriodos { get; } = new()
        {
            new() { Id = 1, AlumnoId = 1, PeriodoId = 4, PromedioSemestral = 90.0m },
            new() { Id = 2, AlumnoId = 2, PeriodoId = 4, PromedioSemestral = 71.5m },
            new() { Id = 3, AlumnoId = 3, PeriodoId = 4, PromedioSemestral = 83.0m },
            new() { Id = 4, AlumnoId = 4, PeriodoId = 4, PromedioSemestral = 65.0m },
        };

        // ─────────────────────────────────────────
        //  BECAS
        // ─────────────────────────────────────────
        public static List<Beca> Becas { get; } = new()
        {
            new() { Id = 1, Nombre = "Excelencia Académica", Descripcion = "Promedio >= 90", Porcentaje = 50 },
            new() { Id = 2, Nombre = "Beca Socioeconómica",  Descripcion = "Apoyo económico", Porcentaje = 25 },
            new() { Id = 3, Nombre = "Beca Deportiva",       Descripcion = "Deportistas de alto rendimiento", Porcentaje = 30 },
        };

        public static List<AlumnoBeca> AlumnoBecas { get; } = new()
        {
            new() { Id = 1, AlumnoPeriodoId = 1, BecaId = 1 }, // Carlos tiene beca excelencia 50%
            new() { Id = 2, AlumnoPeriodoId = 2, BecaId = 2 }, // Ana tiene beca socioeconómica 25%
        };

        // ─────────────────────────────────────────
        //  DOCUMENTOS
        // ─────────────────────────────────────────
        public static List<Documento> Documentos { get; } = new()
        {
            new() { Id = 1, Nombre = "Acta de Nacimiento",     Obligatorio = true },
            new() { Id = 2, Nombre = "CURP",                   Obligatorio = true },
            new() { Id = 3, Nombre = "Certificado de Bachillerato", Obligatorio = true },
            new() { Id = 4, Nombre = "Comprobante de Domicilio",    Obligatorio = false },
            new() { Id = 5, Nombre = "Foto Credencial",         Obligatorio = true },
        };

        public static List<DocumentoAlumno> DocumentoAlumnos { get; } = new()
        {
            // Carlos – todos entregados
            new() { Id = 1,  AlumnoId = 1, DocumentoId = 1, Entregado = true },
            new() { Id = 2,  AlumnoId = 1, DocumentoId = 2, Entregado = true },
            new() { Id = 3,  AlumnoId = 1, DocumentoId = 3, Entregado = true },
            new() { Id = 4,  AlumnoId = 1, DocumentoId = 4, Entregado = true },
            new() { Id = 5,  AlumnoId = 1, DocumentoId = 5, Entregado = true },

            // Ana – todos entregados (bloqueada por materia especial, no por docs)
            new() { Id = 6,  AlumnoId = 2, DocumentoId = 1, Entregado = true },
            new() { Id = 7,  AlumnoId = 2, DocumentoId = 2, Entregado = true },
            new() { Id = 8,  AlumnoId = 2, DocumentoId = 3, Entregado = true },
            new() { Id = 9,  AlumnoId = 2, DocumentoId = 4, Entregado = true },
            new() { Id = 10, AlumnoId = 2, DocumentoId = 5, Entregado = true },

            // Miguel – le falta Certificado y Foto (bloqueado por documentos)
            new() { Id = 11, AlumnoId = 3, DocumentoId = 1, Entregado = true },
            new() { Id = 12, AlumnoId = 3, DocumentoId = 2, Entregado = true },
            new() { Id = 13, AlumnoId = 3, DocumentoId = 3, Entregado = false }, // FALTA
            new() { Id = 14, AlumnoId = 3, DocumentoId = 4, Entregado = true },
            new() { Id = 15, AlumnoId = 3, DocumentoId = 5, Entregado = false }, // FALTA

            // Sofía – le faltan documentos Y tiene materias especiales
            new() { Id = 16, AlumnoId = 4, DocumentoId = 1, Entregado = true },
            new() { Id = 17, AlumnoId = 4, DocumentoId = 2, Entregado = false }, // FALTA
            new() { Id = 18, AlumnoId = 4, DocumentoId = 3, Entregado = true },
            new() { Id = 19, AlumnoId = 4, DocumentoId = 4, Entregado = false }, // FALTA
            new() { Id = 20, AlumnoId = 4, DocumentoId = 5, Entregado = true },
        };

        // ─────────────────────────────────────────
        //  MATERIAS
        // ─────────────────────────────────────────
        public static List<Materia> Materias { get; } = new()
        {
            new() { Id = 1,  Nombre = "Cálculo Diferencial" },
            new() { Id = 2,  Nombre = "Fundamentos de Programación" },
            new() { Id = 3,  Nombre = "Álgebra Lineal" },
            new() { Id = 4,  Nombre = "Física General" },
            new() { Id = 5,  Nombre = "Programación Orientada a Objetos" },
            new() { Id = 6,  Nombre = "Base de Datos" },
            new() { Id = 7,  Nombre = "Redes de Computadoras" },
            new() { Id = 8,  Nombre = "Sistemas Operativos" },
            new() { Id = 9,  Nombre = "Ingeniería de Software" },
            new() { Id = 10, Nombre = "Tópicos Avanzados de Programación" },
        };

        /// <summary>
        /// Oportunidad 6 = ESPECIAL → bloquea el pago del alumno
        /// </summary>
        public static List<MateriaAlumno> MateriaAlumnos { get; } = new()
        {
            // Carlos (AlumnoPeriodoId=1) – todo bien, sin especiales
            new() { Id = 1, AlumnoPeriodoId = 1, MateriaId = 1,  Oportunidad = 1, Aprobada = true,  Calificacion = 92 },
            new() { Id = 2, AlumnoPeriodoId = 1, MateriaId = 2,  Oportunidad = 1, Aprobada = true,  Calificacion = 88 },
            new() { Id = 3, AlumnoPeriodoId = 1, MateriaId = 9,  Oportunidad = 2, Aprobada = true,  Calificacion = 85 },
            new() { Id = 4, AlumnoPeriodoId = 1, MateriaId = 10, Oportunidad = 1, Aprobada = true,  Calificacion = 95 },

            // Ana (AlumnoPeriodoId=2) – tiene Álgebra Lineal en oportunidad ESPECIAL (6)
            new() { Id = 5, AlumnoPeriodoId = 2, MateriaId = 3,  Oportunidad = 6, Aprobada = false, Calificacion = 45 }, // ← ESPECIAL
            new() { Id = 6, AlumnoPeriodoId = 2, MateriaId = 4,  Oportunidad = 2, Aprobada = true,  Calificacion = 70 },
            new() { Id = 7, AlumnoPeriodoId = 2, MateriaId = 5,  Oportunidad = 1, Aprobada = true,  Calificacion = 78 },

            // Miguel (AlumnoPeriodoId=3) – sin materias especiales, bloqueado solo por docs
            new() { Id = 8,  AlumnoPeriodoId = 3, MateriaId = 6,  Oportunidad = 1, Aprobada = true,  Calificacion = 80 },
            new() { Id = 9,  AlumnoPeriodoId = 3, MateriaId = 7,  Oportunidad = 3, Aprobada = false, Calificacion = 55 },
            new() { Id = 10, AlumnoPeriodoId = 3, MateriaId = 8,  Oportunidad = 2, Aprobada = true,  Calificacion = 76 },

            // Sofía (AlumnoPeriodoId=4) – materias especiales + docs faltantes
            new() { Id = 11, AlumnoPeriodoId = 4, MateriaId = 1,  Oportunidad = 6, Aprobada = false, Calificacion = 38 }, // ← ESPECIAL
            new() { Id = 12, AlumnoPeriodoId = 4, MateriaId = 2,  Oportunidad = 6, Aprobada = false, Calificacion = 40 }, // ← ESPECIAL
            new() { Id = 13, AlumnoPeriodoId = 4, MateriaId = 4,  Oportunidad = 1, Aprobada = true,  Calificacion = 72 },
        };

        // ─────────────────────────────────────────
        //  CONCEPTOS DE PAGO
        // ─────────────────────────────────────────
        public static List<ConceptoPago> ConceptosPago { get; } = new()
        {
            new() { Id = 1, Nombre = "Colegiatura Semestral", Descripcion = "Pago de colegiatura del semestre" },
            new() { Id = 2, Nombre = "Inscripción",           Descripcion = "Inscripción al periodo escolar" },
            new() { Id = 3, Nombre = "Adeudo Materia",        Descripcion = "Adeudo por materia reprobada" },
            new() { Id = 4, Nombre = "Servicio Social",       Descripcion = "Registro de servicio social" },
            new() { Id = 5, Nombre = "Titulación",            Descripcion = "Proceso de titulación" },
        };

        // ─────────────────────────────────────────
        //  PAGOS PENDIENTES (los que ve el alumno al hacer login)
        //  Pagado = false  → aparecen en Home
        //  Pagado = true   → historial
        // ─────────────────────────────────────────
        public static List<Pago> Pagos { get; } = new()
        {
            // ── Carlos ── sin bloqueo, puede pagar
            new() { Id = 1,  AlumnoId = 1, ConceptoPagoId = 1, ReferenciaNumerica = "REF-2025-10001", MontoBase = 5200,  DescuentoPorBeca = 2600, Total = 2600,  Fecha = new DateTime(2025,8,30),  PeriodoId = 4, ConceptoNombre = "Colegiatura Semestral", PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },
            new() { Id = 2,  AlumnoId = 1, ConceptoPagoId = 2, ReferenciaNumerica = "REF-2025-10002", MontoBase = 800,   DescuentoPorBeca = 400,  Total = 400,   Fecha = new DateTime(2025,8,15),  PeriodoId = 4, ConceptoNombre = "Inscripción",           PeriodoNombre = "Agosto–Diciembre 2025", Pagado = true  },

            // ── Ana ── bloqueada por materia especial
            new() { Id = 3,  AlumnoId = 2, ConceptoPagoId = 1, ReferenciaNumerica = "REF-2025-10003", MontoBase = 5200,  DescuentoPorBeca = 1300, Total = 3900,  Fecha = new DateTime(2025,8,30),  PeriodoId = 4, ConceptoNombre = "Colegiatura Semestral", PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },
            new() { Id = 4,  AlumnoId = 2, ConceptoPagoId = 3, ReferenciaNumerica = "REF-2025-10004", MontoBase = 1500,  DescuentoPorBeca = 0,    Total = 1500,  Fecha = new DateTime(2025,9,15),  PeriodoId = 4, ConceptoNombre = "Adeudo Materia",        PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },

            // ── Miguel ── bloqueado por documentos faltantes
            new() { Id = 5,  AlumnoId = 3, ConceptoPagoId = 1, ReferenciaNumerica = "REF-2025-10005", MontoBase = 5200,  DescuentoPorBeca = 0,    Total = 5200,  Fecha = new DateTime(2025,8,30),  PeriodoId = 4, ConceptoNombre = "Colegiatura Semestral", PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },

            // ── Sofía ── bloqueada por ambos motivos
            new() { Id = 6,  AlumnoId = 4, ConceptoPagoId = 1, ReferenciaNumerica = "REF-2025-10006", MontoBase = 5200,  DescuentoPorBeca = 0,    Total = 5200,  Fecha = new DateTime(2025,8,30),  PeriodoId = 4, ConceptoNombre = "Colegiatura Semestral", PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },
            new() { Id = 7,  AlumnoId = 4, ConceptoPagoId = 3, ReferenciaNumerica = "REF-2025-10007", MontoBase = 1500,  DescuentoPorBeca = 0,    Total = 1500,  Fecha = new DateTime(2025,10,1),  PeriodoId = 4, ConceptoNombre = "Adeudo Materia",        PeriodoNombre = "Agosto–Diciembre 2025", Pagado = false },
        };

        // ─────────────────────────────────────────
        //  TARJETAS (guardadas por el alumno)
        // ─────────────────────────────────────────
        public static List<Tarjeta> Tarjetas { get; } = new();
    }
}
