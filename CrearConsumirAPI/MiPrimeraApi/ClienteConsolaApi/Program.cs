using System;
using System.Net.Http;
using System.Net.Http.Json; // Necesario para GetFromJsonAsync, PostAsJsonAsync, etc.
using System.Threading.Tasks;
using System.Collections.Generic;

// Asegúrate de que este namespace y clase coincidan con el modelo en tu API
public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public decimal Price { get; set; }
}

class Program
{
    // Crea una única instancia de HttpClient para ser reutilizada.
    private static readonly HttpClient client = new HttpClient();

    static async Task Main(string[] args)
    {
        // IMPORTANTE: Reemplaza esta URL con la URL base de tu API en ejecución.
        // Puedes encontrarla en la ventana de la consola cuando ejecutas la API o en el perfil de lanzamiento (launchSettings.json).
        client.BaseAddress = new Uri("https://localhost:7111/"); // ¡Ajusta el puerto si es necesario!

        Console.WriteLine("Consumiendo la API de Productos...");
        Console.WriteLine("---------------------------------");

        try
        {
            // 1. Obtener todos los productos
            Console.WriteLine("\nObteniendo todos los productos...");
            List<Product>? products = await GetProductsAsync();
            PrintProducts(products);

            // 2. Crear un nuevo producto
            Console.WriteLine("\nCreando un nuevo producto...");
            var newProduct = new Product { Name = "Mouse Inalámbrico", Price = 25.99m };
            Product? createdProduct = await CreateProductAsync(newProduct);
            if (createdProduct != null)
            {
                Console.WriteLine($"Producto creado con ID: {createdProduct.Id}");
            }

            // Volver a obtener la lista para ver el nuevo producto
            products = await GetProductsAsync();
            PrintProducts(products);

            // 3. Actualizar el producto recién creado
            if (createdProduct != null)
            {
                Console.WriteLine($"\nActualizando el producto ID: {createdProduct.Id}...");
                createdProduct.Price = 29.99m; // Subimos el precio
                await UpdateProductAsync(createdProduct.Id, createdProduct);

                // Obtenemos de nuevo para verificar la actualización
                products = await GetProductsAsync();
                PrintProducts(products);
            }

            // 4. Eliminar el producto
            if (createdProduct != null)
            {
                Console.WriteLine($"\nEliminando el producto ID: {createdProduct.Id}...");
                await DeleteProductAsync(createdProduct.Id);

                // Obtenemos la lista final
                products = await GetProductsAsync();
                PrintProducts(products);
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"\n¡Error de solicitud! ¿Está la API en ejecución?");
            Console.WriteLine($"Mensaje: {e.Message}");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir.");
        Console.ReadKey();
    }

    static void PrintProducts(List<Product>? products)
    {
        if (products == null) return;

        Console.WriteLine("Lista de productos actual:");
        foreach (var product in products)
        {
            Console.WriteLine($" - ID: {product.Id}, Nombre: {product.Name}, Precio: ${product.Price}");
        }
    }

    // Obtiene todos los productos
    static async Task<List<Product>?> GetProductsAsync()
    {
        return await client.GetFromJsonAsync<List<Product>>("api/products");
    }

    // Crea un nuevo producto
    static async Task<Product?> CreateProductAsync(Product product)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("api/products", product);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>();
    }

    // Actualiza un producto existente
    static async Task UpdateProductAsync(int id, Product product)
    {
        HttpResponseMessage response = await client.PutAsJsonAsync($"api/products/{id}", product);
        response.EnsureSuccessStatusCode();
    }

    // Elimina un producto
    static async Task DeleteProductAsync(int id)
    {
        HttpResponseMessage response = await client.DeleteAsync($"api/products/{id}");
        response.EnsureSuccessStatusCode();
    }
}
