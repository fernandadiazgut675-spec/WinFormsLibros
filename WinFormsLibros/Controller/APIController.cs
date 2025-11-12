using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;
using System.Threading;
using System.Net.Http.Headers;
using WinFormsLibros.Models;

namespace WinFormsLibros.Controller
{
    internal class APIController
    {
        public class LibroApiClient
        {
            private static readonly HttpClient client = new() { Timeout = TimeSpan.FromSeconds(30) };
            private static readonly JsonSerializerOptions jsonOptions = new() { PropertyNameCaseInsensitive = true };

            // URL base de tu API
            private const string BaseUrl = "https://localhost:7140/api/Libro";

            /// <summary>
            /// Obtiene todos los libros de la API.
            /// </summary>
            public async Task<List<WinFormsLibros.Models.LibroModel>> GetLibrosAsync(CancellationToken cancellationToken = default)
            {
                try
                {
                    using var resp = await client.GetAsync(BaseUrl, cancellationToken).ConfigureAwait(false);
                    resp.EnsureSuccessStatusCode();

                    await using var stream = await resp.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                    var lista = await JsonSerializer.DeserializeAsync<List<WinFormsLibros.Models.LibroModel>>(stream, jsonOptions, cancellationToken).ConfigureAwait(false);

                    return lista ?? new();
                }
                catch
                {
                    return new();
                }
            }

            /// <summary>
            /// Agrega un nuevo libro (POST).
            /// </summary>
            public async Task<bool> AddLibroAsync(WinFormsLibros.Models.LibroModel libro, CancellationToken cancellationToken = default)
            {
                if (libro == null) return false;

                try
                {
                    var json = JsonSerializer.Serialize(libro);
                    using var content = new StringContent(json);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                    using var resp = await client.PostAsync(BaseUrl, content, cancellationToken).ConfigureAwait(false);

                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Actualiza un libro existente (PUT/{id}).
            /// </summary>
            public async Task<bool> UpdateLibroAsync(WinFormsLibros.Models.LibroModel libro, CancellationToken cancellationToken = default)
            {
                if (libro == null || libro.Identificador <= 0) return false;

                try
                {
                    var requestUrl = $"{BaseUrl}/{libro.Identificador}";
                    var json = JsonSerializer.Serialize(libro);
                    using var content = new StringContent(json);
                    content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
                    using var resp = await client.PutAsync(requestUrl, content, cancellationToken).ConfigureAwait(false);

                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }

            /// <summary>
            /// Elimina un libro por su identificador (DELETE/{id}).
            /// </summary>
            public async Task<bool> DeleteLibroAsync(int identificador, CancellationToken cancellationToken = default)
            {
                if (identificador <= 0) return false;

                try
                {
                    var requestUrl = $"{BaseUrl}/{identificador}";
                    using var resp = await client.DeleteAsync(requestUrl, cancellationToken).ConfigureAwait(false);

                    return resp.IsSuccessStatusCode;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
