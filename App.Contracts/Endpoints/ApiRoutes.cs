namespace App.Contracts.Endpoints;

public static class ApiRoutes
{
    public static class Auth
    {
        public const string Login = "";
        public const string Me = "me";
    }
    public static class HealthStatus
    {
        public const string Health = "health";
    }

    public static class Nobel
    {
        public const string GetAll = "getall";
        public const string GetById = "getbyid";
        public const string Insert = "insert";
        public const string Update = "update";
        public const string Delete = "delete";
        public const string Search = "search";
    }
}