using CRM.Backend.DTOs;
using CRM.Backend.Domain;
using CRM.Backend.Repositories;

namespace CRM.Backend.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync()
    {
        var customers = await _repository.GetAllAsync();
        return customers.Select(MapToDto);
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        return customer == null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto)
    {
        // Check if email already exists
        var existingCustomer = await _repository.GetByEmailAsync(dto.Email);
        if (existingCustomer != null)
        {
            throw new InvalidOperationException($"A customer with email '{dto.Email}' already exists.");
        }

        var customer = new Customer
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            City = dto.City,
            State = dto.State,
            Country = dto.Country
        };

        var createdCustomer = await _repository.CreateAsync(customer);
        return MapToDto(createdCustomer);
    }

    public async Task<CustomerDto?> UpdateCustomerAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
        {
            return null;
        }

        // Check if email is being changed and if the new email already exists
        if (customer.Email.ToLower() != dto.Email.ToLower())
        {
            var existingCustomer = await _repository.GetByEmailAsync(dto.Email);
            if (existingCustomer != null)
            {
                throw new InvalidOperationException($"A customer with email '{dto.Email}' already exists.");
            }
        }

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.PhoneNumber = dto.PhoneNumber;
        customer.Address = dto.Address;
        customer.City = dto.City;
        customer.State = dto.State;
        customer.Country = dto.Country;

        var updatedCustomer = await _repository.UpdateAsync(customer);
        return MapToDto(updatedCustomer);
    }

    public async Task<bool> DeleteCustomerAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    private static CustomerDto MapToDto(Customer customer)
    {
        return new CustomerDto
        {
            AccountId = customer.AccountId,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            Address = customer.Address,
            City = customer.City,
            State = customer.State,
            Country = customer.Country,
            DateCreated = customer.DateCreated
        };
    }
}

