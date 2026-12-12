using Server.Domain.Entities;

namespace Server.Domain.Interfaces;

public interface IHotelRepository
{
  Task<IEnumerable<Hotel>> GetAllAsync(bool asNoTracking = false);
  Task<Hotel> GetOneByIdAsync(int id, bool asNoTracking = false);
  Task<Hotel> CreateAsync(Hotel hotel);
  Task<Hotel> UpdateAsync(Hotel hotelToUpdate);
  Task<bool> DeleteAsync(int id);
}