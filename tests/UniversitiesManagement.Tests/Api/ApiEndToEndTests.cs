using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace UniversitiesManagement.Tests.Api;

/// <summary>Pruebas HTTP: JWT, permisos por rol, CRUD y formato de errores.</summary>
public class ApiEndToEndTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly object University = new
    {
        nombre = "Universidad de Pruebas " + Guid.NewGuid().ToString("N")[..6],
        categoria = "PRIVADA",
        web = "https://www.pruebas.edu.co",
        rector = "Rectora de Pruebas",
        email = "rectoria@pruebas.edu.co",
        acceso = "INGRESO_DIRECTO",
        telefono = "6051234567",
        ciudad = "Cartagena",
        numeroCarreras = 12,
        numSedes = 1,
    };

    private async Task<HttpClient> LoginAsync(string email, string password)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, clave = password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }

    private async Task<HttpClient> MemberAsync()
    {
        var email = $"member.{Guid.NewGuid():N}@example.com";
        var register = await factory.CreateClient().PostAsJsonAsync("/api/v1/auth/register",
            new { nombre = "Miembro Prueba", email, clave = "Clave1234" });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        return await LoginAsync(email, "Clave1234");
    }

    [Fact]
    public async Task Sin_token_responde_401_con_formato_de_error()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/universities");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("UNAUTHORIZED", body.GetProperty("error").GetString());
    }

    [Fact]
    public async Task Token_alterado_responde_401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "abc.def.ghi");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/v1/universities")).StatusCode);
    }

    [Fact]
    public async Task Login_con_clave_incorrecta_responde_401()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/v1/auth/login",
            new { email = ApiFactory.AdminEmail, clave = "Incorrecta1" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admin_hace_el_crud_completo_de_universidades()
    {
        var admin = await LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        var created = await admin.PostAsJsonAsync("/api/v1/universities", University);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString();

        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync("/api/v1/universities", University)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/v1/universities/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/v1/universities/{id}", University)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/v1/universities/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/v1/universities/{id}")).StatusCode);
    }

    [Fact]
    public async Task Member_consulta_universidades_pero_no_puede_crearlas()
    {
        var member = await MemberAsync();
        Assert.Equal(HttpStatusCode.OK, (await member.GetAsync("/api/v1/universities")).StatusCode);

        var response = await member.PostAsJsonAsync("/api/v1/universities", University);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("FORBIDDEN", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("error").GetString());
    }

    [Fact]
    public async Task Member_no_lista_usuarios_ni_se_sube_a_admin()
    {
        var member = await MemberAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await member.GetAsync("/api/v1/users")).StatusCode);

        var me = await (await member.GetAsync("/api/v1/auth/me")).Content.ReadFromJsonAsync<JsonElement>();
        var id = me.GetProperty("id").GetString();
        var escalate = await member.PutAsJsonAsync($"/api/v1/users/{id}",
            new { nombre = "Miembro Prueba", email = me.GetProperty("email").GetString(), rol = "ADMIN" });
        Assert.Equal(HttpStatusCode.Forbidden, escalate.StatusCode);
    }

    [Fact]
    public async Task Respuestas_de_usuario_no_incluyen_la_clave()
    {
        var admin = await LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var json = await admin.GetStringAsync("/api/v1/users");
        Assert.DoesNotContain("clave", json);
        Assert.DoesNotContain("$2", json);
    }

    [Fact]
    public async Task Dato_invalido_responde_400_con_el_campo()
    {
        var admin = await LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var response = await admin.PostAsJsonAsync("/api/v1/universities", new
        {
            nombre = "Universidad Telefono Malo", categoria = "PUBLICA", web = "https://www.x.edu.co",
            rector = "Rector X", email = "r@x.edu.co", acceso = "ICFES", telefono = "123",
            ciudad = "Cartagena", numeroCarreras = 1, numSedes = 1,
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("telefono", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("campo").GetString());
    }

    [Fact]
    public async Task Swagger_publica_la_especificacion_con_bearer()
    {
        var json = await factory.CreateClient().GetStringAsync("/swagger/v1/swagger.json");
        Assert.Contains("/api/v1/universities", json);
        Assert.Contains("bearer", json);
    }
}
