using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UTM_Market.Application;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;
using UTM_Market.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// Add infrastructure services to the container.
builder.Services.AddInfrastructure(builder.Configuration);

// Add application services to the container.
builder.Services.AddApplication();

using var app = builder.Build();

await RunMainMenuAsync(app.Services);

static async Task RunMainMenuAsync(IServiceProvider services)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("""
        ========================================
        ====      UTM Market Console UX     ====
        ========================================

        [1] Show All Products
        [2] Find Product by ID
        [3] Register New Product
        
        [4] Exit
        [5] Seed Database with 250 Products

        """);
        Console.Write("Select an option: ");

        var option = Console.ReadLine();

        switch (option)
        {
            case "1":
                await ShowAllProductsAsync(services);
                break;
            case "2":
                await FindProductByIdAsync(services);
                break;
            case "3":
                await RegisterNewProductAsync(services);
                break;
            case "4":
                Console.WriteLine("\nExiting application...");
                return;
            case "5":
                await SeedDatabaseAsync(services);
                break;
            default:
                Console.WriteLine("\nInvalid option. Please try again.");
                break;
        }

        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey();
    }
}

static async Task ShowAllProductsAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Showing All Products ---\n");

    using var scope = services.CreateScope();
    var getAllProductsUseCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();
    var getProductCountUseCase = scope.ServiceProvider.GetRequiredService<IGetProductCountUseCase>();

    try
    {
        int totalCount = await getProductCountUseCase.ExecuteAsync();
        Console.WriteLine($"Diagnostic: Database contains {totalCount} products.\n");

        int displayCount = 0;
        await foreach (var product in getAllProductsUseCase.ExecuteAsync())
        {
            Console.WriteLine($"ID: {product.ProductID}, Name: {product.Name}, SKU: {product.SKU}, Price: {product.Price:C}, Stock: {product.Stock}");
            displayCount++;
        }

        Console.WriteLine($"\nSummary: Displayed {displayCount} of {totalCount} products found in the database.");

        if (displayCount == 0 && totalCount > 0)
        {
            Console.WriteLine("Warning: Products exist in the database but were not displayed. This could indicate a mapping or data retrieval issue.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while retrieving products: {ex.Message}");
    }
}

static async Task FindProductByIdAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Find Product by ID ---\n");
    Console.Write("Enter Product ID: ");
    
    if (!int.TryParse(Console.ReadLine(), out var productId))
    {
        Console.WriteLine("\nInvalid input. Please enter a valid integer ID.");
        return;
    }

    using var scope = services.CreateScope();
    var getProductByIdUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

    var product = await getProductByIdUseCase.ExecuteAsync(productId);

    if (product is null)
    {
        Console.WriteLine($"\nProduct with ID '{productId}' not found.");
    }
    else
    {
        Console.WriteLine($"\nProduct Found:");
        Console.WriteLine($"  ID:    {product.ProductID}");
        Console.WriteLine($"  Name:  {product.Name}");
        Console.WriteLine($"  SKU:   {product.SKU}");
        Console.WriteLine($"  Brand: {product.Brand ?? "N/A"}");
        Console.WriteLine($"  Price: {product.Price:C}");
        Console.WriteLine($"  Stock: {product.Stock}");
    }
}

static async Task RegisterNewProductAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Register New Product ---\n");

    try
    {
        string name = PromptForString("Name: ");
        string sku = PromptForString("SKU: ");
        decimal price = PromptForDecimal("Price: ");
        int stock = PromptForInt("Stock: ");
        string? brand = PromptForString("Brand (optional): ", allowEmpty: true);

        var input = new CreateProductInput(name, sku, price, stock, string.IsNullOrWhiteSpace(brand) ? null : brand);

        using var scope = services.CreateScope();
        var createProductUseCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();

        await createProductUseCase.ExecuteAsync(input);
        
        Console.WriteLine("\nProduct registered successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError creating product: {ex.Message}");
    }
}

static async Task SeedDatabaseAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Seeding Database with 250 Products ---");
    Console.WriteLine("This may take a moment. Please wait...");

    const int productsToCreate = 250;
    var random = new Random();
    
    string[] prefixes = ["Quantum", "Hyper", "Stellar", "Aero", "Cyber", "Eco", "Nova", "Zenith", "Chrono", "Aqua"];
    string[] electronicsNouns = ["Core", "Drive", "Link", "Pulse", "Matrix", "Node", "Byte", "Beam", "Shift", "Flow"];
    string[] clothingNouns = ["Weave", "Trek", "Shell", "Guard", "Flex", "Mode", "Fuse", "Drift", "Venture", "Hike"];
    string[] homeNouns = ["Sphere", "Cube", "Pod", "Hub", "Glow", "Mist", "Pure", "Nest", "Scent", "Bloom"];
    string[] suffixes = ["X1", "Pro", "Max", "Lite", "SE", "Ultra", "360", "Go", "Air", "Z"];
    var allNounLists = new List<string[]> { electronicsNouns, clothingNouns, homeNouns };

    var brands = new[] { "TechCorp", "Gadgetron", "Innovate Inc.", "Quantum", "UrbanWear", "HomeSmart" };
    int successCount = 0;
    int errorCount = 0;

    using var scope = services.CreateScope();
    var createProductUseCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();
    var productRepository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

    int initialCount = await productRepository.CountAllAsync();
    var existingSkus = new HashSet<string>();

    for (int i = 1; i <= productsToCreate; i++)
    {
        var productNumber = initialCount + i;
        string sku;
        // Ensure SKU is unique, though generation method makes collision unlikely
        do
        {
            sku = $"SKU-{productNumber:D6}";
            productNumber++;
        } while (existingSkus.Contains(sku));
        existingSkus.Add(sku);

        var nounList = allNounLists[random.Next(allNounLists.Count)];
        string prefix = prefixes[random.Next(prefixes.Length)];
        string noun = nounList[random.Next(nounList.Length)];
        string suffix = suffixes[random.Next(suffixes.Length)];
        string generatedName = $"{prefix} {noun} {suffix}";

        var input = new CreateProductInput(
            Name: generatedName,
            SKU: sku,
            Price: Math.Round(new decimal(random.Next(10, 999) + random.NextDouble()), 2),
            Stock: random.Next(0, 250),
            Brand: brands[random.Next(brands.Length)]
        );

        try
        {
            await createProductUseCase.ExecuteAsync(input);
            successCount++;
            if (i % 10 == 0)
            {
                Console.Write($"\rProgress: {i}/{productsToCreate} products created...");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError creating product with SKU {input.SKU}: {ex.Message}");
            errorCount++;
        }
    }

    Console.WriteLine("\n\nSeeding complete!");
    Console.WriteLine($"Successfully created: {successCount} products.");
    Console.WriteLine($"Failed to create:   {errorCount} products.");
}

// --- Input Helper Methods ---

static string PromptForString(string prompt, bool allowEmpty = false)
{
    string? input;
    do
    {
        Console.Write(prompt);
        input = Console.ReadLine();
        if (!allowEmpty && string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    } while (!allowEmpty && string.IsNullOrWhiteSpace(input));
    return input!;
}

static decimal PromptForDecimal(string prompt)
{
    decimal value;
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Currency, CultureInfo.CurrentCulture, out value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Invalid input. Please enter a valid non-negative number.");
    }
}

static int PromptForInt(string prompt)
{
    int value;
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Invalid input. Please enter a valid non-negative integer.");
    }
}
