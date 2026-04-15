using System.Text.RegularExpressions;
using System.Web;
using Workshop.Api.Contracts;

namespace Workshop.Api.Services;

public static class OrderValidator
{
    // Robust Email Regex
    private static readonly Regex EmailRegex = new Regex(
        @"^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // Simple HTML Strip Regex
    private static readonly Regex HtmlRegex = new Regex("<.*?>", RegexOptions.Compiled);

    public static List<string> ValidateAndSanitize(CreateOrderRequest request)
    {
        var errors = new List<string>();

        if (request == null)
        {
            errors.Add("Request is null");
            return errors;
        }

        // Sanitization
        request.Email = Sanitize(request.Email);
        request.DiscountCode = Sanitize(request.DiscountCode);

        // Email Validation
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required");
        }
        else if (!EmailRegex.IsMatch(request.Email))
        {
            errors.Add("Invalid email format");
        }

        if (request.Items == null || !request.Items.Any())
        {
            errors.Add("At least one item is required");
        }
        else
        {
            foreach (var item in request.Items)
            {
                if (item == null) continue;

                item.Sku = Sanitize(item.Sku);

                if (string.IsNullOrWhiteSpace(item.Sku))
                {
                    errors.Add("Sku is required for all items");
                }

                if (item.Qty <= 0)
                {
                    errors.Add($"Quantity for SKU {item.Sku} must be greater than zero");
                }
                else if (item.Qty > 1_000_000)
                {
                    errors.Add($"Quantity for SKU {item.Sku} exceeds maximum limit");
                }

                if (item.Price < 0)
                {
                    errors.Add($"Price for SKU {item.Sku} cannot be negative");
                }
                else if (item.Price > 1_000_000_000m)
                {
                    errors.Add($"Price for SKU {item.Sku} exceeds maximum limit");
                }
            }
        }

        return errors;
    }

    private static string? Sanitize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;
        
        // Remove HTML tags and Trim
        var cleaned = HtmlRegex.Replace(input, string.Empty);
        return HttpUtility.HtmlEncode(cleaned.Trim());
    }
}
