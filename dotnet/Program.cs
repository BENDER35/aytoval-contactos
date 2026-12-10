using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace AytovalContactos;

public sealed record Contact(
    string Id, string Name, string Category, string District, string Address,
    string PostalCode, string City, string Phone, string Phone2, string Email,
    string Email2, string Web, string Hours, string Responsible, string Description,
    string Source);

public sealed record Person(
    string Id, string Name, string Role, string Party, string Area,
    string Email, string Email2, string Phone, string Description, string Source);

public sealed record Source(
    string Id, string Title, string Url, string Category, string Notes);

public static class Text
{
    private static readonly Dictionary<string, Dictionary<string, string>> Strings = new()
    {
        ["es"] = new()
        {
            ["id"] = "ID", ["name"] = "Nombre", ["category"] = "Categoría", ["district"] = "Distrito",
            ["address"] = "Dirección", ["postal"] = "C.P.", ["city"] = "Ciudad", ["phone"] = "Teléfono",
            ["phone2"] = "Teléfono 2", ["email"] = "Correo", ["email2"] = "Correo 2", ["web"] = "Web",
            ["hours"] = "Horario", ["responsible"] = "Responsable", ["description"] = "Descripción",
            ["source"] = "Fuente", ["role"] = "Cargo", ["party"] = "Partido", ["area"] = "Área",
            ["title"] = "Título", ["url"] = "URL", ["notes"] = "Notas",
            ["results"] = "resultados", ["no_results"] = "No se han encontrado resultados.",
            ["total"] = "Total", ["contacts"] = "contactos", ["people"] = "personas", ["sources"] = "fuentes",
            ["results_for"] = "Resultados para", ["usage"] = "Uso", ["commands"] = "Comandos",
            ["options"] = "Opciones", ["examples"] = "Ejemplos", ["unknown"] = "Comando desconocido",
            ["not_found"] = "No encontrado", ["need_query"] = "Indica un término de búsqueda.",
            ["invalid_lang"] = "Idioma no válido. Usa es, en, eu o ast.",
            ["stats_title"] = "Estadísticas de Valle de la Serena Contactos",
            ["by_category"] = "Por categoría", ["by_district"] = "Por distrito",
            ["by_party"] = "Por partido", ["by_area"] = "Por área",
            ["checking"] = "Comprobando fuentes oficiales", ["check_summary"] = "Resumen",
            ["reachable"] = "Accesible", ["unreachable"] = "No accesible",
            ["data_updated"] = "Datos actualizados a 10 de diciembre de 2026",
            ["people_title"] = "Corporación municipal 2023-2027",
            ["sources_title"] = "Fuentes oficiales",
            ["help_intro"] = "Buscador de contactos y personas de referencia del Ayuntamiento de Valle de la Serena.",
        },
        ["en"] = new()
        {
            ["id"] = "ID", ["name"] = "Name", ["category"] = "Category", ["district"] = "District",
            ["address"] = "Address", ["postal"] = "Postcode", ["city"] = "City", ["phone"] = "Phone",
            ["phone2"] = "Phone 2", ["email"] = "Email", ["email2"] = "Email 2", ["web"] = "Web",
            ["hours"] = "Opening hours", ["responsible"] = "Contact person", ["description"] = "Description",
            ["source"] = "Source", ["role"] = "Role", ["party"] = "Party", ["area"] = "Area",
            ["title"] = "Title", ["url"] = "URL", ["notes"] = "Notes",
            ["results"] = "results", ["no_results"] = "No results found.",
            ["total"] = "Total", ["contacts"] = "contacts", ["people"] = "people", ["sources"] = "sources",
            ["results_for"] = "Results for", ["usage"] = "Usage", ["commands"] = "Commands",
            ["options"] = "Options", ["examples"] = "Examples", ["unknown"] = "Unknown command",
            ["not_found"] = "Not found", ["need_query"] = "Please provide a search term.",
            ["invalid_lang"] = "Invalid language. Use es, en, eu or ast.",
            ["stats_title"] = "Valle de la Serena Contacts statistics",
            ["by_category"] = "By category", ["by_district"] = "By district",
            ["by_party"] = "By party", ["by_area"] = "By area",
            ["checking"] = "Checking official sources", ["check_summary"] = "Summary",
            ["reachable"] = "Reachable", ["unreachable"] = "Unreachable",
            ["data_updated"] = "Data updated on 10 December 2026",
            ["people_title"] = "Municipal council 2023-2027",
            ["sources_title"] = "Official sources",
            ["help_intro"] = "Search tool for contacts and reference people of the Valle de la Serena City Council.",
        },
        ["eu"] = new()
        {
            ["id"] = "ID", ["name"] = "Izena", ["category"] = "Kategoria", ["district"] = "Barrutia",
            ["address"] = "Helbidea", ["postal"] = "Posta-kodea", ["city"] = "Hiria", ["phone"] = "Telefonoa",
            ["phone2"] = "Telefonoa 2", ["email"] = "Posta elektronikoa", ["email2"] = "Posta elektronikoa 2",
            ["web"] = "Web", ["hours"] = "Ordutegia", ["responsible"] = "Arduraduna",
            ["description"] = "Deskribapena", ["source"] = "Iturria", ["role"] = "Kargua",
            ["party"] = "Alderdia", ["area"] = "Arloa", ["title"] = "Izenburua", ["url"] = "URLa",
            ["notes"] = "Oharrak", ["results"] = "emaitzak", ["no_results"] = "Ez da emaitzarik aurkitu.",
            ["total"] = "Guztira", ["contacts"] = "kontaktuak", ["people"] = "pertsonak", ["sources"] = "iturriak",
            ["results_for"] = "Emaitzak", ["usage"] = "Erabilera", ["commands"] = "Komandoak",
            ["options"] = "Aukerak", ["examples"] = "Adibideak", ["unknown"] = "Komando ezezaguna",
            ["not_found"] = "Ez da aurkitu", ["need_query"] = "Adierazi bilaketa-termino bat.",
            ["invalid_lang"] = "Hizkuntza baliogabea. Erabili es, en, eu edo ast.",
            ["stats_title"] = "Valle de la Serena Contactos estatistikak",
            ["by_category"] = "Kategoriaren arabera", ["by_district"] = "Barrutiaren arabera",
            ["by_party"] = "Alderdiaren arabera", ["by_area"] = "Arloaren arabera",
            ["checking"] = "Iturri ofizialak egiaztatzen", ["check_summary"] = "Laburpena",
            ["reachable"] = "Eskuragarri", ["unreachable"] = "Eskuraezin",
            ["data_updated"] = "Datuak 2026ko abenduaren 10ean eguneratuta",
            ["people_title"] = "Udal korporazioa 2023-2027",
            ["sources_title"] = "Iturri ofizialak",
            ["help_intro"] = "Valle de la Serenako Udaleko kontaktuak eta erreferentziazko pertsonak bilatzeko tresna.",
        },
        ["ast"] = new()
        {
            ["id"] = "ID", ["name"] = "Nome", ["category"] = "Categoría", ["district"] = "Distritu",
            ["address"] = "Direición", ["postal"] = "C.P.", ["city"] = "Ciudá", ["phone"] = "Teléfonu",
            ["phone2"] = "Teléfonu 2", ["email"] = "Corréu", ["email2"] = "Corréu 2", ["web"] = "Web",
            ["hours"] = "Horariu", ["responsible"] = "Responsable", ["description"] = "Descripción",
            ["source"] = "Fonte", ["role"] = "Cargu", ["party"] = "Partíu", ["area"] = "Área",
            ["title"] = "Títulu", ["url"] = "URL", ["notes"] = "Notes",
            ["results"] = "resultaos", ["no_results"] = "Nun s'atoparon resultaos.",
            ["total"] = "Total", ["contacts"] = "contactos", ["people"] = "persones", ["sources"] = "fontes",
            ["results_for"] = "Resultaos pa", ["usage"] = "Usu", ["commands"] = "Comandos",
            ["options"] = "Opciones", ["examples"] = "Exemplos", ["unknown"] = "Comandu desconocíu",
            ["not_found"] = "Nun s'atopó", ["need_query"] = "Indica un términu de gueta.",
            ["invalid_lang"] = "Llingua non válida. Usa es, en, eu o ast.",
            ["stats_title"] = "Estadístiques d'Valle de la Serena Contactos",
            ["by_category"] = "Por categoría", ["by_district"] = "Por distritu",
            ["by_party"] = "Por partíu", ["by_area"] = "Por área",
            ["checking"] = "Comprobando fontes oficiales", ["check_summary"] = "Resume",
            ["reachable"] = "Accesible", ["unreachable"] = "Non accesible",
            ["data_updated"] = "Datos actualizaos el 10 d'avientu de 2026",
            ["people_title"] = "Corporación municipal 2023-2027",
            ["sources_title"] = "Fontes oficiales",
            ["help_intro"] = "Buscador de contactos y persones de referencia del Ayuntamientu d'Valle de la Serena.",
        },
    };

    public static string Get(string lang, string key) =>
        Strings.TryGetValue(lang, out var d) && d.TryGetValue(key, out var v) ? v : key;

    public static string Norm(string? s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        var decomposed = s.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(ch));
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}

public static class Csv
{
    public static List<string[]> Parse(string content)
    {
        var rows = new List<string[]>();
        var field = new StringBuilder();
        var row = new List<string>();
        bool inQuotes = false;
        for (int i = 0; i < content.Length; i++)
        {
            char c = content[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < content.Length && content[i + 1] == '"') { field.Append('"'); i++; }
                    else inQuotes = false;
                }
                else field.Append(c);
            }
            else
            {
                switch (c)
                {
                    case '"': inQuotes = true; break;
                    case ',': row.Add(field.ToString()); field.Clear(); break;
                    case '\r': break;
                    case '\n':
                        row.Add(field.ToString()); field.Clear();
                        if (row.Count > 1 || row[0].Length > 0) rows.Add(row.ToArray());
                        row = new List<string>(); break;
                    default: field.Append(c); break;
                }
            }
        }
        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            if (row.Count > 1 || row[0].Length > 0) rows.Add(row.ToArray());
        }
        return rows;
    }

    public static string Escape(string? value)
    {
        value ??= "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}

public sealed class DataStore
{
    public List<Contact> Contacts { get; } = new();
    public List<Person> People { get; } = new();
    public List<Source> Sources { get; } = new();

    public static DataStore Load(string? dataDir)
    {
        var store = new DataStore();
        var asm = Assembly.GetExecutingAssembly();

        string Read(string file, string resource)
        {
            if (!string.IsNullOrEmpty(dataDir))
            {
                var path = Path.Combine(dataDir, file);
                if (File.Exists(path)) return File.ReadAllText(path, Encoding.UTF8);
            }
            using var stream = asm.GetManifestResourceStream(resource)
                ?? throw new FileNotFoundException($"Recurso no encontrado: {resource}");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        foreach (var raw in Csv.Parse(Read("contacts.csv", "contacts.csv")).Skip(1))
        {
            if (raw.Length < 16) continue;
            store.Contacts.Add(new Contact(raw[0], raw[1], raw[2], raw[3], raw[4], raw[5], raw[6],
                raw[7], raw[8], raw[9], raw[10], raw[11], raw[12], raw[13], raw[14], raw[15]));
        }
        foreach (var raw in Csv.Parse(Read("people.csv", "people.csv")).Skip(1))
        {
            if (raw.Length < 10) continue;
            store.People.Add(new Person(raw[0], raw[1], raw[2], raw[3], raw[4], raw[5], raw[6],
                raw[7], raw[8], raw[9]));
        }
        foreach (var raw in Csv.Parse(Read("sources.csv", "sources.csv")).Skip(1))
        {
            if (raw.Length < 5) continue;
            store.Sources.Add(new Source(raw[0], raw[1], raw[2], raw[3], raw[4]));
        }
        return store;
    }
}

public static class Program
{
    private sealed class Options
    {
        public string Lang = "es";
        public string Format = "table";
        public string? Category;
        public string? District;
        public string? Party;
        public string? Area;
        public int? Limit;
        public string? DataDir;
        public bool Help;
        public bool Version;
        public List<string> Positional = new();
    }

    public static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var opt = ParseOptions(args);
        opt.Lang = ResolveLang(opt.Lang);
        string T(string key) => Text.Get(opt.Lang, key);

        if (opt.Help) { PrintHelp(opt.Lang); return 0; }
        if (opt.Version) { Console.WriteLine("Valle de la Serena Contactos 1.0.0"); return 0; }

        var store = DataStore.Load(opt.DataDir);
        var command = opt.Positional.Count > 0 ? opt.Positional[0].ToLowerInvariant() : "help";
        var rest = opt.Positional.Skip(1).ToList();

        try
        {
            switch (command)
            {
                case "help": case "ayuda": case "laguntza":
                    PrintHelp(opt.Lang); return 0;
                case "version": case "bertsioa":
                    Console.WriteLine("Valle de la Serena Contactos 1.0.0"); return 0;
                case "search": case "buscar": case "bilatu": case "guetar":
                    return RunSearch(store, opt, rest, T);
                case "list": case "contacts": case "contactos": case "kontaktuak":
                case "listar": case "zerrendatu":
                    return RunContacts(store, opt, T);
                case "show": case "contact": case "ver": case "fitxa": case "mostrar":
                    return RunShowContact(store, opt, rest, T);
                case "people": case "personas": case "pertsonak": case "persones":
                    return RunPeople(store, opt, T);
                case "person": case "persona":
                    return RunShowPerson(store, opt, rest, T);
                case "sources": case "fuentes": case "iturriak": case "fontes":
                    return RunSources(store, opt, T);
                case "stats": case "estadisticas": case "estatistikak": case "estadístiques":
                    return RunStats(store, opt, T);
                case "check-sources": case "comprobar-fuentes": case "egiaztatu":
                    return await RunCheckSources(store, opt, T);
                default:
                    Console.Error.WriteLine($"{T("unknown")}: {command}");
                    Console.Error.WriteLine($"{T("usage")}: Valle de la Serena <search|list|show|people|person|sources|stats|check-sources> [opciones]");
                    return 2;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static Options ParseOptions(string[] args)
    {
        var o = new Options();
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            string? inline = null;
            if (a.StartsWith("--") && a.Contains('='))
            {
                int eq = a.IndexOf('=');
                inline = a[(eq + 1)..];
                a = a[..eq];
            }
            string Value(string name)
            {
                if (inline != null) return inline;
                if (i + 1 < args.Length) return args[++i];
                return string.Empty;
            }
            switch (a)
            {
                case "--help": case "-h": o.Help = true; break;
                case "--version": case "-V": o.Version = true; break;
                case "--json": o.Format = "json"; break;
                case "--csv": o.Format = "csv"; break;
                case "--table": o.Format = "table"; break;
                case "--lang": case "--idioma": o.Lang = Value(a); break;
                case "--category": case "--categoria": o.Category = Value(a); break;
                case "--district": case "--distrito": o.District = Value(a); break;
                case "--party": case "--partido": o.Party = Value(a); break;
                case "--area": o.Area = Value(a); break;
                case "--limit": o.Limit = int.TryParse(Value(a), out var n) ? n : null; break;
                case "--data-dir": o.DataDir = Value(a); break;
                default:
                    if (a.StartsWith("-") && a != "-")
                        Console.Error.WriteLine($"Opción desconocida: {a}");
                    else
                        o.Positional.Add(args[i]);
                    break;
            }
        }
        return o;
    }

    private static string ResolveLang(string lang)
    {
        var l = (lang ?? "es").ToLowerInvariant();
        if (l.StartsWith("es")) return "es";
        if (l.StartsWith("en")) return "en";
        if (l.StartsWith("eu")) return "eu";
        if (l.StartsWith("ast") || l.StartsWith("ba")) return "ast";
        return "es";
    }

    private static string Fields(Contact c) =>
        Text.Norm(string.Join(" ", new[] { c.Name, c.Category, c.District, c.Address, c.City,
            c.Phone, c.Phone2, c.Email, c.Email2, c.Web, c.Hours, c.Responsible, c.Description, c.Id }));

    private static string Fields(Person p) =>
        Text.Norm(string.Join(" ", new[] { p.Name, p.Role, p.Party, p.Area, p.Email, p.Email2,
            p.Phone, p.Description, p.Id }));

    private static bool Matches(IEnumerable<string> terms, string haystack) =>
        terms.All(t => haystack.Contains(Text.Norm(t), StringComparison.Ordinal));

    private static int RunSearch(DataStore store, Options opt, List<string> rest, Func<string, string> T)
    {
        if (rest.Count == 0)
        {
            Console.Error.WriteLine(T("need_query"));
            return 2;
        }
        var terms = rest.Where(r => !r.StartsWith("-")).ToList();
        var results = store.Contacts
            .Where(c => terms.Count == 0 || Matches(terms, Fields(c)))
            .Where(c => string.IsNullOrEmpty(opt.Category) || Text.Norm(c.Category).Contains(Text.Norm(opt.Category)))
            .Where(c => string.IsNullOrEmpty(opt.District) || Text.Norm(c.District).Contains(Text.Norm(opt.District)))
            .ToList();
        if (opt.Limit is int l) results = results.Take(l).ToList();
        Console.Error.WriteLine($"{T("results_for")} \"{string.Join(" ", terms)}\": {results.Count} {T("results")}");
        OutputContacts(results, opt.Format, opt.Lang);
        return 0;
    }

    private static int RunContacts(DataStore store, Options opt, Func<string, string> T)
    {
        var results = store.Contacts
            .Where(c => string.IsNullOrEmpty(opt.Category) || Text.Norm(c.Category).Contains(Text.Norm(opt.Category)))
            .Where(c => string.IsNullOrEmpty(opt.District) || Text.Norm(c.District).Contains(Text.Norm(opt.District)))
            .ToList();
        if (opt.Limit is int l) results = results.Take(l).ToList();
        Console.Error.WriteLine($"{results.Count} {T("results")}");
        OutputContacts(results, opt.Format, opt.Lang);
        return 0;
    }

    private static int RunShowContact(DataStore store, Options opt, List<string> rest, Func<string, string> T)
    {
        if (rest.Count == 0) { Console.Error.WriteLine($"{T("usage")}: Valle de la Serena show <id>"); return 2; }
        var id = Text.Norm(rest[0]);
        var c = store.Contacts.FirstOrDefault(x => Text.Norm(x.Id) == id);
        if (c is null)
        {
            Console.Error.WriteLine($"{T("not_found")}: {rest[0]}");
            return 3;
        }
        if (opt.Format == "json")
        {
            Console.WriteLine(JsonSerializer.Serialize(c, JsonOpts()));
            return 0;
        }
        var rows = new (string, string)[]
        {
            (T("id"), c.Id), (T("name"), c.Name), (T("category"), c.Category), (T("district"), c.District),
            (T("address"), c.Address), (T("postal"), c.PostalCode), (T("city"), c.City),
            (T("phone"), c.Phone), (T("phone2"), c.Phone2), (T("email"), c.Email), (T("email2"), c.Email2),
            (T("web"), c.Web), (T("hours"), c.Hours), (T("responsible"), c.Responsible),
            (T("description"), c.Description), (T("source"), c.Source)
        };
        foreach (var (k, v) in rows)
            if (!string.IsNullOrWhiteSpace(v))
                Console.WriteLine($"{k,-14}: {v}");
        return 0;
    }

    private static int RunPeople(DataStore store, Options opt, Func<string, string> T)
    {
        var results = store.People
            .Where(p => string.IsNullOrEmpty(opt.Party) || Text.Norm(p.Party).Contains(Text.Norm(opt.Party)))
            .Where(p => string.IsNullOrEmpty(opt.Area) || Text.Norm(p.Area).Contains(Text.Norm(opt.Area)))
            .ToList();
        if (opt.Limit is int l) results = results.Take(l).ToList();
        Console.Error.WriteLine($"{results.Count} {T("people")}");
        switch (opt.Format)
        {
            case "json": Console.WriteLine(JsonSerializer.Serialize(results, JsonOpts())); break;
            case "csv":
                Console.WriteLine("id,name,role,party,area,email,email2,phone,description,source");
                foreach (var p in results)
                    Console.WriteLine(string.Join(",", new[] { p.Id, p.Name, p.Role, p.Party, p.Area,
                        p.Email, p.Email2, p.Phone, p.Description, p.Source }.Select(Csv.Escape)));
                break;
            default:
                PrintPeopleTable(results, opt.Lang);
                break;
        }
        return 0;
    }

    private static int RunShowPerson(DataStore store, Options opt, List<string> rest, Func<string, string> T)
    {
        if (rest.Count == 0) { Console.Error.WriteLine($"{T("usage")}: Valle de la Serena person <id>"); return 2; }
        var id = Text.Norm(rest[0]);
        var p = store.People.FirstOrDefault(x => Text.Norm(x.Id) == id);
        if (p is null)
        {
            Console.Error.WriteLine($"{T("not_found")}: {rest[0]}");
            return 3;
        }
        if (opt.Format == "json")
        {
            Console.WriteLine(JsonSerializer.Serialize(p, JsonOpts()));
            return 0;
        }
        var rows = new (string, string)[]
        {
            (T("id"), p.Id), (T("name"), p.Name), (T("role"), p.Role), (T("party"), p.Party),
            (T("area"), p.Area), (T("phone"), p.Phone), (T("email"), p.Email), (T("email2"), p.Email2),
            (T("description"), p.Description), (T("source"), p.Source)
        };
        foreach (var (k, v) in rows)
            if (!string.IsNullOrWhiteSpace(v))
                Console.WriteLine($"{k,-14}: {v}");
        return 0;
    }

    private static int RunSources(DataStore store, Options opt, Func<string, string> T)
    {
        switch (opt.Format)
        {
            case "json": Console.WriteLine(JsonSerializer.Serialize(store.Sources, JsonOpts())); break;
            case "csv":
                Console.WriteLine("id,title,url,category,notes");
                foreach (var s in store.Sources)
                    Console.WriteLine(string.Join(",", new[] { s.Id, s.Title, s.Url, s.Category, s.Notes }.Select(Csv.Escape)));
                break;
            default:
                Console.WriteLine($"{T("sources_title")} ({store.Sources.Count})");
                Console.WriteLine(new string('-', 100));
                foreach (var s in store.Sources)
                {
                    Console.WriteLine($"{s.Id,-22} {s.Title}");
                    Console.WriteLine($"{"",-22} {s.Url}");
                }
                break;
        }
        return 0;
    }

    private static int RunStats(DataStore store, Options opt, Func<string, string> T)
    {
        Console.WriteLine(T("stats_title"));
        Console.WriteLine(new string('=', 46));
        Console.WriteLine($"{T("data_updated")}");
        Console.WriteLine();
        Console.WriteLine($"{T("total")}: {store.Contacts.Count} {T("contacts")} · {store.People.Count} {T("people")} · {store.Sources.Count} {T("sources")}");
        Console.WriteLine();

        static List<(string Key, int Count)> Group(IEnumerable<string> values) =>
            values.GroupBy(v => string.IsNullOrWhiteSpace(v) ? "(sin dato)" : v)
                  .Select(g => (g.Key, g.Count()))
                  .OrderByDescending(x => x.Item2).ThenBy(x => x.Key).ToList();

        void Print(string title, IEnumerable<string> values)
        {
            Console.WriteLine(title);
            foreach (var (k, n) in Group(values))
                Console.WriteLine($"  {n,4}  {k}");
            Console.WriteLine();
        }

        Print(T("by_category"), store.Contacts.Select(c => c.Category));
        Print(T("by_district"), store.Contacts.Select(c => c.District));

        if (opt.Format == "json")
        {
            var stats = new
            {
                contacts = store.Contacts.Count,
                people = store.People.Count,
                sources = store.Sources.Count,
                by_category = Group(store.Contacts.Select(c => c.Category)).ToDictionary(x => x.Key, x => x.Item2),
                by_district = Group(store.Contacts.Select(c => c.District)).ToDictionary(x => x.Key, x => x.Item2),
                by_party = Group(store.People.Select(p => p.Party)).ToDictionary(x => x.Key, x => x.Item2),
                by_area = Group(store.People.Select(p => p.Area)).ToDictionary(x => x.Key, x => x.Item2),
            };
            Console.WriteLine(JsonSerializer.Serialize(stats, JsonOpts()));
            return 0;
        }

        Print(T("by_party"), store.People.Select(p => p.Party));
        Print(T("by_area"), store.People.Select(p => p.Area));
        return 0;
    }

    private static async Task<int> RunCheckSources(DataStore store, Options opt, Func<string, string> T)
    {
        Console.WriteLine($"{T("checking")} ({store.Sources.Count})...");
        using var http = new HttpClient(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            AllowAutoRedirect = true,
        })
        { Timeout = TimeSpan.FromSeconds(15) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; AytovalContactos/1.0)");
        http.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml");

        var sem = new SemaphoreSlim(4);
        var tasks = store.Sources.Select(async s =>
        {
            await sem.WaitAsync();
            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, s.Url);
                using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead);
                int code = (int)resp.StatusCode;
                return (s: s, code: code, ok: code is >= 200 and < 400);
            }
            catch (Exception)
            {
                return (s: s, code: 0, ok: false);
            }
            finally { sem.Release(); }
        }).ToList();
        var results = await Task.WhenAll(tasks);

        if (opt.Format == "json")
        {
            var payload = results.Select(r => new { id = r.s.Id, url = r.s.Url, status = r.code, ok = r.ok });
            Console.WriteLine(JsonSerializer.Serialize(payload, JsonOpts()));
        }
        else
        {
            foreach (var r in results.OrderBy(r => r.s.Id))
                Console.WriteLine($"[{(r.ok ? "OK " : "FAIL")}] {r.code,3}  {r.s.Id,-22} {r.s.Url}");
        }
        int ok = results.Count(r => r.ok);
        Console.WriteLine();
        Console.WriteLine($"{T("check_summary")}: {ok}/{results.Length} {T("reachable").ToLowerInvariant()}");
        return ok == results.Length ? 0 : 1;
    }

    private static void OutputContacts(List<Contact> results, string format, string lang)
    {
        switch (format)
        {
            case "json":
                Console.WriteLine(JsonSerializer.Serialize(results, JsonOpts()));
                break;
            case "csv":
                Console.WriteLine("id,name,category,district,address,postal_code,city,phone,phone2,email,email2,web,hours,responsible,description,source");
                foreach (var c in results)
                    Console.WriteLine(string.Join(",", new[] { c.Id, c.Name, c.Category, c.District, c.Address,
                        c.PostalCode, c.City, c.Phone, c.Phone2, c.Email, c.Email2, c.Web, c.Hours,
                        c.Responsible, c.Description, c.Source }.Select(Csv.Escape)));
                break;
            default:
                PrintContactsTable(results, lang);
                break;
        }
    }

    private static void PrintContactsTable(List<Contact> results, string lang)
    {
        if (results.Count == 0) { Console.WriteLine(Text.Get(lang, "no_results")); return; }
        string H(string k) => Text.Get(lang, k);
        var rows = results.Select(c => new[]
        {
            c.Id, Truncate(c.Name, 46), Truncate(c.Category, 22), c.Phone,
            c.Email.Length > 0 ? c.Email : c.Email2
        }).ToList();
        var headers = new[] { H("id"), H("name"), H("category"), H("phone"), H("email") };
        int[] widths = new int[5];
        for (int i = 0; i < 5; i++)
            widths[i] = Math.Min(48, Math.Max(headers[i].Length, rows.Count == 0 ? 0 : rows.Max(r => r[i].Length)));
        Console.WriteLine(string.Join("  ", headers.Select((h, i) => h.PadRight(widths[i]))));
        Console.WriteLine(string.Join("  ", widths.Select(w => new string('-', w))));
        foreach (var r in rows)
            Console.WriteLine(string.Join("  ", r.Select((v, i) => v.PadRight(widths[i]))));
    }

    private static void PrintPeopleTable(List<Person> results, string lang)
    {
        if (results.Count == 0) { Console.WriteLine(Text.Get(lang, "no_results")); return; }
        string H(string k) => Text.Get(lang, k);
        var rows = results.Select(p => new[]
        {
            p.Id, Truncate(p.Name, 38), Truncate(p.Party, 32), Truncate(p.Role, 52), p.Email
        }).ToList();
        var headers = new[] { H("id"), H("name"), H("party"), H("role"), H("email") };
        int[] widths = new int[5];
        for (int i = 0; i < 5; i++)
            widths[i] = Math.Min(54, Math.Max(headers[i].Length, rows.Max(r => r[i].Length)));
        Console.WriteLine(string.Join("  ", headers.Select((h, i) => h.PadRight(widths[i]))));
        Console.WriteLine(string.Join("  ", widths.Select(w => new string('-', w))));
        foreach (var r in rows)
            Console.WriteLine(string.Join("  ", r.Select((v, i) => v.PadRight(widths[i]))));
    }

    private static string Truncate(string s, int max) =>
        string.IsNullOrEmpty(s) ? "" : (s.Length <= max ? s : s[..(max - 1)] + "…");

    private static JsonSerializerOptions JsonOpts() => new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    private static void PrintHelp(string lang)
    {
        string T(string k) => Text.Get(lang, k);
        var es = lang == "es";
        var en = lang == "en";
        var eu = lang == "eu";

        Console.WriteLine("Valle de la Serena Contactos 1.0.0");
        Console.WriteLine(T("help_intro"));
        Console.WriteLine();
        Console.WriteLine($"{T("usage")}:");
        Console.WriteLine("  Valle de la Serena <comando> [opciones]");
        Console.WriteLine();
        Console.WriteLine($"{T("commands")}:");
        if (es)
        {
            Console.WriteLine("  search <término> [--category X] [--district Y]   Búsqueda de texto completo");
            Console.WriteLine("  list [--category X] [--district Y]               Lista de contactos");
            Console.WriteLine("  show <id>                                        Ficha de un contacto");
            Console.WriteLine("  people [--party X] [--area Y]                    Concejales de la corporación");
            Console.WriteLine("  person <id>                                      Ficha de un concejal");
            Console.WriteLine("  sources                                          Fuentes oficiales");
            Console.WriteLine("  stats                                            Estadísticas del directorio");
            Console.WriteLine("  check-sources                                    Comprueba las URLs oficiales");
        }
        else if (en)
        {
            Console.WriteLine("  search <term> [--category X] [--district Y]      Full-text search");
            Console.WriteLine("  list [--category X] [--district Y]               List contacts");
            Console.WriteLine("  show <id>                                        Contact details");
            Console.WriteLine("  people [--party X] [--area Y]                    Municipal councillors");
            Console.WriteLine("  person <id>                                      Councillor details");
            Console.WriteLine("  sources                                          Official sources");
            Console.WriteLine("  stats                                            Directory statistics");
            Console.WriteLine("  check-sources                                    Check official URLs");
        }
        else if (eu)
        {
            Console.WriteLine("  search <terminoa> [--category X] [--district Y]  Testu osoan bilatu");
            Console.WriteLine("  list [--category X] [--district Y]               Kontaktuak zerrendatu");
            Console.WriteLine("  show <id>                                        Kontaktuaren fitxa");
            Console.WriteLine("  people [--party X] [--area Y]                    Udal zinegotziak");
            Console.WriteLine("  person <id>                                      Zinegotziaren fitxa");
            Console.WriteLine("  sources                                          Iturri ofizialak");
            Console.WriteLine("  stats                                            Direktorioaren estatistikak");
            Console.WriteLine("  check-sources                                    URL ofizialak egiaztatu");
        }
        else
        {
            Console.WriteLine("  search <términu> [--category X] [--district Y]   Gueta de testu completu");
            Console.WriteLine("  list [--category X] [--district Y]               Llista de contactos");
            Console.WriteLine("  show <id>                                        Ficha d'un contactu");
            Console.WriteLine("  people [--party X] [--area Y]                    Conceyales de la corporación");
            Console.WriteLine("  person <id>                                      Ficha d'un conceyal");
            Console.WriteLine("  sources                                          Fontes oficiales");
            Console.WriteLine("  stats                                            Estadístiques del direutoriu");
            Console.WriteLine("  check-sources                                    Comprueba les URLs oficiales");
        }
        Console.WriteLine();
        Console.WriteLine($"{T("options")}:");
        Console.WriteLine("  --lang, --idioma es|en|eu|ast    Idioma de la interfaz (por defecto es)");
        Console.WriteLine("  --json | --csv | --table          Formato de salida (por defecto table)");
        Console.WriteLine("  --category, --categoria <texto>  Filtrar por categoría");
        Console.WriteLine("  --district, --distrito <texto>   Filtrar por distrito");
        Console.WriteLine("  --party, --partido <texto>       Filtrar personas por partido");
        Console.WriteLine("  --area <texto>                   Filtrar personas por área");
        Console.WriteLine("  --limit <n>                      Limitar el número de resultados");
        Console.WriteLine("  --data-dir <ruta>                Cargar CSV externos (contacts/people/sources)");
        Console.WriteLine("  -h, --help                       Esta ayuda");
        Console.WriteLine("  -V, --version                    Versión");
        Console.WriteLine();
        Console.WriteLine($"{T("examples")}:");
        Console.WriteLine("  Valle de la Serena search sac");
        Console.WriteLine("  Valle de la Serena search cultura --district Norte");
        Console.WriteLine("  Valle de la Serena list --category Seguridad --json");
        Console.WriteLine("  Valle de la Serena show policia-central");
        Console.WriteLine("  Valle de la Serena people --party PSOE");
        Console.WriteLine("  Valle de la Serena person rocio-garcia");
        Console.WriteLine("  Valle de la Serena check-sources --lang en");
    }
}
