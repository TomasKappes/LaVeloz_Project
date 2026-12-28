using LaVeloz.Application.Clientes;
using LaVeloz.Domain.Enums;
using LaVeloz.Infrastructure.Repositories;
using LaVeloz.Tests.Infrastructure;

namespace LaVeloz.Tests.Application;

[Collection("Postgres")]
public class ClientesYRodadosTests : IntegrationTestBase
{
    private readonly ClienteService _clientes;
    private readonly RodadoService _rodados;

    public ClientesYRodadosTests(PostgresTestFixture fixture) : base(fixture)
    {
        _clientes = new ClienteService(new ClienteRepository(fixture.Factory));
        _rodados = new RodadoService(new RodadoRepository(fixture.Factory), new ClienteRepository(fixture.Factory));
    }

    [Fact]
    public async Task Cliente_sin_dni_se_puede_crear_y_no_colisiona_con_otro_sin_dni()
    {
        var primero = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Ana Rodriguez",
            Telefono = "3493 41-2345"
        });
        var segundo = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Pablo Gomez",
            Telefono = "3493 43-9087"
        });

        Assert.True(primero.Exito);
        Assert.True(segundo.Exito);
        var cliente = await _clientes.ObtenerAsync(primero.Valor);
        Assert.Null(cliente!.Dni);
    }

    [Fact]
    public async Task Cliente_no_permite_dni_duplicado_ni_email_invalido()
    {
        var creado = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Ana Rodriguez",
            Dni = "32.456.789",
            Telefono = "3493 41-2345"
        });
        Assert.True(creado.Exito);

        var duplicado = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Otra Persona",
            Dni = "32.456.789",
            Telefono = "3493 11-1111"
        });
        Assert.False(duplicado.Exito);
        Assert.Contains("DNI", duplicado.Error);

        var emailInvalido = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Sin Email",
            Telefono = "3493 22-2222",
            Email = "no-es-un-email"
        });
        Assert.False(emailInvalido.Exito);
        Assert.Contains("correo", emailInvalido.Error);
    }

    [Fact]
    public async Task Dni_se_normaliza_y_evita_duplicados_por_formato()
    {
        var creado = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Ana Rodriguez",
            Dni = " 32.456.789 ",
            Telefono = "3493 41-2345"
        });
        Assert.True(creado.Exito);

        var cliente = await _clientes.ObtenerAsync(creado.Valor);
        Assert.Equal("32456789", cliente!.Dni);

        var duplicado = await _clientes.CrearAsync(new GuardarClienteRequest
        {
            Nombre = "Otra Persona",
            Dni = "32456789",
            Telefono = "3493 11-1111"
        });
        Assert.False(duplicado.Exito);

        var encontrados = await _clientes.BuscarAsync("32.456.789");
        Assert.Single(encontrados);
    }

    [Fact]
    public async Task Clientes_se_pagina_con_total_y_tamano_controlado()
    {
        await Fixture.CrearClienteAsync("Cliente A", "30000001");
        await Fixture.CrearClienteAsync("Cliente B", "30000002");
        await Fixture.CrearClienteAsync("Cliente C", "30000003");

        var pagina1 = await _clientes.BuscarPaginaAsync(null, pagina: 1, tamanoPagina: 2);
        var pagina2 = await _clientes.BuscarPaginaAsync(null, pagina: 2, tamanoPagina: 2);

        Assert.Equal(3, pagina1.Total);
        Assert.Equal(2, pagina1.TotalPaginas);
        Assert.Equal(2, pagina1.Items.Count);
        Assert.Single(pagina2.Items);
    }

    [Fact]
    public async Task Cliente_se_puede_actualizar_y_buscar_por_nombre()
    {
        var cliente = await Fixture.CrearClienteAsync("Rodriguez, Ana", "32.456.789", "3493 41-2345");

        var resultado = await _clientes.ActualizarAsync(cliente.Id, new GuardarClienteRequest
        {
            Nombre = "Rodriguez, Ana Maria",
            Dni = "32.456.789",
            Telefono = "3493 41-9999",
            Localidad = "Sunchales"
        });

        Assert.True(resultado.Exito);
        var encontrados = await _clientes.BuscarAsync("ana maria");
        var actualizado = Assert.Single(encontrados);
        Assert.Equal("3493 41-9999", actualizado.Telefono);
        Assert.Equal("Sunchales", actualizado.Localidad);
    }

    [Fact]
    public async Task Rodado_no_permite_numero_de_cuadro_duplicado_para_el_mismo_cliente()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var request = new GuardarRodadoRequest
        {
            Marca = "Venzo",
            Modelo = "Raptor R29",
            NumeroCuadro = "VZ29-77812"
        };

        var primero = await _rodados.CrearAsync(cliente.Id, request);
        var duplicado = await _rodados.CrearAsync(cliente.Id, request);

        Assert.True(primero.Exito);
        Assert.False(duplicado.Exito);
        Assert.Contains("numero de cuadro", duplicado.Error);
    }

    [Fact]
    public async Task Rodado_puede_actualizar_sus_datos()
    {
        var cliente = await Fixture.CrearClienteAsync();
        var creado = await _rodados.CrearAsync(cliente.Id, new GuardarRodadoRequest
        {
            Marca = "Olmo",
            Modelo = "Safari R26"
        });

        var resultado = await _rodados.ActualizarAsync(creado.Valor, new GuardarRodadoRequest
        {
            Marca = "Olmo",
            Modelo = "Safari R27",
            Tipo = "MTB",
            Color = "Rojo"
        });

        Assert.True(resultado.Exito);
        var rodado = await _rodados.ObtenerAsync(creado.Valor);
        Assert.Equal("Safari R27", rodado!.Modelo);
        Assert.Equal("MTB", rodado.Tipo);
    }
}
