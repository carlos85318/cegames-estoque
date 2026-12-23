namespace CeGames.Web.Models;

// O banco guarda as datas em UTC. Esta classe converte de e para o horário da loja.
public static class HorarioDeBrasilia
{
    private static readonly TimeZoneInfo Fuso = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    public static DateTime Agora => DeUtc(DateTime.UtcNow);

    public static DateTime DeUtc(DateTime dataUtc) => TimeZoneInfo.ConvertTimeFromUtc(dataUtc, Fuso);

    public static DateTime ParaUtc(DateTime dataLocal) => TimeZoneInfo.ConvertTimeToUtc(dataLocal, Fuso);
}
