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

    public static class Data
    {
        public const string GetAll = "nobels/getall";
        public const string GetById = "nobels/getbyid";
        public const string Insert = "nobels/insert";
        public const string Update = "nobels/update";
        public const string Delete = "nobels/delete";
        public const string Search = "nobles/search";
    }
}