using SQLite;
using UniversidadPagos.Models;

namespace UniversidadPagos.Data
{
    public class DatabaseContext
    {
        // ── Singleton ─────────────────────────────────────────────────
        private static DatabaseContext? _instance;
        public static DatabaseContext Instance => _instance ??= new DatabaseContext();

        private readonly SQLiteAsyncConnection _db;

        private DatabaseContext()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "universidad.db");
            _db = new SQLiteAsyncConnection(dbPath);
        }

        // ─────────────────────────────────────────────────────────────
        //  INICIALIZACIÓN
        // ─────────────────────────────────────────────────────────────
        public async Task InicializarAsync()
        {
            await _db.CreateTableAsync<TipoUsuario>();
            await _db.CreateTableAsync<Usuario>();
            await _db.CreateTableAsync<Carrera>();
            await _db.CreateTableAsync<Periodo>();
            await _db.CreateTableAsync<Alumno>();
            await _db.CreateTableAsync<AlumnoPeriodo>();
            await _db.CreateTableAsync<Beca>();
            await _db.CreateTableAsync<AlumnoBeca>();
            await _db.CreateTableAsync<Documento>();
            await _db.CreateTableAsync<DocumentoAlumno>();
            await _db.CreateTableAsync<Materia>();
            await _db.CreateTableAsync<MateriaAlumno>();
            await _db.CreateTableAsync<ConceptoPago>();
            await _db.CreateTableAsync<Pago>();
            await _db.CreateTableAsync<Tarjeta>();

            await SembrarDatosAsync();
        }

        // ─────────────────────────────────────────────────────────────
        //  CRUD GENÉRICO
        // ─────────────────────────────────────────────────────────────
        public Task<List<T>> ObtenerTodosAsync<T>() where T : EntidadBase, new()
            => _db.Table<T>().Where(x => x.Activo).ToListAsync();

        public Task<T?> ObtenerPorIdAsync<T>(int id) where T : EntidadBase, new()
            => _db.Table<T>().Where(x => x.Id == id && x.Activo).FirstOrDefaultAsync();

        public async Task<int> InsertarAsync<T>(T entidad) where T : EntidadBase
        {
            await _db.InsertAsync(entidad);
            return entidad.Id;
        }

        public Task<int> ActualizarAsync<T>(T entidad) where T : EntidadBase
            => _db.UpdateAsync(entidad);

        public async Task<int> DesactivarAsync<T>(int id, int usuarioId) where T : EntidadBase, new()
        {
            var entidad = await ObtenerPorIdAsync<T>(id);
            if (entidad == null) return 0;
            entidad.Desactivar(usuarioId);
            return await _db.UpdateAsync(entidad);
        }

        // ─────────────────────────────────────────────────────────────
        //  CONSULTAS ESPECÍFICAS
        // ─────────────────────────────────────────────────────────────
        public Task<Usuario?> ObtenerUsuarioPorCredencialesAsync(string matricula, string contrasena)
            => _db.Table<Usuario>()
                  .Where(u => u.Matricula == matricula
                           && u.Contrasena == contrasena
                           && u.Activo)
                  .FirstOrDefaultAsync();

        public Task<Alumno?> ObtenerAlumnoPorMatriculaAsync(string matricula)
            => _db.Table<Alumno>()
                  .Where(a => a.Matricula == matricula && a.Activo)
                  .FirstOrDefaultAsync();

        public Task<List<Pago>> ObtenerPagosPendientesAsync(int alumnoId)
            => _db.Table<Pago>()
                  .Where(p => p.AlumnoId == alumnoId && !p.Pagado && p.Activo)
                  .ToListAsync();

        public Task<List<AlumnoPeriodo>> ObtenerPeriodosDeAlumnoAsync(int alumnoId)
            => _db.Table<AlumnoPeriodo>()
                  .Where(ap => ap.AlumnoId == alumnoId && ap.Activo)
                  .ToListAsync();

        public Task<List<MateriaAlumno>> ObtenerMateriasDeAlumnoPeriodoAsync(int alumnoPeriodoId)
            => _db.Table<MateriaAlumno>()
                  .Where(ma => ma.AlumnoPeriodoId == alumnoPeriodoId && ma.Activo)
                  .ToListAsync();

        public Task<List<DocumentoAlumno>> ObtenerDocumentosDeAlumnoAsync(int alumnoId)
            => _db.Table<DocumentoAlumno>()
                  .Where(da => da.AlumnoId == alumnoId && da.Activo)
                  .ToListAsync();

        public Task<List<Documento>> ObtenerDocumentosObligatoriosAsync()
            => _db.Table<Documento>()
                  .Where(d => d.Obligatorio && d.Activo)
                  .ToListAsync();

        public Task<AlumnoBeca?> ObtenerBecaDeAlumnoPeriodoAsync(int alumnoPeriodoId)
            => _db.Table<AlumnoBeca>()
                  .Where(ab => ab.AlumnoPeriodoId == alumnoPeriodoId && ab.Activo)
                  .FirstOrDefaultAsync();

        // ─────────────────────────────────────────────────────────────
        //  SEEDING — leer IDs reales después de cada inserción
        // ─────────────────────────────────────────────────────────────
        private async Task SembrarDatosAsync()
        {
            if (await _db.Table<Alumno>().CountAsync() > 0) return;

            // ── Tipos de usuario ──────────────────────────────────────
            var tipoAlumno = new TipoUsuario("Alumno",        usuarioCreador: 1);
            var tipoAdmin  = new TipoUsuario("Administrador", usuarioCreador: 1);
            await _db.InsertAsync(tipoAlumno);
            await _db.InsertAsync(tipoAdmin);

            // ── Carreras ──────────────────────────────────────────────
            var carrISC  = new Carrera("Ingeniería en Sistemas Computacionales", usuarioCreador: 1);
            var carrIND  = new Carrera("Ingeniería Industrial",                  usuarioCreador: 1);
            var carrMEC  = new Carrera("Ingeniería Mecatrónica",                 usuarioCreador: 1);
            var carrGES  = new Carrera("Ingeniería en Gestión Empresarial",      usuarioCreador: 1);
            await _db.InsertAsync(carrISC);
            await _db.InsertAsync(carrIND);
            await _db.InsertAsync(carrMEC);
            await _db.InsertAsync(carrGES);

            // ── Periodos ──────────────────────────────────────────────
            var per1 = new Periodo("Enero–Junio 2024",      new DateTime(2024,1,15),  new DateTime(2024,6,30),  usuarioCreador: 1);
            var per2 = new Periodo("Agosto–Diciembre 2024", new DateTime(2024,8,12),  new DateTime(2024,12,20), usuarioCreador: 1);
            var per3 = new Periodo("Enero–Junio 2025",      new DateTime(2025,1,13),  new DateTime(2025,6,27),  usuarioCreador: 1);
            var per4 = new Periodo("Agosto–Diciembre 2025", new DateTime(2025,8,11),  new DateTime(2025,12,19), usuarioCreador: 1);
            await _db.InsertAsync(per1);
            await _db.InsertAsync(per2);
            await _db.InsertAsync(per3);
            await _db.InsertAsync(per4);

            // ── Alumnos ───────────────────────────────────────────────
            var aCarlos = new Alumno("20230001", "Carlos", "García Ramírez",  carrISC.Id, semestre: 8, usuarioCreador: 1);
            var aAna    = new Alumno("20230002", "Ana",    "López Torres",     carrIND.Id, semestre: 6, usuarioCreador: 1);
            var aMiguel = new Alumno("20230003", "Miguel", "Martínez Flores",  carrMEC.Id, semestre: 4, usuarioCreador: 1);
            var aSofia  = new Alumno("20230004", "Sofía",  "Rodríguez Vega",   carrGES.Id, semestre: 2, usuarioCreador: 1);
            await _db.InsertAsync(aCarlos);
            await _db.InsertAsync(aAna);
            await _db.InsertAsync(aMiguel);
            await _db.InsertAsync(aSofia);

            // ── Usuarios ──────────────────────────────────────────────
            await _db.InsertAsync(new Usuario(tipoAlumno.Id, "garcia@itm.edu.mx",    "20230001", "1234",  usuarioCreador: 1));
            await _db.InsertAsync(new Usuario(tipoAlumno.Id, "lopez@itm.edu.mx",     "20230002", "1234",  usuarioCreador: 1));
            await _db.InsertAsync(new Usuario(tipoAlumno.Id, "martinez@itm.edu.mx",  "20230003", "1234",  usuarioCreador: 1));
            await _db.InsertAsync(new Usuario(tipoAlumno.Id, "rodriguez@itm.edu.mx", "20230004", "1234",  usuarioCreador: 1));
            await _db.InsertAsync(new Usuario(tipoAdmin.Id,  "admin@itm.edu.mx",     "ADMIN001", "admin", usuarioCreador: 1));

            // ── AlumnoPeriodos ────────────────────────────────────────
            var apCarlos = new AlumnoPeriodo(aCarlos.Id, per4.Id, usuarioCreador: 1);
            var apAna    = new AlumnoPeriodo(aAna.Id,    per4.Id, usuarioCreador: 1);
            var apMiguel = new AlumnoPeriodo(aMiguel.Id, per4.Id, usuarioCreador: 1);
            var apSofia  = new AlumnoPeriodo(aSofia.Id,  per4.Id, usuarioCreador: 1);
            await _db.InsertAsync(apCarlos);
            await _db.InsertAsync(apAna);
            await _db.InsertAsync(apMiguel);
            await _db.InsertAsync(apSofia);

            // ── Becas ─────────────────────────────────────────────────
            var becaExc  = new Beca("Excelencia Académica", "Promedio >= 90",               porcentaje: 50, usuarioCreador: 1);
            var becaSoc  = new Beca("Beca Socioeconómica",  "Apoyo económico",              porcentaje: 25, usuarioCreador: 1);
            var becaDep  = new Beca("Beca Deportiva",       "Deportistas alto rendimiento", porcentaje: 30, usuarioCreador: 1);
            await _db.InsertAsync(becaExc);
            await _db.InsertAsync(becaSoc);
            await _db.InsertAsync(becaDep);

            await _db.InsertAsync(new AlumnoBeca(apCarlos.Id, becaExc.Id, usuarioCreador: 1));
            await _db.InsertAsync(new AlumnoBeca(apAna.Id,    becaSoc.Id, usuarioCreador: 1));

            // ── Documentos ────────────────────────────────────────────
            var docActa  = new Documento("Acta de Nacimiento",          obligatorio: true,  usuarioCreador: 1);
            var docCURP  = new Documento("CURP",                        obligatorio: true,  usuarioCreador: 1);
            var docCert  = new Documento("Certificado de Bachillerato", obligatorio: true,  usuarioCreador: 1);
            var docComp  = new Documento("Comprobante de Domicilio",    obligatorio: false, usuarioCreador: 1);
            var docFoto  = new Documento("Foto Credencial",             obligatorio: true,  usuarioCreador: 1);
            await _db.InsertAsync(docActa);
            await _db.InsertAsync(docCURP);
            await _db.InsertAsync(docCert);
            await _db.InsertAsync(docComp);
            await _db.InsertAsync(docFoto);

            // Carlos — todos entregados
            await _db.InsertAsync(new DocumentoAlumno(aCarlos.Id, docActa.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aCarlos.Id, docCURP.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aCarlos.Id, docCert.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aCarlos.Id, docComp.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aCarlos.Id, docFoto.Id, usuarioCreador: 1) { Entregado = true });
            // Ana — todos entregados
            await _db.InsertAsync(new DocumentoAlumno(aAna.Id, docActa.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aAna.Id, docCURP.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aAna.Id, docCert.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aAna.Id, docComp.Id, usuarioCreador: 1) { Entregado = true });
            await _db.InsertAsync(new DocumentoAlumno(aAna.Id, docFoto.Id, usuarioCreador: 1) { Entregado = true });
            // Miguel — falta Certificado y Foto
            await _db.InsertAsync(new DocumentoAlumno(aMiguel.Id, docActa.Id, usuarioCreador: 1) { Entregado = true  });
            await _db.InsertAsync(new DocumentoAlumno(aMiguel.Id, docCURP.Id, usuarioCreador: 1) { Entregado = true  });
            await _db.InsertAsync(new DocumentoAlumno(aMiguel.Id, docCert.Id, usuarioCreador: 1) { Entregado = false });
            await _db.InsertAsync(new DocumentoAlumno(aMiguel.Id, docComp.Id, usuarioCreador: 1) { Entregado = true  });
            await _db.InsertAsync(new DocumentoAlumno(aMiguel.Id, docFoto.Id, usuarioCreador: 1) { Entregado = false });
            // Sofía — falta CURP y Comprobante
            await _db.InsertAsync(new DocumentoAlumno(aSofia.Id, docActa.Id, usuarioCreador: 1) { Entregado = true  });
            await _db.InsertAsync(new DocumentoAlumno(aSofia.Id, docCURP.Id, usuarioCreador: 1) { Entregado = false });
            await _db.InsertAsync(new DocumentoAlumno(aSofia.Id, docCert.Id, usuarioCreador: 1) { Entregado = true  });
            await _db.InsertAsync(new DocumentoAlumno(aSofia.Id, docComp.Id, usuarioCreador: 1) { Entregado = false });
            await _db.InsertAsync(new DocumentoAlumno(aSofia.Id, docFoto.Id, usuarioCreador: 1) { Entregado = true  });

            // ── Materias ──────────────────────────────────────────────
            var mCalc  = new Materia("Cálculo Diferencial",               "", usuarioCreador: 1);
            var mFund  = new Materia("Fundamentos de Programación",       "", usuarioCreador: 1);
            var mAlg   = new Materia("Álgebra Lineal",                    "", usuarioCreador: 1);
            var mFis   = new Materia("Física General",                    "", usuarioCreador: 1);
            var mPOO   = new Materia("Programación Orientada a Objetos",  "", usuarioCreador: 1);
            var mBD    = new Materia("Base de Datos",                     "", usuarioCreador: 1);
            var mRedes = new Materia("Redes de Computadoras",             "", usuarioCreador: 1);
            var mSO    = new Materia("Sistemas Operativos",               "", usuarioCreador: 1);
            var mIS    = new Materia("Ingeniería de Software",            "", usuarioCreador: 1);
            var mTop   = new Materia("Tópicos Avanzados de Programación", "", usuarioCreador: 1);
            await _db.InsertAsync(mCalc);
            await _db.InsertAsync(mFund);
            await _db.InsertAsync(mAlg);
            await _db.InsertAsync(mFis);
            await _db.InsertAsync(mPOO);
            await _db.InsertAsync(mBD);
            await _db.InsertAsync(mRedes);
            await _db.InsertAsync(mSO);
            await _db.InsertAsync(mIS);
            await _db.InsertAsync(mTop);

            // Carlos — sin especiales
            await _db.InsertAsync(new MateriaAlumno(apCarlos.Id, mCalc.Id, usuarioCreador: 1) { Oportunidad = 1, Aprobada = true,  Calificacion = 92 });
            await _db.InsertAsync(new MateriaAlumno(apCarlos.Id, mFund.Id, usuarioCreador: 1) { Oportunidad = 1, Aprobada = true,  Calificacion = 88 });
            await _db.InsertAsync(new MateriaAlumno(apCarlos.Id, mIS.Id,   usuarioCreador: 1) { Oportunidad = 2, Aprobada = true,  Calificacion = 85 });
            // Ana — Álgebra en oportunidad 6 (ESPECIAL)
            await _db.InsertAsync(new MateriaAlumno(apAna.Id, mAlg.Id, usuarioCreador: 1) { Oportunidad = 6, Aprobada = false, Calificacion = 45 });
            await _db.InsertAsync(new MateriaAlumno(apAna.Id, mFis.Id, usuarioCreador: 1) { Oportunidad = 2, Aprobada = true,  Calificacion = 70 });
            // Miguel — sin especiales
            await _db.InsertAsync(new MateriaAlumno(apMiguel.Id, mBD.Id,    usuarioCreador: 1) { Oportunidad = 1, Aprobada = true,  Calificacion = 80 });
            await _db.InsertAsync(new MateriaAlumno(apMiguel.Id, mRedes.Id, usuarioCreador: 1) { Oportunidad = 3, Aprobada = false, Calificacion = 55 });
            // Sofía — dos materias en oportunidad 6
            await _db.InsertAsync(new MateriaAlumno(apSofia.Id, mCalc.Id, usuarioCreador: 1) { Oportunidad = 6, Aprobada = false, Calificacion = 38 });
            await _db.InsertAsync(new MateriaAlumno(apSofia.Id, mFund.Id, usuarioCreador: 1) { Oportunidad = 6, Aprobada = false, Calificacion = 40 });

            // ── Conceptos de pago ─────────────────────────────────────
            var cColegiatura = new ConceptoPago("Colegiatura Semestral", "Pago de colegiatura del semestre", usuarioCreador: 1);
            var cInscripcion = new ConceptoPago("Inscripción",           "Inscripción al periodo escolar",    usuarioCreador: 1);
            var cAdeudo      = new ConceptoPago("Adeudo Materia",        "Adeudo por materia reprobada",      usuarioCreador: 1);
            await _db.InsertAsync(cColegiatura);
            await _db.InsertAsync(cInscripcion);
            await _db.InsertAsync(cAdeudo);

            // ── Pagos ─────────────────────────────────────────────────
            await _db.InsertAsync(new Pago(aCarlos.Id, cColegiatura.Id, per4.Id, montoBase: 5200, descuentoPorBeca: 2600, new DateTime(2025,8,30),  usuarioCreador: 1));
            await _db.InsertAsync(new Pago(aAna.Id,    cColegiatura.Id, per4.Id, montoBase: 5200, descuentoPorBeca: 1300, new DateTime(2025,8,30),  usuarioCreador: 1));
            await _db.InsertAsync(new Pago(aAna.Id,    cAdeudo.Id,      per4.Id, montoBase: 1500, descuentoPorBeca: 0,    new DateTime(2025,9,15),  usuarioCreador: 1));
            await _db.InsertAsync(new Pago(aMiguel.Id, cColegiatura.Id, per4.Id, montoBase: 5200, descuentoPorBeca: 0,    new DateTime(2025,8,30),  usuarioCreador: 1));
            await _db.InsertAsync(new Pago(aSofia.Id,  cColegiatura.Id, per4.Id, montoBase: 5200, descuentoPorBeca: 0,    new DateTime(2025,8,30),  usuarioCreador: 1));
            await _db.InsertAsync(new Pago(aSofia.Id,  cAdeudo.Id,      per4.Id, montoBase: 1500, descuentoPorBeca: 0,    new DateTime(2025,10,1),  usuarioCreador: 1));
        }
    }
}
