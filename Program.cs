using System;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Keymint.CsharpSdk;
using Keymint.CsharpSdk.Services;
using Microsoft.Extensions.Logging;

class Program
{
    static async Task Main(string[] args)
    {
        // Set up console logging
        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder
                .AddFilter("Microsoft", LogLevel.Warning)
                .AddFilter("System", LogLevel.Warning)
                .AddConsole();
        });

        var logger = loggerFactory.CreateLogger<KeyMintSDK>();
        
        var accessToken = Environment.GetEnvironmentVariable("KEYMINT_ACCESS_TOKEN");
        var productId = Environment.GetEnvironmentVariable("KEYMINT_PRODUCT_ID");

        logger.LogInformation("Starting KeyMint SDK test...");
        logger.LogInformation($"Using base URL: https://api.keymint.dev");
        logger.LogInformation($"Access token: {accessToken[..5]}...{accessToken[^5..]}");

        if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(productId))
        {
            logger.LogError("Please set the KEYMINT_ACCESS_TOKEN and KEYMINT_PRODUCT_ID environment variables.");
            return;
        }

        var sdk = new KeyMintSDK(accessToken, logger: logger);

        // --- SDK test using new result-based API ---
        logger.LogInformation("\n=== Testing Customer Creation ===");
        var createCustomer = await sdk.CreateCustomer(new CreateCustomerParams
        {
            Name = "Jane Doe",
            Email = $"jane{Guid.NewGuid():N}@example.com"
        });
        if (!createCustomer.IsSuccess)
        {
            logger.LogError($"Customer creation failed: {createCustomer.Error?.Message}");
            return;
        }
        logger.LogInformation("Customer created successfully");
        var customerId = createCustomer.Data!.Data.Id;
        logger.LogInformation($"Customer ID: {customerId}");

        // 2. Get all customers
        logger.LogInformation("\n=== Testing Get All Customers ===");
        var allCustomers = await sdk.GetAllCustomers();
        if (!allCustomers.IsSuccess)
        {
            logger.LogError($"Get all customers failed: {allCustomers.Error?.Message}");
            return;
        }
        logger.LogInformation($"Total customers: {allCustomers.Data!.Data.Count}");

        // 3. Get customer by ID
        logger.LogInformation("\n=== Testing Get Customer ===");
        var customerById = await sdk.GetCustomerById(new GetCustomerByIdParams { CustomerId = customerId });
        if (!customerById.IsSuccess)
        {
            logger.LogError($"Get customer by ID failed: {customerById.Error?.Message}");
            return;
        }
        logger.LogInformation($"Fetched customer by ID: {customerById.Data!.Data[0].Name}");

        // 4. Update customer
        logger.LogInformation("\n=== Testing Update Customer ===");
        var updatedCustomer = await sdk.UpdateCustomer(new UpdateCustomerParams
        {
            CustomerId = customerId,
            Name = "Jane Doe Updated",
            Email = $"updated{Guid.NewGuid():N}@example.com",
            Active = true
        });
        if (!updatedCustomer.IsSuccess)
        {
            logger.LogError($"Update customer failed: {updatedCustomer.Error?.Message}");
            return;
        }
        logger.LogInformation($"Updated customer: {updatedCustomer.Data?.Data?.Name}");

        // 5. Toggle customer status (disable)
        logger.LogInformation("\n=== Testing Toggle Customer Status ===");
        var toggled = await sdk.ToggleCustomerStatus(new ToggleCustomerStatusParams { CustomerId = customerId });
        if (!toggled.IsSuccess)
        {
            logger.LogError($"Toggle customer status failed: {toggled.Error?.Message}");
            return;
        }
        logger.LogInformation($"Toggled customer status: {toggled.Data?.Message}");

        // 6. Create a key for the customer
        logger.LogInformation("\n=== Testing Create Key ===");
        var createKey = await sdk.CreateKey(new CreateKeyParams
        {
            ProductId = productId,
            MaxActivations = "3",
            CustomerId = customerId
        });
        if (!createKey.IsSuccess)
        {
            logger.LogError($"Create key failed: {createKey.Error?.Message}");
            return;
        }
        var licenseKey = createKey.Data!.Key;
        logger.LogInformation($"Created license key: {licenseKey}");

        // 7. Get key
        logger.LogInformation("\n=== Testing Get Key ===");
        var getKey = await sdk.GetKey(new GetKeyParams { ProductId = productId, LicenseKey = licenseKey });
        if (!getKey.IsSuccess)
        {
            logger.LogError($"Get key failed: {getKey.Error?.Message}");
            return;
        }
        logger.LogInformation($"Fetched key: {getKey.Data!.Data.License.Key}");

        // 8. Activate key
        logger.LogInformation("\n=== Testing Activate Key ===");
        var activate = await sdk.ActivateKey(new ActivateKeyParams
        {
            ProductId = productId,
            LicenseKey = licenseKey,
            HostId = Guid.NewGuid().ToString()
        });
        if (!activate.IsSuccess)
        {
            logger.LogError($"Activate key failed: {activate.Error?.Message} (Code: {activate.Error?.Code}, Status: {activate.Error?.Status})");
        }
        else
        {
            logger.LogInformation($"Activated key: {activate.Data!.Message}");
        }

        // 9. Deactivate key
        logger.LogInformation("\n=== Testing Deactivate Key ===");
        var deactivate = await sdk.DeactivateKey(new DeactivateKeyParams
        {
            ProductId = productId,
            LicenseKey = licenseKey
        });
        if (!deactivate.IsSuccess)
        {
            logger.LogError($"Deactivate key failed: {deactivate.Error?.Message}");
            return;
        }
        logger.LogInformation($"Deactivated key: {deactivate.Data!.Message}");

        // 10. Block key
        logger.LogInformation("\n=== Testing Block Key ===");
        var block = await sdk.BlockKey(new BlockKeyParams { ProductId = productId, LicenseKey = licenseKey });
        if (!block.IsSuccess)
        {
            logger.LogError($"Block key failed: {block.Error?.Message}");
            return;
        }
        logger.LogInformation($"Blocked key: {block.Data!.Message}");

        // 11. Unblock key
        logger.LogInformation("\n=== Testing Unblock Key ===");
        var unblock = await sdk.UnblockKey(new UnblockKeyParams { ProductId = productId, LicenseKey = licenseKey });
        if (!unblock.IsSuccess)
        {
            logger.LogError($"Unblock key failed: {unblock.Error?.Message}");
            return;
        }
        logger.LogInformation($"Unblocked key: {unblock.Data!.Message}");

        // 12. Get customer with keys
        logger.LogInformation("\n=== Testing Get Customer With Keys ===");
        var customerWithKeys = await sdk.GetCustomerWithKeys(new GetCustomerWithKeysParams { CustomerId = customerId });
        if (!customerWithKeys.IsSuccess)
        {
            logger.LogError($"Get customer with keys failed: {customerWithKeys.Error?.Message}");
            return;
        }
        logger.LogInformation($"Customer with keys: {(customerWithKeys.Data?.Data?.Count ?? 0)}");

        // 13. Delete customer
        logger.LogInformation("\n=== Testing Delete Customer ===");
        var delete = await sdk.DeleteCustomer(new DeleteCustomerParams { CustomerId = customerId });
        if (!delete.IsSuccess)
        {
            logger.LogError($"Delete customer failed: {delete.Error?.Message}");
            return;
        }
        logger.LogInformation($"Deleted customer: {delete.Data!.Status}");
    }
}