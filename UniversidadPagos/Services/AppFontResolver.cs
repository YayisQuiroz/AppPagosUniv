using PdfSharpCore.Fonts;

namespace UniversidadPagos.Services
{
    /// <summary>
    /// FontResolver personalizado para que PdfSharpCore funcione en Android.
    /// Lee las fuentes desde los recursos embebidos de la app.
    /// </summary>
    public class AppFontResolver : IFontResolver
    {
        public static readonly AppFontResolver Instance = new();

        private AppFontResolver() { }
        public string DefaultFontName => NombreNormal;

        // Nombres de fuente que usaremos en el PDF
        public const string NombreNormal = "OpenSans-Regular";
        public const string NombreBold = "OpenSans-Semibold";  

        public FontResolverInfo ResolveTypeface(string familyName,
            bool isBold, bool isItalic)
        {
            if (familyName.Equals(NombreNormal, StringComparison.OrdinalIgnoreCase))
            {
                return isBold
                    ? new FontResolverInfo(NombreBold)
                    : new FontResolverInfo(NombreNormal);
            }

            // Fallback
            return new FontResolverInfo(NombreNormal);
        }
        public byte[] GetFont(string faceName)
        {
            var archivo = faceName == NombreBold
                ? "OpenSans-Semibold.ttf"
                : "OpenSans-Regular.ttf";

            // Agregar "Fonts/" al path
            using var stream = FileSystem
                .OpenAppPackageFileAsync($"Fonts/{archivo}")
                .GetAwaiter().GetResult();

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }

        //private static void CopiarFuenteDesdeRecursos(
        //    string nombreArchivo, string destino)
        //{
        //    using var stream = FileSystem.OpenAppPackageFileAsync(
        //        $"Fonts/{nombreArchivo}").Result;
        //    using var fs = File.Create(destino);
        //    stream.CopyTo(fs);
        //}
    }
}
