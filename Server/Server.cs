using System.Text.Json;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Locales;

namespace Suantou.CustomServerUI;

public sealed class MapText
{
    public Dictionary<string,string> DisplayName { get; set; } = new();
    public Dictionary<string,string> Description { get; set; } = new();
}
public sealed class Settings
{
    public bool Enabled { get; set; } = true;
    public Dictionary<string,MapText> MapOverrides { get; set; } = new();
}

[Injectable(TypePriority = OnLoadOrder.PostLoad + 95000)]
public sealed class Server(ISptLogger<Server> log, LocationTable locations, LocaleService locales, LocaleTable table) : IOnLoad
{
    const string Prefix = "[CustomServerUI] ";
    static readonly HashSet<string> Allowed = new("bigmap factory4_day factory4_night factory_event icebreaker interchange laboratory laboratory_dark laboratory_event labyrinth lighthouse rezervbase sandbox sandbox_high sandbox_start shoreline tarkovstreets terminal terminal_ui woods".Split(' '),StringComparer.OrdinalIgnoreCase);

    public Task OnLoadAsync(CancellationToken token)
    {
        try
        {
            var path = Path.Combine(Path.GetDirectoryName(typeof(Server).Assembly.Location)!, "config.json");
            var cfg = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), new JsonSerializerOptions {
                PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true
            }) ?? throw new InvalidDataException("Missing config");
            if (!cfg.Enabled) return Task.CompletedTask;
            var ids = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key,loc) in locations.GetDictionary())
                if (loc?.Base != null && Allowed.Contains(loc.Base.Id))
                    ids[loc.Base.Id] = loc.Base.IdField.ToString();

            var edits = new List<(Dictionary<string,string> Db,string Key,string Text)>();
            foreach (var (map,entry) in cfg.MapOverrides)
            {
                token.ThrowIfCancellationRequested();
                if (!ids.TryGetValue(map,out var id)) { log.Warning(Prefix+"Unknown map: "+map); continue; }
                Plan(entry.DisplayName,"Name",64);
                Plan(entry.Description,"Description",2000);

                void Plan(Dictionary<string,string> values,string field,int limit)
                {
                    foreach (var (code,value) in values)
                    {
                        if (string.IsNullOrWhiteSpace(value)) continue;
                        string lang = code.ToLowerInvariant();
                        string key = id+" "+field;
                        if (value.Length > limit || !table.Global.ContainsKey(lang))
                        { log.Warning(Prefix+"Invalid language or length: "+map+" "+field+" "+code); continue; }
                        var db = locales.GetLocaleDb(lang);
                        if (!db.ContainsKey(key)) { log.Warning(Prefix+"Missing key: "+lang+" "+key); continue; }
                        edits.Add((db,key,value.Trim()));
                    }
                }
            }
            foreach (var edit in edits) edit.Db[edit.Key] = edit.Text;
            log.Info(Prefix+$"Active. {edits.Count} locale edits.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException) { log.Warning(Prefix+"Skipped: "+ex.Message); }
        return Task.CompletedTask;
    }
}
