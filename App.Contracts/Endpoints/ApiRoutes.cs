namespace App.Contracts.Endpoints;

public static class ApiRoutes
{
    public static class Auth
    {
        public const string Login = "auth";
        public const string Me = "auth/me";
    }
    public static class HealthStatus
    {
        public const string Health = "health";
    }
}