using RestaurantBookingAPI.Models;

namespace RestaurantBookingAPI.IRepository
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync();

        Task<Booking?> GetByIdAsync(int id);

        Task<Booking?> GetByIdForUpdateAsync(int id);

        Task<List<Booking>> GetByCustomerIdAsync(int customerId);

        Task<List<Booking>> GetByTableAndDateAsync(
            int restaurantTableId,
            DateTime bookingDate);

        Task<bool> HasConflictAsync(
            int restaurantTableId,
            DateTime bookingDate,
            TimeSpan startTime,
            TimeSpan endTime,
            int? excludeBookingId = null);

        Task<Booking> AddAsync(Booking booking);

        Task<bool> UpdateAsync(Booking booking);

        Task<bool> CancelAsync(int id);

        Task<Booking?> CompleteAsync(int bookingId, int ownerUserId);

        Task<bool> DeleteAsync(int id);

        Task<List<OwnerRestaurantBooking>>
            GetBookingsByRestaurantOwnerAsync(
                int ownerId,
                int? restaurantId = null,
                string? status = null,
                DateTime? bookingDate = null,
                DateTime? fromDate = null,
                DateTime? toDate = null);

        Task<Booking?> GetByIdAndOwnerIdAsync(int bookingId, int ownerId);
    }
}
