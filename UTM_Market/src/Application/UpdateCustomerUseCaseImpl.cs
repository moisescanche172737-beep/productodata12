using System;
using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class UpdateCustomerUseCaseImpl(ICustomerRepository customerRepository) : IUpdateCustomerUseCase
{
    public async Task ExecuteAsync(int customerId, UpdateCustomerInput input, CancellationToken cancellationToken = default)
    {
        // Validation: Check if customer exists
        var customerToUpdate = await customerRepository.GetByIdAsync(customerId, cancellationToken);
        if (customerToUpdate == null)
        {
            throw new InvalidOperationException($"No se encontró un cliente con el ID '{customerId}'.");
        }
        
        // Validation: if email is being updated, check it's not taken by another customer
        if (input.Email != null && input.Email != customerToUpdate.Email)
        {
            var existingCustomerWithEmail = await customerRepository.GetByEmailAsync(input.Email, cancellationToken);
            if (existingCustomerWithEmail != null && existingCustomerWithEmail.CustomerId != customerId)
            {
                throw new InvalidOperationException($"El email '{input.Email}' ya está en uso por otro cliente.");
            }
        }

        // Apply updates
        customerToUpdate.FullName = input.FullName ?? customerToUpdate.FullName;
        customerToUpdate.Email = input.Email ?? customerToUpdate.Email;
        customerToUpdate.IsActive = input.IsActive ?? customerToUpdate.IsActive;

        await customerRepository.UpdateAsync(customerToUpdate, cancellationToken);
    }
}
