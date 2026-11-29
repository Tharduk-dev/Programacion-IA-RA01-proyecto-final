namespace App.Models.Endpoints;

public static class ApiRoutes
{
    public static class Auth
    {
        public const string Prefix = "auth";

        public const string LoginEndpoint = "";
        public const string MeEndpoint = "me";
        public const string RegisterEndpoint = "register";
        
        // Rutas completas
        public const string Login = Prefix;
        public const string Me = $"{Prefix}/{MeEndpoint}";
        public const string Register = $"{Prefix}/{RegisterEndpoint}";
    }
    public static class HealthStatus
    {
        public const string Prefix = "health";
        public const string HealthEndpoint = "";
        public const string Health = $"{Prefix}/{HealthEndpoint}";
    }

    public static class Nobel
    {
        public const string Prefix = "nobel";
        
        public const string GetAllEndpoint = "getall";
        public const string GetByIdEndpoint = "getbyid/{id:int}";
        public const string InsertEndpoint = "insert";
        public const string UpdateEndpoint = "update/{id:int}";
        public const string DeleteEndpoint = "delete/{id:int}";
        public const string SearchEndpoint = "search";
        public const string DatabaseStatusEndpoint = "database-status";
        public const string ImportCsvEndpoint = "import-csv";
        public const string GetPagedEndpoint = "getpaged";

        // Rutas completas
        public const string GetAll = $"{Prefix}/{GetAllEndpoint}";
        public const string GetById =$"{Prefix}/{GetByIdEndpoint}";
        public const string Insert = $"{Prefix}/{InsertEndpoint}";
        public const string Update = $"{Prefix}/{UpdateEndpoint}";
        public const string Delete = $"{Prefix}/{DeleteEndpoint}";
        public const string Search = $"{Prefix}/{SearchEndpoint}";
        public const string DatabaseStatus = $"{Prefix}/{DatabaseStatusEndpoint}";
        public const string ImportCsv = $"{Prefix}/{ImportCsvEndpoint}";
        public const string GetPaged = $"{Prefix}/{GetPagedEndpoint}";
    }

    public static class Chat
    {
        public const string Prefix = "chat";

        public const string SendMessageEndpoint = "message";

        // Rutas completas
        public const string SendMessage = $"{Prefix}/{SendMessageEndpoint}";
    }
}