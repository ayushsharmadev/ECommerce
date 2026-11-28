using ECommerce.Application.DTOs.Address;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Interfaces
{
    public interface IUserAddressService
    {
        Task<List<UserAddressDto>>
            GetAddressesAsync(long userId);

        Task AddAddressAsync(
            long userId,
            UserAddressDto dto);

        Task SetDefaultAddressAsync(
            long userId,
            long addressId);

        Task DeleteAddressAsync(
            long userId,
            long addressId);
    }
}
