# UniversidadPagos – MAUI App
## Instituto Superior Tecnológico de Monclova

---

## 📂 Estructura de archivos

```
UniversidadPagos/
├── Models/
│   └── Models.cs               ← Todas las entidades del diagrama E-R
├── Data/
│   └── SimulatedDatabase.cs    ← Datos hardcodeados (4 alumnos de prueba)
├── Services/
│   ├── AuthService.cs          ← Login / sesión actual
│   └── PagoService.cs          ← Lógica de bloqueo + pagos
├── Views/
│   ├── LoginPage.xaml/.cs      ← Pantalla 1: Login
│   ├── HomePage.xaml/.cs       ← Pantalla 2: Home (pagos + adeudos)
│   ├── DetallePagoPage.xaml/.cs← Pantalla 3: Detalle + método de pago
│   ├── PagoTarjetaPage.xaml/.cs← Pantalla 4: Formulario de tarjeta
│   └── ComprobantePage.xaml/.cs← Pantalla 5: Comprobante de éxito
└── App.xaml.cs                 ← Configuración de navegación
```

---

## 🔑 Cuentas de prueba

| Matrícula   | Contraseña | Escenario                          |
|-------------|------------|------------------------------------|
| `20230001`  | `1234`     | ✅ Sin bloqueo — puede pagar       |
| `20230002`  | `1234`     | 🔴 Álgebra en oportunidad 6 (especial) |
| `20230003`  | `1234`     | 🔴 Documentos obligatorios faltantes   |
| `20230004`  | `1234`     | 🔴 Ambos bloqueos activos          |

---

## ⚙️ Reglas de bloqueo

El método `PagoService.ObtenerBloqueo(alumnoId)` evalúa **dos condiciones**:

### 1. Materia en oportunidad especial
```csharp
// MateriaAlumno.Oportunidad >= 6 && !Aprobada
// → bloquea TODOS los pagos del alumno
```

### 2. Documentos obligatorios faltantes
```csharp
// Documento.Obligatorio == true
// && DocumentoAlumno.Entregado == false (o no existe registro)
// → bloquea TODOS los pagos del alumno
```

Si **cualquiera** de las dos condiciones se cumple, el botón "Pagar" muestra
un `DisplayAlert` con el motivo detallado y **no navega** al formulario.

---

## 🚀 Cómo integrar a tu proyecto existente

1. **Copia las carpetas** `Models/`, `Data/`, `Services/`, `Views/` a tu proyecto MAUI.
2. **Ajusta el namespace** en todos los archivos: reemplaza `UniversidadPagos` por
   el namespace de tu proyecto (`Find & Replace` en Visual Studio).
3. **Registra la página inicial** en `App.xaml.cs`:
   ```csharp
   MainPage = new NavigationPage(new LoginPage());
   ```
4. En tu archivo `.csproj` asegúrate de incluir los recursos de imagen si usas íconos locales.

---

## 📄 Generar PDF del comprobante (producción)

El método `OnDescargarClicked` en `ComprobantePage.xaml.cs` actualmente guarda
un `.txt`. Para generar un **PDF real**, instala uno de estos paquetes:

```xml
<!-- Opción A: PdfSharpMigraDoc (gratis, .NET) -->
<PackageReference Include="PdfSharpCore" Version="1.3.65" />

<!-- Opción B: iTextSharp (popular, requiere licencia comercial si es de pago) -->
<PackageReference Include="itext7" Version="8.*" />

<!-- Opción C: Syncfusion (tiene versión community gratis) -->
<PackageReference Include="Syncfusion.Maui.PDF" Version="*" />
```

Reemplaza el bloque `try/catch` con la llamada al generador de tu elección.

---

## 🗄️ Conectar a SQL Server real

Cuando tengas el backend listo, reemplaza `SimulatedDatabase` por llamadas HTTP:

```csharp
// En PagoService.cs:
// var pagos = await httpClient.GetFromJsonAsync<List<Pago>>($"api/pagos/{alumnoId}");
```

Puedes crear un `ApiService.cs` con `HttpClient` apuntando a tu API REST,
manteniendo exactamente la misma firma de métodos públicos para que las
pantallas no cambien.

---

## 📱 Plataformas soportadas

- ✅ Android
- ✅ iOS
- ✅ Windows (WinUI)
- ✅ macOS (Mac Catalyst)
