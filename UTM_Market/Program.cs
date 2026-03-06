using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UTM_Market.Application;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;
using UTM_Market.Infrastructure;

// --- Application Setup ---
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
using var app = builder.Build();

// --- Main Execution ---
await RunMainMenuAsync(app.Services);


// =================================================================================
//                            MAIN MENU ORCHESTRATION
// =================================================================================
static async Task RunMainMenuAsync(IServiceProvider services)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("""
        ========================================
        ====      UTM Market Console UX     ====
        ========================================

        [1] Manage Products
        [2] Manage Customers
        [3] Manage Sales
        
        [9] Seed Database with 250 Products
        [0] Exit
        """);
        Console.Write("Select an option: ");

        var option = Console.ReadLine();

        switch (option)
        {
            case "1": await HandleProductMenuAsync(services); break;
            case "2": await HandleCustomerMenuAsync(services); break;
            case "3": await HandleSalesMenuAsync(services); break;
            case "9": await SeedDatabaseAsync(services); break;
            case "0": Console.WriteLine("\nExiting application..."); return;
            default: Console.WriteLine("\nInvalid option. Please try again."); PressAnyKeyToContinue(); break;
        }
    }
}


// =================================================================================
//                            SALES MANAGEMENT
// =================================================================================
static async Task HandleSalesMenuAsync(IServiceProvider services)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("""
        ----------------------------------------
        ----         Sales Management       ----
        ----------------------------------------

        [1] Show All Sales
        [2] Find Sale by ID
        [3] Register New Sale
        [4] Update Sale Status
        
        [0] Back to Main Menu
        """);
        Console.Write("Select an option: ");
        var option = Console.ReadLine();

        switch (option)
        {
            case "1": await ShowAllSalesAsync(services); break;
            case "2": await FindSaleByIdAsync(services); break;
            case "3": await RegisterNewSaleAsync(services); break;
            case "4": await UpdateSaleStatusAsync(services); break;
            case "0": return;
            default: Console.WriteLine("\nInvalid option."); break;
        }
        PressAnyKeyToContinue();
    }
}

static async Task ShowAllSalesAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Showing All Sales ---\n");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetAllSalesUseCase>();
    try
    {
        int count = 0;
        await foreach (var sale in useCase.ExecuteAsync())
        {
            Console.WriteLine($"ID: {sale.SaleID}, Folio: {sale.Folio}, Date: {sale.SaleDate}, Status: {sale.Status}, Items: {sale.TotalItems}, Total: {sale.TotalSale:C}");
            count++;
        }
        Console.WriteLine($"\nDisplayed {count} sales.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}

static async Task FindSaleByIdAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Find Sale by ID ---");
    int id = PromptForInt("Enter Sale ID: ");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetSaleByIdUseCase>();
    try
    {
        var sale = await useCase.ExecuteAsync(id);
        if (sale is null)
        {
            Console.WriteLine($"\nSale with ID '{id}' not found.");
        }
        else
        {
            Console.WriteLine($"\nSale Found:");
            Console.WriteLine($"  ID: {sale.SaleID}, Folio: {sale.Folio}, Date: {sale.SaleDate}, Status: {sale.Status}");
            Console.WriteLine("  Details:");
            foreach (var detail in sale.SaleDetails) 
            {
                // CORRECTED: Access ProductID via detail.Product.ProductID
                Console.WriteLine($"    - ProductID: {detail.Product.ProductID}, Qty: {detail.Quantity}, Unit Price: {detail.UnitPrice:C}, Total: {detail.TotalDetail:C}");
            }
            Console.WriteLine($"  Total Items: {sale.TotalItems}");
            Console.WriteLine($"  Total Sale: {sale.TotalSale:C}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}

static async Task RegisterNewSaleAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Register New Sale ---");
    using var scope = services.CreateScope();
    var getProductUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();

    try
    {
        var saleItems = new List<SaleItemInput>(); 
        while (true)
        {
            int productId = PromptForInt("Enter Product ID to add (or 0 to finish): ");
            if (productId == 0)
            {
                if (saleItems.Count == 0)
                {
                    Console.WriteLine("Cannot create a sale with no products. Aborting.");
                    return;
                }
                break;
            }

            var product = await getProductUseCase.ExecuteAsync(productId);
            if (product is null)
            {
                Console.WriteLine($"Product with ID {productId} not found. Please try again.");
                continue;
            }
            
            Console.WriteLine($"Selected Product: {product.Name} (Stock: {product.Stock})");
            int quantity = PromptForInt("Enter quantity: ");

            if (quantity <= 0)
            {
                 Console.WriteLine("Quantity must be positive.");
                 continue;
            }
            if(quantity > product.Stock)
            {
                Console.WriteLine($"Insufficient stock. Only {product.Stock} available.");
                continue;
            }

            saleItems.Add(new SaleItemInput(productId, quantity)); 
            Console.WriteLine("Product added to sale.");
        }

        var input = new CreateSaleInput(saleItems); 
        var createSaleUseCase = scope.ServiceProvider.GetRequiredService<ICreateSaleUseCase>();
        var createdSale = await createSaleUseCase.ExecuteAsync(input);

        Console.WriteLine($"\nSale registered successfully! Folio: {createdSale.Folio}, Total: {createdSale.TotalSale:C}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError creating sale: {ex.Message}");
    }
}

static async Task UpdateSaleStatusAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Update Sale Status ---");
    int id = PromptForInt("Enter Sale ID: ");
    
    Console.WriteLine("Select new status: [1] Completed, [2] Cancelled");
    var option = Console.ReadLine();
    SaleStatus newStatus;
    switch(option)
    {
        case "1": newStatus = SaleStatus.Completed; break;
        case "2": newStatus = SaleStatus.Cancelled; break;
        default: Console.WriteLine("Invalid status option."); return;
    }
    
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IUpdateSaleStatusUseCase>();
    try
    {
        await useCase.ExecuteAsync(id, newStatus);
        Console.WriteLine("\nSale status updated successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError updating status: {ex.Message}");
    }
}


// =================================================================================
//                            CUSTOMER MANAGEMENT (existing code)
// =================================================================================
static async Task HandleCustomerMenuAsync(IServiceProvider services)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("""
        ----------------------------------------
        ----       Customer Management      ----
        ----------------------------------------

        [1] Show All Customers
        [2] Find Customer by ID
        [3] Find Customer by Email
        [4] Register New Customer
        [5] Update Customer
        [6] Update Customer Status
        
        [0] Back to Main Menu
        """);
        Console.Write("Select an option: ");
        var option = Console.ReadLine();

        switch (option)
        {
            case "1": await ShowAllCustomersAsync(services); break;
            case "2": await FindCustomerByIdAsync(services); break;
            case "3": await FindCustomerByEmailAsync(services); break;
            case "4": await RegisterNewCustomerAsync(services); break;
            case "5": await UpdateCustomerAsync(services); break;
            case "6": await UpdateCustomerStatusAsync(services); break;
            case "0": return;
            default: Console.WriteLine("\nInvalid option."); break;
        }
        PressAnyKeyToContinue();
    }
}

static async Task ShowAllCustomersAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Showing All Customers ---\n");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetAllCustomersUseCase>();
    try
    {
        int count = 0;
        await foreach (var customer in useCase.ExecuteAsync())
        {
            Console.WriteLine($"ID: {customer.CustomerId}, Name: {customer.FullName}, Email: {customer.Email}, Active: {customer.IsActive}");
            count++;
        }
        Console.WriteLine($"\nDisplayed {count} customers.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}

static async Task FindCustomerByIdAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Find Customer by ID ---");
    int id = PromptForInt("Enter Customer ID: ");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetCustomerByIdUseCase>();
    var customer = await useCase.ExecuteAsync(id);
    if (customer is null)
    {
        Console.WriteLine($"\nCustomer with ID '{id}' not found.");
    }
    else
    {
        Console.WriteLine($"\nCustomer Found: ID: {customer.CustomerId}, Name: {customer.FullName}, Email: {customer.Email}, Active: {customer.IsActive}");
    }
}

static async Task FindCustomerByEmailAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Find Customer by Email ---");
    string email = PromptForString("Enter Customer Email: ");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetCustomerByEmailUseCase>();
    var customer = await useCase.ExecuteAsync(email);
    if (customer is null)
    {
        Console.WriteLine($"\nCustomer with email '{email}' not found.");
    }
    else
    {
        Console.WriteLine($"\nCustomer Found: ID: {customer.CustomerId}, Name: {customer.FullName}, Email: {customer.Email}, Active: {customer.IsActive}");
    }
}

static async Task RegisterNewCustomerAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Register New Customer ---");
    try
    {
        var input = new CreateCustomerInput
        {
            FullName = PromptForString("Full Name: "),
            Email = PromptForString("Email: ")
        };
        using var scope = services.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ICreateCustomerUseCase>();
        var createdCustomer = await useCase.ExecuteAsync(input);
        Console.WriteLine($"\nCustomer registered successfully! New ID: {createdCustomer.CustomerId}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError creating customer: {ex.Message}");
    }
}

static async Task UpdateCustomerAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Update Customer ---");
    int id = PromptForInt("Enter ID of customer to update: ");
    using var scope = services.CreateScope();
    var getUseCase = scope.ServiceProvider.GetRequiredService<IGetCustomerByIdUseCase>();
    var customer = await getUseCase.ExecuteAsync(id);

    if (customer is null)
    {
        Console.WriteLine($"\nCustomer with ID '{id}' not found.");
        return;
    }

    Console.WriteLine($"\nUpdating '{customer.FullName}'. Press Enter to keep current value.");
    try
    {
        var input = new UpdateCustomerInput
        {
            FullName = PromptForString($"Full Name ({customer.FullName}): ", allowEmpty: true),
            Email = PromptForString($"Email ({customer.Email}): ", allowEmpty: true)
        };

        // Only include non-empty values in the update
        var updateDto = new UpdateCustomerInput
        {
             FullName = string.IsNullOrWhiteSpace(input.FullName) ? null : input.FullName,
             Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email
        };

        var updateUseCase = scope.ServiceProvider.GetRequiredService<IUpdateCustomerUseCase>();
        await updateUseCase.ExecuteAsync(id, updateDto);
        Console.WriteLine("\nCustomer updated successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError updating customer: {ex.Message}");
    }
}

static async Task UpdateCustomerStatusAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Update Customer Status ---");
    int id = PromptForInt("Enter Customer ID: ");
    bool newStatus = PromptForBool("Set status to Active? (y/n): ");
    
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IUpdateCustomerStatusUseCase>();
    try
    {
        await useCase.ExecuteAsync(id, newStatus);
        Console.WriteLine("\nCustomer status updated successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError updating status: {ex.Message}");
    }
}


// =================================================================================
//                            PRODUCT MANAGEMENT (existing code)
// =================================================================================
static async Task HandleProductMenuAsync(IServiceProvider services)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine("""
        ----------------------------------------
        ----       Product Management       ----
        ----------------------------------------

        [1] Show All Products
        [2] Find Product by ID
        [3] Register New Product
        
        [0] Back to Main Menu
        """);
        Console.Write("Select an option: ");
        var option = Console.ReadLine();

        switch (option)
        {
            case "1": await ShowAllProductsAsync(services); break;
            case "2": await FindProductByIdAsync(services); break;
            case "3": await RegisterNewProductAsync(services); break;
            case "0": return;
            default: Console.WriteLine("\nInvalid option."); break;
        }
        PressAnyKeyToContinue();
    }
}

static async Task ShowAllProductsAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Showing All Products ---\n");
    using var scope = services.CreateScope();
    var getAllProductsUseCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();
    try
    {
        await foreach (var product in getAllProductsUseCase.ExecuteAsync())
        {
            Console.WriteLine($"ID: {product.ProductID}, Name: {product.Name}, Price: {product.Price:C}, Stock: {product.Stock}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
}

static async Task FindProductByIdAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Find Product by ID ---");
    int id = PromptForInt("Enter Product ID: ");
    using var scope = services.CreateScope();
    var useCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();
    var product = await useCase.ExecuteAsync(id);
    if (product is null)
    {
        Console.WriteLine($"\nProduct with ID '{id}' not found.");
    }
    else
    {
        Console.WriteLine($"\nProduct Found: ID: {product.ProductID}, Name: {product.Name}, Price: {product.Price:C}");
    }
}

static async Task RegisterNewProductAsync(IServiceProvider services)
{
    Console.WriteLine("\n--- Register New Product ---");
    try
    {
        var input = new CreateProductInput(
            Name: PromptForString("Name: "),
            SKU: PromptForString("SKU: "),
            Price: PromptForDecimal("Price: "),
            Stock: PromptForInt("Stock: "),
            Brand: PromptForString("Brand (optional): ", allowEmpty: true)
        );
        using var scope = services.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();
        await useCase.ExecuteAsync(input);
        Console.WriteLine("\nProduct registered successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError creating product: {ex.Message}");
    }
}


// =================================================================================
//                            DATABASE SEEDING (existing code)
// =================================================================================
static async Task SeedDatabaseAsync(IServiceProvider services)
{
    Console.Clear();
    Console.WriteLine("--- Seeding Database with 250 Products ---");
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
    
    for (int i = 1; i <= productsToCreate; i++)
    {
        string sku = $"SKU-{(initialCount + i):D6}";
        var nounList = allNounLists[random.Next(allNounLists.Count)];
        string generatedName = $"{prefixes[random.Next(prefixes.Length)]} {nounList[random.Next(nounList.Length)]} {suffixes[random.Next(suffixes.Length)]}";

        var input = new CreateProductInput(generatedName, sku, Math.Round(new decimal(random.Next(10, 999) + random.NextDouble()), 2), random.Next(0, 250), brands[random.Next(brands.Length)]);

        try
        {
            await createProductUseCase.ExecuteAsync(input);
            successCount++;
        }
        catch (Exception) { errorCount++; }
    }
    Console.WriteLine($"\nSeeding complete! Success: {successCount}, Failed: {errorCount}.");
}


// =================================================================================
//                            INPUT HELPER METHODS (existing + new)
// =================================================================================
static void PressAnyKeyToContinue()
{
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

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
    return input ?? "";
}

static decimal PromptForDecimal(string prompt)
{
    decimal value;
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0) return value;
        Console.WriteLine("Invalid input. Please enter a valid non-negative number.");
    }
}

static int PromptForInt(string prompt)
{
    int value;
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out value) && value >= 0) return value;
        Console.WriteLine("Invalid input. Please enter a valid non-negative integer.");
    }
}

static bool PromptForBool(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.ToLower();
        if (input == "y" || input == "yes") return true;
        if (input == "n" || input == "no") return false;
        Console.WriteLine("Invalid input. Please enter 'y' for yes or 'n' for no.");
    }
}
