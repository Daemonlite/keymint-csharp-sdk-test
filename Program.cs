using System.Text.Json.Serialization;
using Csharp_Sdk;
using Csharp_Sdk.Services;


class Program
{
    static async Task Main(string[] args)
    {
        var accessToken = "";
        var productId = "";

        if (string.IsNullOrEmpty(accessToken) || string.IsNullOrEmpty(productId))
        {
            Console.Error.WriteLine("Please set the KEYMINT_ACCESS_TOKEN and KEYMINT_PRODUCT_ID environment variables.");
            return;
        }

        var sdk = new KeyMintSDK(accessToken);

        try
        {

            // var customer = await sdk.CreateCustomer(new CreateCustomerParams
            // {
            //     Name = "John Doe",
            //     Email = "QVY4o@example.com"
            // });
            Console.WriteLine($"Created customer:");

            var listCustomersResponse = await sdk.GetAllCustomers();
            foreach (var customer in listCustomersResponse.Data)
            {
                Console.WriteLine($"Id: {customer.Id}, Name: {customer.Name}, Email: {customer.Email}");
                
            }

            var licenseResponse = await sdk.CreateKey(new CreateKeyParams
            {
                ProductId = productId,
                MaxActivations = "3", // Optional
                NewCustomer = new NewCustomer
                {
                    Name = "Jane Doe",
                    Email = "jane@example.com"
                }
            });
        }
        catch (KeyMintApiException ex)
        {
            Console.Error.WriteLine($"API Error: {ex.Message} (Code: {ex.ErrorCode})");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
    }
}