// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using LeccionSaul.Context;
using LeccionSaul.Models;

Menu();

static void Menu()
{
    Console.WriteLine("Seleccione una opción:");
    Console.WriteLine("1. Agregar gato");
    Console.WriteLine("2. Listar gatos");
    
    Console.WriteLine("3. Actualizar gato");
    Console.WriteLine("4. Eliminar gato");
    Console.WriteLine("5. Buscar gato por nombre");
    Console.WriteLine("6. Salir");
    var opcion = Console.ReadLine();
    switch (opcion)
    {
        case "1":
            AgregarGato();
            break;
        case "2":
            ListarGatos();
            break;
        case "3":
            ActualizarGato();
            break;
        case "4":
            EliminarGato();
            break;
        case "5":
            Buscargatopornombre();
            break;
        case "6":
            Environment.Exit(0);
            break;
        default:
            Console.WriteLine("Opción no válida. Intente de nuevo.");
            break;
    }
    Menu();
}

static void AgregarGato()
{
    using (var context = new GatoDbContext())
    {
        Console.Write("Nombre: ");
        var nombre = Console.ReadLine();
        Console.Write("Raza: ");
        var raza = Console.ReadLine();
        Console.Write("Edad: ");
        var edad = int.Parse(Console.ReadLine());
        Console.Write("Peso: ");
        var peso = decimal.Parse(Console.ReadLine());
        Console.Write("Fecha de Nacimiento (yyyy-MM-dd): ");
        var fechaNacimiento = DateTime.Parse(Console.ReadLine());
        Console.Write("¿Está vacunado? (s/n): ");
        var estaVacunadoInput = Console.ReadLine();
        var estaVacunado = estaVacunadoInput.ToLower() == "s";
        Console.Write("Color: ");
        var color = Console.ReadLine();
        var gato = new Gatos(0, nombre, raza, edad, peso, fechaNacimiento, estaVacunado, color);
        context.Gatos.Add(gato);
        context.SaveChanges();
        Console.WriteLine("Gato agregado exitosamente.");
    }
}
static void ListarGatos()
{
    using (var context = new GatoDbContext())
    {
        var gatos = context.Gatos.ToList();
        foreach (var gato in gatos)
        {
            gato.Imprimir();
            Console.WriteLine("---------------------");
        }
        Console.ReadLine();
    }
}
static void ActualizarGato()
{
    using (var context = new GatoDbContext())
    {
        Console.Write("Ingrese el ID del gato a actualizar: ");
        var id = int.Parse(Console.ReadLine());
        var gato = context.Gatos.Find(id);
        if (gato != null)
        {
            Console.Write("Nuevo Nombre (actual: {0}): ", gato.Nombre);
            var nombre = Console.ReadLine();
            Console.Write("Nueva Raza (actual: {0}): ", gato.Raza);
            var raza = Console.ReadLine();
            Console.Write("Nueva Edad (actual: {0}): ", gato.Edad);
            var edad = int.Parse(Console.ReadLine());
            Console.Write("Nuevo Peso (actual: {0}): ", gato.Peso);
            var peso = decimal.Parse(Console.ReadLine());
            Console.Write("Nueva Fecha de Nacimiento (yyyy-MM-dd) (actual: {0}): ", gato.FechaNacimiento.ToString("yyyy-MM-dd"));
            var fechaNacimiento = DateTime.Parse(Console.ReadLine());
            Console.Write("¿Está vacunado? (s/n) (actual: {0}): ", gato.EstaVacunado ? "s" : "n");
            var estaVacunadoInput = Console.ReadLine();
            var estaVacunado = estaVacunadoInput.ToLower() == "s";
            Console.Write("Nuevo Color (actual: {0}): ", gato.Color);
            var color = Console.ReadLine();
            gato.Nombre = nombre;
            gato.Raza = raza;
            gato.Edad = edad;
            gato.Peso = peso;
            gato.FechaNacimiento = fechaNacimiento;
            gato.EstaVacunado = estaVacunado;
            gato.Color = color;
            context.SaveChanges();
            Console.WriteLine("Gato actualizado exitosamente.");
        }
        else
        {
            Console.WriteLine("Gato no encontrado.");
        }
        Console.ReadLine();
    }
}
static void Buscargatopornombre()
{
    using (var context = new GatoDbContext())
    {
        Console.Write("Ingrese el nombre del gato a buscar: ");
        var nombre = Console.ReadLine();
        var gatos = context.Gatos.Where(g => g.Nombre.Contains(nombre)).ToList();
        if (gatos.Any())
        {
            foreach (var gato in gatos)
            {
                gato.Imprimir();
                Console.WriteLine("---------------------");
            }
        }
        else
        {
            Console.WriteLine("No se encontraron gatos con ese nombre.");
        }
        Console.ReadLine();
    }
}
static void EliminarGato()
{
    using (var context = new GatoDbContext())
    {
        Console.Write("Ingrese el ID del gato a eliminar: ");
        var id = int.Parse(Console.ReadLine());
        var gato = context.Gatos.Find(id);
        if (gato != null)
        {
            context.Gatos.Remove(gato);
            context.SaveChanges();
            Console.WriteLine("Gato eliminado exitosamente.");
        }
        else
        {
            Console.WriteLine("Gato no encontrado.");
        }
        Console.ReadLine();
    }
}
 
