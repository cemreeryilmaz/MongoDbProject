namespace Travel.Web.Entities
{
    // Rezervasyon durumları: Bekliyor, Onaylandı, İptal Edildi
    public enum ReservationStatus
    {
        Pending = 0,
        Confirmed = 1,
        Cancelled = 2
    }

    // Tur yayın durumu: Aktif / Pasif / Taslak
    public enum TourStatus
    {
        Active = 0,
        Passive = 1,
        Draft = 2
    }

    public enum UserRole
    {
        Customer = 0,
        Admin = 1
    }
}
