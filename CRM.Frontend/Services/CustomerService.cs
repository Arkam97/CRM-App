using System.Net.Http.Json;
using System.Net;
using CRM.Frontend.Models;

namespace CRM.Frontend.Services;

public class CustomerService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl = "api/customers";

    public CustomerService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(List<Customer>? Customers, string? ErrorMessage)> GetAllCustomersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl);
            if (response.IsSuccessStatusCode)
            {
                var customers = await response.Content.ReadFromJsonAsync<List<Customer>>();
                return (customers ?? new List<Customer>(), null);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                return (null, $"Error: {response.StatusCode} - {errorMessage}");
            }
        }
        catch (HttpRequestException ex)
        {
            return (null, $"Network error: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, $"Unexpected error: {ex.Message}");
        }
    }

    public async Task<(Customer? Customer, string? ErrorMessage)> GetCustomerByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                var customer = await response.Content.ReadFromJsonAsync<Customer>();
                return (customer, null);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                return (null, $"Error: {response.StatusCode} - {errorMessage}");
            }
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(Customer? Customer, string? ErrorMessage)> CreateCustomerAsync(Customer customer)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(_apiBaseUrl, new
            {
                customer.FirstName,
                customer.LastName,
                customer.Email,
                customer.PhoneNumber,
                customer.Address,
                customer.City,
                customer.State,
                customer.Country
            });

            if (response.IsSuccessStatusCode)
            {
                var createdCustomer = await response.Content.ReadFromJsonAsync<Customer>();
                return (createdCustomer, null);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    return (null, "A customer with this email already exists.");
                }
                return (null, $"Error: {response.StatusCode} - {errorMessage}");
            }
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(Customer? Customer, string? ErrorMessage)> UpdateCustomerAsync(int id, Customer customer)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{_apiBaseUrl}/{id}", new
            {
                customer.FirstName,
                customer.LastName,
                customer.Email,
                customer.PhoneNumber,
                customer.Address,
                customer.City,
                customer.State,
                customer.Country
            });

            if (response.IsSuccessStatusCode)
            {
                var updatedCustomer = await response.Content.ReadFromJsonAsync<Customer>();
                return (updatedCustomer, null);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    return (null, "A customer with this email already exists.");
                }
                return (null, $"Error: {response.StatusCode} - {errorMessage}");
            }
        }
        catch (Exception ex)
        {
            return (null, $"Error: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCustomerAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{_apiBaseUrl}/{id}");
            if (response.IsSuccessStatusCode)
            {
                return (true, null);
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                return (false, $"Error: {response.StatusCode} - {errorMessage}");
            }
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }
}

