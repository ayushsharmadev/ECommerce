using ECommerce.Application.DTOs.Address;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services;

public class UserAddressService
    : IUserAddressService
{
    private readonly ApplicationDbContext _context;

    public UserAddressService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserAddressDto>>
        GetAddressesAsync(long userId)
    {
        return await _context.UserAddresses
            .Where(x =>
                x.UserId == userId)
            .Select(x => new UserAddressDto
            {
                Id = x.Id,
                AddressType = x.AddressType,
                FullName = x.FullName,
                PhoneNumber = x.PhoneNumber,
                AddressLine1 = x.AddressLine1,
                AddressLine2 = x.AddressLine2,
                City = x.City,
                State = x.State,
                Country = x.Country,
                PostalCode = x.PostalCode,
                IsDefault = x.IsDefault
            })
            .ToListAsync();
    }

    public async Task AddAddressAsync(
    long userId,
    UserAddressDto dto)
    {
        if (dto.IsDefault)
        {
            var existingDefaults =
                await _context.UserAddresses
                    .Where(x =>
                        x.UserId == userId)
                    .ToListAsync();

            foreach (var address in existingDefaults)
            {
                address.IsDefault = false;
            }
        }

        var entity = new UserAddress
        {
            UserId = userId,
            AddressType = dto.AddressType,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            AddressLine1 = dto.AddressLine1,
            AddressLine2 = dto.AddressLine2,
            City = dto.City,
            State = dto.State,
            Country = dto.Country,
            PostalCode = dto.PostalCode,
            IsDefault = dto.IsDefault,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Add(entity);

        await _context.SaveChangesAsync();
    }

    public async Task SetDefaultAddressAsync(
    long userId,
    long addressId)
    {
        var addresses =
            await _context.UserAddresses
                .Where(x => x.UserId == userId)
                .ToListAsync();

        foreach (var address in addresses)
        {
            address.IsDefault =
                address.Id == addressId;
        }

        await _context.SaveChangesAsync();
    }
    public async Task DeleteAddressAsync(
    long userId,
    long addressId)
    {
        var address =
            await _context.UserAddresses
                .FirstOrDefaultAsync(x =>
                    x.Id == addressId &&
                    x.UserId == userId);

        if (address == null)
            return;

        _context.Remove(address);

        await _context.SaveChangesAsync();
    }

}