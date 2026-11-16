namespace App.Repositorio
{
    builder.Services.Configure<DataUseConfig>(
    builder.Configuration.GetSection("DataUseConfig"));

builder.Services.Configure<RouterConfig>(
    builder.Configuration.GetSection("RouterConfig"));
}
