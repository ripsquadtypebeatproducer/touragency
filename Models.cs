using System;
using System.Collections.Generic;

namespace TourAgency
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public DateTime RegistrationDate { get; set; }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }

    public class Tour
    {
        public int TourId { get; set; }
        public string TourName { get; set; }
        public string Description { get; set; }
        public int TypeId { get; set; }
        public int CountryId { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public int MaxPeople { get; set; }
        public int CurrentPeople { get; set; }
        public bool IsActive { get; set; }
        public string CountryName { get; set; }
        public string TypeName { get; set; }
        public virtual TourType TourType { get; set; }
        public virtual Country Country { get; set; }
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<TourHotel> TourHotels { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
    }

    public class TourType
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public virtual ICollection<Tour> Tours { get; set; }
    }

    public class Country
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public bool VisaRequired { get; set; }
        public virtual ICollection<Tour> Tours { get; set; }
        public virtual ICollection<City> Cities { get; set; }
    }

    public class City
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int CountryId { get; set; }
        public virtual Country Country { get; set; }
        public virtual ICollection<Hotel> Hotels { get; set; }
    }

    public class Hotel
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public int CityId { get; set; }
        public int? StarRating { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public virtual City City { get; set; }
        public virtual ICollection<TourHotel> TourHotels { get; set; }
    }

    public class TourHotel
    {
        public int TourHotelId { get; set; }
        public int TourId { get; set; }
        public int HotelId { get; set; }
        public int Nights { get; set; }
        public virtual Tour Tour { get; set; }
        public virtual Hotel Hotel { get; set; }
    }

    public class Booking
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int TourId { get; set; }
        public string TourName { get; set; }
        public string UserName { get; set; }
        public DateTime BookingDate { get; set; }
        public int PeopleCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }

    public class Review
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public int TourId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        public virtual User User { get; set; }
        public virtual Tour Tour { get; set; }
    }

    public class News
    {
        public int NewsId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime PublishDate { get; set; }
        public string Author { get; set; }
        public bool IsActive { get; set; }
    }

    public class Statistics
    {
        public int TotalUsers { get; set; }
        public int TotalTours { get; set; }
        public int ActiveBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<MonthlyRevenue> MonthlyRevenues { get; set; }
    }

    public class MonthlyRevenue
    {
        public string Month { get; set; }
        public decimal Revenue { get; set; }
    }

    public class TourSearchCriteria
    {
        public int? CountryId { get; set; }
        public int? TypeId { get; set; }
        public int? MinDuration { get; set; }
        public int? MaxDuration { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? StartDate { get; set; }
        public string SearchText { get; set; }
    }
}