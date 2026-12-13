namespace Domain.Constants;

public static class BusinessRules
{
    public static class Events
    {
        public const int MinParticipants = 1;
        public const int MaxPriceDecimalPlaces = 2;
    }

    public static class Equipment
    {
        public const int MaxNameLength = 200;
        public const int MaxCategoryLength = 100;
    }

    public static class Registration
    {
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusPaid = "Paid";
        public const string PaymentStatusRefunded = "Refunded";
    }

    public static class Auth
    {
        public const int BcryptWorkFactor = 11;
        public const int AccessTokenLifetimeMinutes = 60;
        public const int RefreshTokenLifetimeDays = 30;
    }
}
