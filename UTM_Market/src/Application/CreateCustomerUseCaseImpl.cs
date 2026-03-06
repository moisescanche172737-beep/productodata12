using System;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class CreateCustomerUseCaseImpl(ICustomerRepository customerRepository) : ICreateCustomerUseCase
{
    public async Task<Customer> ExecuteAsync(CreateCustomerInput input, CancellationToken cancellationToken = default)
    {
        // Validation: Check if email already exists
        var existingCustomer = await customerRepository.GetByEmailAsync(input.Email, cancellationToken);
        if (existingCustomer != null)
        {
            throw new InvalidOperationException($"Un cliente con el email '{input.Email}' ya existe.");
        }

        var newCustomer = new Customer
        {
            CustomerId = 0, // Will be set by DB
            FullName = input.FullName,
            Email = input.Email,
            IsActive = input.IsActive
        };
        
        return await customerRepository.AddAsync(newCustomer, cancellationToken);
    }
}
