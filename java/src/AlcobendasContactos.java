import java.io.*;
import java.net.URI;
import java.net.http.*;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.text.Normalizer;
import java.time.Duration;
import java.util.*;
import java.util.concurrent.*;
import java.util.stream.*;

/**
 * Alcobendas Contactos - versión Java (Linux/macOS/Windows con JRE 17+).
 * Buscador de contactos y personas de referencia del Ayuntamiento de Alcobendas.
 */
public class AytovalContactos {

    static final String VERSION = "1.0.0";

    record Contact(String id, String name, String category, String district, String address,
                   String postalCode, String city, String phone, String phone2, String email,
                   String email2, String web, String hours, String responsible, String description,
                   String source) {}

    record Person(String id, String name, String role, String party, String area,
                  String email, String email2, String phone, String description, String source) {}

    record Source(String id, String title, String url, String category, String notes) {}

    // ------------------------------------------------------------------ datos
    static List<Contact> contacts = new ArrayList<>();
    static List<Person> people = new ArrayList<>();
    static List<Source> sources = new ArrayList<>();

    static void loadData(String dataDir) throws IOException {
        contacts = load("contacts.csv", dataDir).stream().skip(1).filter(r -> r.size() >= 16)
                .map(r -> new Contact(r.get(0), r.get(1), r.get(2), r.get(3), r.get(4), r.get(5), r.get(6),
                        r.get(7), r.get(8), r.get(9), r.get(10), r.get(11), r.get(12), r.get(13), r.get(14), r.get(15)))
                .collect(Collectors.toList());
        people = load("people.csv", dataDir).stream().skip(1).filter(r -> r.size() >= 10)
                .map(r -> new Person(r.get(0), r.get(1), r.get(2), r.get(3), r.get(4), r.get(5), r.get(6),
                        r.get(7), r.get(8), r.get(9)))
                .collect(Collectors.toList());
        sources = load("sources.csv", dataDir).stream().skip(1).filter(r -> r.size() >= 5)
                .map(r -> new Source(r.get(0), r.get(1), r.get(2), r.get(3), r.get(4)))
                .collect(Collectors.toList());
    }

    static List<List<String>> load(String file, String dataDir) throws IOException {
        String content;
        if (dataDir != null && Files.exists(Paths.get(dataDir, file))) {
            content = Files.readString(Paths.get(dataDir, file), StandardCharsets.UTF_8);
        } else {
            try (InputStream in = AytovalContactos.class.getResourceAsStream("/data/" + file)) {
                if (in == null) throw new FileNotFoundException("Recurso no encontrado: " + file);
                content = new String(in.readAllBytes(), StandardCharsets.UTF_8);
            }
        }
        return parseCsv(content);
    }

    static List<List<String>> parseCsv(String content) {
        List<List<String>> rows = new ArrayList<>();
        List<String> row = new ArrayList<>();
        StringBuilder field = new StringBuilder();
        boolean inQuotes = false;
        for (int i = 0; i < content.length(); i++) {
            char c = content.charAt(i);
            if (inQuotes) {
                if (c == '"') {
                    if (i + 1 < content.length() && content.charAt(i + 1) == '"') { field.append('"'); i++; }
                    else inQuotes = false;
                } else field.append(c);
            } else {
                switch (c) {
                    case '"' -> inQuotes = true;
                    case ',' -> { row.add(field.toString()); field.setLength(0); }
                    case '\r' -> { }
                    case '\n' -> {
                        row.add(field.toString()); field.setLength(0);
                        if (row.size() > 1 || !row.get(0).isEmpty()) rows.add(new ArrayList<>(row));
                        row = new ArrayList<>();
                    }
                    default -> field.append(c);
                }
            }
        }
        if (field.length() > 0 || !row.isEmpty()) {
            row.add(field.toString());
            if (row.size() > 1 || !row.get(0).isEmpty()) rows.add(row);
        }
        return rows;
    }

    // --------------------------------------------------------------- idiomas
    static final Map<String, Map<String, String>> STR = new HashMap<>();
    static {
        STR.put("es", map(
            "id","ID","name","Nombre","category","Categoría","district","Distrito",
            "address","Dirección","postal","C.P.","city","Ciudad","phone","Teléfono",
            "phone2","Teléfono 2","email","Correo","email2","Correo 2","web","Web",
            "hours","Horario","responsible","Responsable","description","Descripción",
            "source","Fuente","role","Cargo","party","Partido","area","Área",
            "title","Título","url","URL","notes","Notas",
            "results","resultados","no_results","No se han encontrado resultados.",
            "total","Total","contacts","contactos","people","personas","sources","fuentes",
            "results_for","Resultados para","usage","Uso","commands","Comandos",
            "options","Opciones","examples","Ejemplos","unknown","Comando desconocido",
            "not_found","No encontrado","need_query","Indica un término de búsqueda.",
            "invalid_lang","Idioma no válido. Usa es, en, eu o ast.",
            "stats_title","Estadísticas de Alcobendas Contactos",
            "by_category","Por categoría","by_district","Por distrito",
            "by_party","Por partido","by_area","Por área",
            "checking","Comprobando fuentes oficiales","check_summary","Resumen",
            "reachable","Accesible","unreachable","No accesible",
            "data_updated","Datos actualizados a 10 de diciembre de 2026",
            "people_title","Corporación municipal 2023-2027",
            "sources_title","Fuentes oficiales",
            "help_intro","Buscador de contactos y personas de referencia del Ayuntamiento de Alcobendas."));
        STR.put("en", map(
            "id","ID","name","Name","category","Category","district","District",
            "address","Address","postal","Postcode","city","City","phone","Phone",
            "phone2","Phone 2","email","Email","email2","Email 2","web","Web",
            "hours","Opening hours","responsible","Contact person","description","Description",
            "source","Source","role","Role","party","Party","area","Area",
            "title","Title","url","URL","notes","Notes",
            "results","results","no_results","No results found.",
            "total","Total","contacts","contacts","people","people","sources","sources",
            "results_for","Results for","usage","Usage","commands","Commands",
            "options","Options","examples","Examples","unknown","Unknown command",
            "not_found","Not found","need_query","Please provide a search term.",
            "invalid_lang","Invalid language. Use es, en, eu or ast.",
            "stats_title","Alcobendas Contacts statistics",
            "by_category","By category","by_district","By district",
            "by_party","By party","by_area","By area",
            "checking","Checking official sources","check_summary","Summary",
            "reachable","Reachable","unreachable","Unreachable",
            "data_updated","Data updated on 10 December 2026",
            "people_title","Municipal council 2023-2027",
            "sources_title","Official sources",
            "help_intro","Search tool for contacts and reference people of the Alcobendas City Council."));
        STR.put("eu", map(
            "id","ID","name","Izena","category","Kategoria","district","Barrutia",
            "address","Helbidea","postal","Posta-kodea","city","Hiria","phone","Telefonoa",
            "phone2","Telefonoa 2","email","Posta elektronikoa","email2","Posta elektronikoa 2",
            "web","Web","hours","Ordutegia","responsible","Arduraduna","description","Deskribapena",
            "source","Iturria","role","Kargua","party","Alderdia","area","Arloa",
            "title","Izenburua","url","URLa","notes","Oharrak",
            "results","emaitzak","no_results","Ez da emaitzarik aurkitu.",
            "total","Guztira","contacts","kontaktuak","people","pertsonak","sources","iturriak",
            "results_for","Emaitzak","usage","Erabilera","commands","Komandoak",
            "options","Aukerak","examples","Adibideak","unknown","Komando ezezaguna",
            "not_found","Ez da aurkitu","need_query","Adierazi bilaketa-termino bat.",
            "invalid_lang","Hizkuntza baliogabea. Erabili es, en, eu edo ast.",
            "stats_title","Alcobendas Contactos estatistikak",
            "by_category","Kategoriaren arabera","by_district","Barrutiaren arabera",
            "by_party","Alderdiaren arabera","by_area","Arloaren arabera",
            "checking","Iturri ofizialak egiaztatzen","check_summary","Laburpena",
            "reachable","Eskuragarri","unreachable","Eskuraezin",
            "data_updated","Datuak 2026ko abenduaren 10ean eguneratuta",
            "people_title","Udal korporazioa 2023-2027",
            "sources_title","Iturri ofizialak",
            "help_intro","Alcobendasko Udaleko kontaktuak eta erreferentziazko pertsonak bilatzeko tresna."));
        STR.put("ast", map(
            "id","ID","name","Nome","category","Categoría","district","Distritu",
            "address","Direición","postal","C.P.","city","Ciudá","phone","Teléfonu",
            "phone2","Teléfonu 2","email","Corréu","email2","Corréu 2","web","Web",
            "hours","Horariu","responsible","Responsable","description","Descripción",
            "source","Fonte","role","Cargu","party","Partíu","area","Área",
            "title","Títulu","url","URL","notes","Notes",
            "results","resultaos","no_results","Nun s'atoparon resultaos.",
            "total","Total","contacts","contactos","people","persones","sources","fontes",
            "results_for","Resultaos pa","usage","Usu","commands","Comandos",
            "options","Opciones","examples","Exemplos","unknown","Comandu desconocíu",
            "not_found","Nun s'atopó","need_query","Indica un términu de gueta.",
            "invalid_lang","Llingua non válida. Usa es, en, eu o ast.",
            "stats_title","Estadístiques d'Alcobendas Contactos",
            "by_category","Por categoría","by_district","Por distritu",
            "by_party","Por partíu","by_area","Por área",
            "checking","Comprobando fontes oficiales","check_summary","Resume",
            "reachable","Accesible","unreachable","Non accesible",
            "data_updated","Datos actualizaos el 10 d'avientu de 2026",
            "people_title","Corporación municipal 2023-2027",
            "sources_title","Fontes oficiales",
            "help_intro","Buscador de contactos y persones de referencia del Ayuntamientu d'Alcobendas."));
    }

    static Map<String, String> map(String... kv) {
        Map<String, String> m = new HashMap<>();
        for (int i = 0; i + 1 < kv.length; i += 2) m.put(kv[i], kv[i + 1]);
        return m;
    }

    static String t(String lang, String key) {
        return STR.getOrDefault(lang, STR.get("es")).getOrDefault(key, key);
    }

    static String norm(String s) {
        if (s == null) return "";
        String d = Normalizer.normalize(s, Normalizer.Form.NFD);
        StringBuilder sb = new StringBuilder(d.length());
        for (int i = 0; i < d.length(); i++) {
            char c = d.charAt(i);
            if (Character.getType(c) != Character.NON_SPACING_MARK) sb.append(Character.toLowerCase(c));
        }
        return Normalizer.normalize(sb.toString(), Normalizer.Form.NFC);
    }

    // ----------------------------------------------------------- opciones CLI
    static class Opt {
        String lang = "es";
        String format = "table";
        String category, district, party, area, dataDir;
        Integer limit;
        boolean help, version;
        List<String> pos = new ArrayList<>();
    }

    static Opt parse(String[] args) {
        Opt o = new Opt();
        for (int i = 0; i < args.length; i++) {
            String a = args[i];
            String inline = null;
            if (a.startsWith("--") && a.contains("=")) {
                int eq = a.indexOf('=');
                inline = a.substring(eq + 1);
                a = a.substring(0, eq);
            }
            switch (a) {
                case "--help", "-h" -> o.help = true;
                case "--version", "-V" -> o.version = true;
                case "--json" -> o.format = "json";
                case "--csv" -> o.format = "csv";
                case "--table" -> o.format = "table";
                case "--lang", "--idioma" -> { o.lang = inline != null ? inline : (i + 1 < args.length ? args[++i] : "es"); }
                case "--category", "--categoria" -> { o.category = inline != null ? inline : (i + 1 < args.length ? args[++i] : null); }
                case "--district", "--distrito" -> { o.district = inline != null ? inline : (i + 1 < args.length ? args[++i] : null); }
                case "--party", "--partido" -> { o.party = inline != null ? inline : (i + 1 < args.length ? args[++i] : null); }
                case "--area" -> { o.area = inline != null ? inline : (i + 1 < args.length ? args[++i] : null); }
                case "--limit" -> {
                    String v = inline != null ? inline : (i + 1 < args.length ? args[++i] : null);
                    try { o.limit = v == null ? null : Integer.parseInt(v); } catch (NumberFormatException e) { o.limit = null; }
                }
                case "--data-dir" -> { o.dataDir = inline != null ? inline : (i + 1 < args.length ? args[++i] : null); }
                default -> {
                    if (a.startsWith("-") && !a.equals("-")) System.err.println("Opción desconocida: " + a);
                    else o.pos.add(args[i]);
                }
            }
        }
        return o;
    }

    static String resolveLang(String l) {
        l = l == null ? "es" : l.toLowerCase(Locale.ROOT);
        if (l.startsWith("es")) return "es";
        if (l.startsWith("en")) return "en";
        if (l.startsWith("eu")) return "eu";
        if (l.startsWith("ast") || l.startsWith("ba")) return "ast";
        return "es";
    }

    // ------------------------------------------------------------ búsqueda
    static String fields(Contact c) {
        return norm(String.join(" ", c.name(), c.category(), c.district(), c.address(), c.city(),
                c.phone(), c.phone2(), c.email(), c.email2(), c.web(), c.hours(), c.responsible(),
                c.description(), c.id()));
    }

    static String fields(Person p) {
        return norm(String.join(" ", p.name(), p.role(), p.party(), p.area(), p.email(), p.email2(),
                p.phone(), p.description(), p.id()));
    }

    static boolean matches(List<String> terms, String haystack) {
        for (String term : terms) if (!haystack.contains(norm(term))) return false;
        return true;
    }

    // ------------------------------------------------------------- salida
    public static void main(String[] args) {
        Opt o = parse(args);
        o.lang = resolveLang(o.lang);
        String L = o.lang;
        if (o.help) { help(L); return; }
        if (o.version) { System.out.println("Alcobendas Contactos " + VERSION); return; }

        try { loadData(o.dataDir); }
        catch (IOException e) { System.err.println("Error cargando datos: " + e.getMessage()); System.exit(1); }

        String cmd = o.pos.isEmpty() ? "help" : o.pos.get(0).toLowerCase(Locale.ROOT);
        List<String> rest = o.pos.size() > 1 ? o.pos.subList(1, o.pos.size()) : List.of();

        switch (cmd) {
            case "help", "ayuda", "laguntza" -> help(L);
            case "version", "bertsioa" -> System.out.println("Alcobendas Contactos " + VERSION);
            case "search", "buscar", "bilatu", "guetar" -> search(o, rest, L);
            case "list", "contacts", "contactos", "kontaktuak", "listar", "zerrendatu" -> list(o, L);
            case "show", "contact", "ver", "fitxa", "mostrar" -> showContact(o, rest, L);
            case "people", "personas", "pertsonak", "persones" -> peopleCmd(o, L);
            case "person", "persona" -> showPerson(o, rest, L);
            case "sources", "fuentes", "iturriak", "fontes" -> sourcesCmd(o, L);
            case "stats", "estadisticas", "estatistikak", "estadístiques" -> stats(o, L);
            case "check-sources", "comprobar-fuentes", "egiaztatu" -> checkSources(o, L);
            default -> {
                System.err.println(t(L, "unknown") + ": " + cmd);
                System.err.println(t(L, "usage") + ": alcobendas <search|list|show|people|person|sources|stats|check-sources> [opciones]");
                System.exit(2);
            }
        }
    }

    static void search(Opt o, List<String> rest, String L) {
        if (rest.isEmpty()) { System.err.println(t(L, "need_query")); System.exit(2); }
        List<String> terms = rest.stream().filter(r -> !r.startsWith("-")).toList();
        List<Contact> res = contacts.stream()
                .filter(c -> terms.isEmpty() || matches(terms, fields(c)))
                .filter(c -> o.category == null || norm(c.category()).contains(norm(o.category)))
                .filter(c -> o.district == null || norm(c.district()).contains(norm(o.district)))
                .collect(Collectors.toList());
        if (o.limit != null) res = res.stream().limit(o.limit).toList();
        System.err.println(t(L, "results_for") + " \"" + String.join(" ", terms) + "\": " + res.size() + " " + t(L, "results"));
        outputContacts(res, o.format, L);
    }

    static void list(Opt o, String L) {
        List<Contact> res = contacts.stream()
                .filter(c -> o.category == null || norm(c.category()).contains(norm(o.category)))
                .filter(c -> o.district == null || norm(c.district()).contains(norm(o.district)))
                .collect(Collectors.toList());
        if (o.limit != null) res = res.stream().limit(o.limit).toList();
        System.err.println(res.size() + " " + t(L, "results"));
        outputContacts(res, o.format, L);
    }

    static void showContact(Opt o, List<String> rest, String L) {
        if (rest.isEmpty()) { System.err.println(t(L, "usage") + ": alcobendas show <id>"); System.exit(2); }
        String id = norm(rest.get(0));
        Contact c = contacts.stream().filter(x -> norm(x.id()).equals(id)).findFirst().orElse(null);
        if (c == null) { System.err.println(t(L, "not_found") + ": " + rest.get(0)); System.exit(3); }
        if (o.format.equals("json")) { System.out.println(contactJson(c)); return; }
        printDetail(new String[][]{
                {t(L, "id"), c.id()}, {t(L, "name"), c.name()}, {t(L, "category"), c.category()},
                {t(L, "district"), c.district()}, {t(L, "address"), c.address()}, {t(L, "postal"), c.postalCode()},
                {t(L, "city"), c.city()}, {t(L, "phone"), c.phone()}, {t(L, "phone2"), c.phone2()},
                {t(L, "email"), c.email()}, {t(L, "email2"), c.email2()}, {t(L, "web"), c.web()},
                {t(L, "hours"), c.hours()}, {t(L, "responsible"), c.responsible()},
                {t(L, "description"), c.description()}, {t(L, "source"), c.source()}});
    }

    static void peopleCmd(Opt o, String L) {
        List<Person> res = people.stream()
                .filter(p -> o.party == null || norm(p.party()).contains(norm(o.party)))
                .filter(p -> o.area == null || norm(p.area()).contains(norm(o.area)))
                .collect(Collectors.toList());
        if (o.limit != null) res = res.stream().limit(o.limit).toList();
        System.err.println(res.size() + " " + t(L, "people"));
        switch (o.format) {
            case "json" -> System.out.println(peopleJson(res));
            case "csv" -> {
                System.out.println("id,name,role,party,area,email,email2,phone,description,source");
                for (Person p : res) System.out.println(String.join(",", esc(p.id()), esc(p.name()), esc(p.role()),
                        esc(p.party()), esc(p.area()), esc(p.email()), esc(p.email2()), esc(p.phone()),
                        esc(p.description()), esc(p.source())));
            }
            default -> peopleTable(res, L);
        }
    }

    static void showPerson(Opt o, List<String> rest, String L) {
        if (rest.isEmpty()) { System.err.println(t(L, "usage") + ": alcobendas person <id>"); System.exit(2); }
        String id = norm(rest.get(0));
        Person p = people.stream().filter(x -> norm(x.id()).equals(id)).findFirst().orElse(null);
        if (p == null) { System.err.println(t(L, "not_found") + ": " + rest.get(0)); System.exit(3); }
        if (o.format.equals("json")) { System.out.println(personJson(p)); return; }
        printDetail(new String[][]{
                {t(L, "id"), p.id()}, {t(L, "name"), p.name()}, {t(L, "role"), p.role()},
                {t(L, "party"), p.party()}, {t(L, "area"), p.area()}, {t(L, "phone"), p.phone()},
                {t(L, "email"), p.email()}, {t(L, "email2"), p.email2()},
                {t(L, "description"), p.description()}, {t(L, "source"), p.source()}});
    }

    static void sourcesCmd(Opt o, String L) {
        switch (o.format) {
            case "json" -> System.out.println(sourcesJson(sources));
            case "csv" -> {
                System.out.println("id,title,url,category,notes");
                for (Source s : sources) System.out.println(String.join(",", esc(s.id()), esc(s.title()),
                        esc(s.url()), esc(s.category()), esc(s.notes())));
            }
            default -> {
                System.out.println(t(L, "sources_title") + " (" + sources.size() + ")");
                System.out.println("-".repeat(100));
                for (Source s : sources) {
                    System.out.println(pad(s.id(), 22) + " " + s.title());
                    System.out.println(" ".repeat(22) + " " + s.url());
                }
            }
        }
    }

    static void stats(Opt o, String L) {
        System.out.println(t(L, "stats_title"));
        System.out.println("=".repeat(46));
        System.out.println(t(L, "data_updated"));
        System.out.println();
        if (o.format.equals("json")) {
            System.out.println("{\n  \"contacts\": " + contacts.size() + ",\n  \"people\": " + people.size()
                    + ",\n  \"sources\": " + sources.size() + ",\n  \"by_category\": "
                    + groupJson(contacts.stream().map(Contact::category).toList())
                    + ",\n  \"by_district\": " + groupJson(contacts.stream().map(Contact::district).toList())
                    + ",\n  \"by_party\": " + groupJson(people.stream().map(Person::party).toList())
                    + ",\n  \"by_area\": " + groupJson(people.stream().map(Person::area).toList()) + "\n}");
            return;
        }
        System.out.println(t(L, "total") + ": " + contacts.size() + " " + t(L, "contacts") + " · "
                + people.size() + " " + t(L, "people") + " · " + sources.size() + " " + t(L, "sources"));
        System.out.println();
        printGroup(t(L, "by_category"), contacts.stream().map(Contact::category).toList());
        printGroup(t(L, "by_district"), contacts.stream().map(Contact::district).toList());
        printGroup(t(L, "by_party"), people.stream().map(Person::party).toList());
        printGroup(t(L, "by_area"), people.stream().map(Person::area).toList());
    }

    static Map<String, Long> group(List<String> values) {
        return values.stream().collect(Collectors.groupingBy(v -> v == null || v.isBlank() ? "(sin dato)" : v,
                Collectors.counting()));
    }

    static void printGroup(String title, List<String> values) {
        System.out.println(title);
        group(values).entrySet().stream()
                .sorted(Map.Entry.<String, Long>comparingByValue().reversed().thenComparing(Map.Entry.comparingByKey()))
                .forEach(e -> System.out.printf("  %4d  %s%n", e.getValue(), e.getKey()));
        System.out.println();
    }

    static void checkSources(Opt o, String L) {
        System.out.println(t(L, "checking") + " (" + sources.size() + ")...");
        HttpClient http = HttpClient.newBuilder()
                .connectTimeout(Duration.ofSeconds(15))
                .followRedirects(HttpClient.Redirect.NORMAL)
                .build();
        ExecutorService pool = Executors.newFixedThreadPool(4);
        List<Future<String[]>> futures = new ArrayList<>();
        for (Source s : sources) {
            futures.add(pool.submit(() -> {
                try {
                    HttpRequest req = HttpRequest.newBuilder(URI.create(s.url()))
                            .timeout(Duration.ofSeconds(20))
                            .header("User-Agent", "Mozilla/5.0 (compatible; AytovalContactos/1.0)")
                            .header("Accept", "text/html,application/xhtml+xml")
                            .GET().build();
                    HttpResponse<Void> resp = http.send(req, HttpResponse.BodyHandlers.discarding());
                    int code = resp.statusCode();
                    return new String[]{s.id(), s.url(), String.valueOf(code), (code >= 200 && code < 400) ? "OK" : "FAIL"};
                } catch (Exception e) {
                    return new String[]{s.id(), s.url(), "0", "FAIL"};
                }
            }));
        }
        int ok = 0;
        List<String[]> results = new ArrayList<>();
        for (Future<String[]> f : futures) {
            try { String[] r = f.get(); results.add(r); if (r[3].equals("OK")) ok++; }
            catch (Exception e) { /* ignorado */ }
        }
        pool.shutdown();
        results.sort(Comparator.comparing(r -> r[0]));
        if (o.format.equals("json")) {
            System.out.println(results.stream().map(r -> "  {\"id\": \"" + jsonEsc(r[0]) + "\", \"url\": \""
                    + jsonEsc(r[1]) + "\", \"status\": " + r[2] + ", \"ok\": " + r[3].equals("OK") + "}")
                    .collect(Collectors.joining(",\n", "[\n", "\n]")));
        } else {
            for (String[] r : results)
                System.out.printf("[%-4s] %3s  %-22s %s%n", r[3], r[2], r[0], r[1]);
        }
        System.out.println();
        System.out.println(t(L, "check_summary") + ": " + ok + "/" + results.size() + " "
                + t(L, "reachable").toLowerCase(Locale.ROOT));
        if (ok != results.size()) System.exit(1);
    }

    // ------------------------------------------------------- tablas / detalle
    static void outputContacts(List<Contact> res, String format, String L) {
        switch (format) {
            case "json" -> System.out.println(contactsJson(res));
            case "csv" -> {
                System.out.println("id,name,category,district,address,postal_code,city,phone,phone2,email,email2,web,hours,responsible,description,source");
                for (Contact c : res) System.out.println(String.join(",", esc(c.id()), esc(c.name()), esc(c.category()),
                        esc(c.district()), esc(c.address()), esc(c.postalCode()), esc(c.city()), esc(c.phone()),
                        esc(c.phone2()), esc(c.email()), esc(c.email2()), esc(c.web()), esc(c.hours()),
                        esc(c.responsible()), esc(c.description()), esc(c.source())));
            }
            default -> contactsTable(res, L);
        }
    }

    static void contactsTable(List<Contact> res, String L) {
        if (res.isEmpty()) { System.out.println(t(L, "no_results")); return; }
        String[] headers = {t(L, "id"), t(L, "name"), t(L, "category"), t(L, "phone"), t(L, "email")};
        List<String[]> rows = res.stream().map(c -> new String[]{c.id(), trunc(c.name(), 46),
                trunc(c.category(), 22), c.phone(), !c.email().isEmpty() ? c.email() : c.email2()}).toList();
        printTable(headers, rows, 48);
    }

    static void peopleTable(List<Person> res, String L) {
        if (res.isEmpty()) { System.out.println(t(L, "no_results")); return; }
        String[] headers = {t(L, "id"), t(L, "name"), t(L, "party"), t(L, "role"), t(L, "email")};
        List<String[]> rows = res.stream().map(p -> new String[]{p.id(), trunc(p.name(), 38),
                trunc(p.party(), 32), trunc(p.role(), 52), p.email()}).toList();
        printTable(headers, rows, 54);
    }

    static void printTable(String[] headers, List<String[]> rows, int cap) {
        int n = headers.length;
        int[] w = new int[n];
        for (int i = 0; i < n; i++) {
            int max = headers[i].length();
            for (String[] r : rows) max = Math.max(max, r[i].length());
            w[i] = Math.min(cap, max);
        }
        System.out.println(joinRow(headers, w));
        String[] sep = new String[n];
        Arrays.fill(sep, "");
        for (int i = 0; i < n; i++) sep[i] = "-".repeat(w[i]);
        System.out.println(joinRow(sep, w));
        for (String[] r : rows) System.out.println(joinRow(r, w));
    }

    static String joinRow(String[] r, int[] w) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < r.length; i++) {
            if (i > 0) sb.append("  ");
            sb.append(pad(r[i], w[i]));
        }
        return sb.toString();
    }

    static String pad(String s, int n) {
        s = s == null ? "" : s;
        if (s.length() >= n) return s.substring(0, n);
        return s + " ".repeat(n - s.length());
    }

    static String trunc(String s, int max) {
        if (s == null || s.isEmpty()) return "";
        return s.length() <= max ? s : s.substring(0, max - 1) + "…";
    }

    static void printDetail(String[][] rows) {
        for (String[] r : rows) if (r[1] != null && !r[1].isBlank())
            System.out.printf("%-14s: %s%n", r[0], r[1]);
    }

    // ------------------------------------------------------------- JSON/CSV
    static String esc(String v) {
        v = v == null ? "" : v;
        if (v.contains(",") || v.contains("\"") || v.contains("\n") || v.contains("\r"))
            return "\"" + v.replace("\"", "\"\"") + "\"";
        return v;
    }

    static String jsonEsc(String v) {
        if (v == null) return "";
        StringBuilder sb = new StringBuilder();
        for (char c : v.toCharArray()) {
            switch (c) {
                case '"' -> sb.append("\\\"");
                case '\\' -> sb.append("\\\\");
                case '\n' -> sb.append("\\n");
                case '\r' -> sb.append("\\r");
                case '\t' -> sb.append("\\t");
                default -> {
                    if (c < 0x20) sb.append(String.format("\\u%04x", (int) c));
                    else sb.append(c);
                }
            }
        }
        return sb.toString();
    }

    static String contactJson(Contact c) {
        return "{\n" + jf("id", c.id()) + ",\n" + jf("name", c.name()) + ",\n" + jf("category", c.category())
                + ",\n" + jf("district", c.district()) + ",\n" + jf("address", c.address()) + ",\n"
                + jf("postal_code", c.postalCode()) + ",\n" + jf("city", c.city()) + ",\n"
                + jf("phone", c.phone()) + ",\n" + jf("phone2", c.phone2()) + ",\n" + jf("email", c.email())
                + ",\n" + jf("email2", c.email2()) + ",\n" + jf("web", c.web()) + ",\n" + jf("hours", c.hours())
                + ",\n" + jf("responsible", c.responsible()) + ",\n" + jf("description", c.description())
                + ",\n" + jf("source", c.source()) + "\n}";
    }

    static String personJson(Person p) {
        return "{\n" + jf("id", p.id()) + ",\n" + jf("name", p.name()) + ",\n" + jf("role", p.role())
                + ",\n" + jf("party", p.party()) + ",\n" + jf("area", p.area()) + ",\n" + jf("email", p.email())
                + ",\n" + jf("email2", p.email2()) + ",\n" + jf("phone", p.phone()) + ",\n"
                + jf("description", p.description()) + ",\n" + jf("source", p.source()) + "\n}";
    }

    static String jf(String k, String v) { return "  \"" + k + "\": \"" + jsonEsc(v) + "\""; }

    static String contactsJson(List<Contact> res) {
        return res.stream().map(c -> indent(contactJson(c))).collect(Collectors.joining(",\n", "[\n", "\n]"));
    }

    static String peopleJson(List<Person> res) {
        return res.stream().map(p -> indent(personJson(p))).collect(Collectors.joining(",\n", "[\n", "\n]"));
    }

    static String sourcesJson(List<Source> res) {
        List<String> objs = new ArrayList<>();
        for (Source s : res) {
            objs.add("  {\n    \"id\": \"" + jsonEsc(s.id()) + "\",\n    \"title\": \"" + jsonEsc(s.title())
                    + "\",\n    \"url\": \"" + jsonEsc(s.url()) + "\",\n    \"category\": \""
                    + jsonEsc(s.category()) + "\",\n    \"notes\": \"" + jsonEsc(s.notes()) + "\"\n  }");
        }
        return "[\n" + String.join(",\n", objs) + "\n]";
    }

    static String groupJson(List<String> values) {
        return group(values).entrySet().stream()
                .sorted(Map.Entry.<String, Long>comparingByValue().reversed().thenComparing(Map.Entry.comparingByKey()))
                .map(e -> "    \"" + jsonEsc(e.getKey()) + "\": " + e.getValue())
                .collect(Collectors.joining(",\n", "{\n", "\n  }"));
    }

    static String indent(String s) {
        return s.lines().map(l -> "  " + l).collect(Collectors.joining("\n"));
    }

    // ---------------------------------------------------------------- ayuda
    static void help(String L) {
        System.out.println("Alcobendas Contactos " + VERSION);
        System.out.println(t(L, "help_intro"));
        System.out.println();
        System.out.println(t(L, "usage") + ":");
        System.out.println("  alcobendas <comando> [opciones]");
        System.out.println();
        System.out.println(t(L, "commands") + ":");
        switch (L) {
            case "en" -> {
                System.out.println("  search <term> [--category X] [--district Y]      Full-text search");
                System.out.println("  list [--category X] [--district Y]               List contacts");
                System.out.println("  show <id>                                        Contact details");
                System.out.println("  people [--party X] [--area Y]                    Municipal councillors");
                System.out.println("  person <id>                                      Councillor details");
                System.out.println("  sources                                          Official sources");
                System.out.println("  stats                                            Directory statistics");
                System.out.println("  check-sources                                    Check official URLs");
            }
            case "eu" -> {
                System.out.println("  search <terminoa> [--category X] [--district Y]  Testu osoan bilatu");
                System.out.println("  list [--category X] [--district Y]               Kontaktuak zerrendatu");
                System.out.println("  show <id>                                        Kontaktuaren fitxa");
                System.out.println("  people [--party X] [--area Y]                    Udal zinegotziak");
                System.out.println("  person <id>                                      Zinegotziaren fitxa");
                System.out.println("  sources                                          Iturri ofizialak");
                System.out.println("  stats                                            Direktorioaren estatistikak");
                System.out.println("  check-sources                                    URL ofizialak egiaztatu");
            }
            case "ast" -> {
                System.out.println("  search <términu> [--category X] [--district Y]   Gueta de testu completu");
                System.out.println("  list [--category X] [--district Y]               Llista de contactos");
                System.out.println("  show <id>                                        Ficha d'un contactu");
                System.out.println("  people [--party X] [--area Y]                    Conceyales de la corporación");
                System.out.println("  person <id>                                      Ficha d'un conceyal");
                System.out.println("  sources                                          Fontes oficiales");
                System.out.println("  stats                                            Estadístiques del direutoriu");
                System.out.println("  check-sources                                    Comprueba les URLs oficiales");
            }
            default -> {
                System.out.println("  search <término> [--category X] [--district Y]   Búsqueda de texto completo");
                System.out.println("  list [--category X] [--district Y]               Lista de contactos");
                System.out.println("  show <id>                                        Ficha de un contacto");
                System.out.println("  people [--party X] [--area Y]                    Concejales de la corporación");
                System.out.println("  person <id>                                      Ficha de un concejal");
                System.out.println("  sources                                          Fuentes oficiales");
                System.out.println("  stats                                            Estadísticas del directorio");
                System.out.println("  check-sources                                    Comprueba las URLs oficiales");
            }
        }
        System.out.println();
        System.out.println(t(L, "options") + ":");
        System.out.println("  --lang, --idioma es|en|eu|ast    Idioma de la interfaz (por defecto es)");
        System.out.println("  --json | --csv | --table          Formato de salida (por defecto table)");
        System.out.println("  --category, --categoria <texto>  Filtrar por categoría");
        System.out.println("  --district, --distrito <texto>   Filtrar por distrito");
        System.out.println("  --party, --partido <texto>       Filtrar personas por partido");
        System.out.println("  --area <texto>                   Filtrar personas por área");
        System.out.println("  --limit <n>                      Limitar el número de resultados");
        System.out.println("  --data-dir <ruta>                Cargar CSV externos (contacts/people/sources)");
        System.out.println("  -h, --help                       Esta ayuda");
        System.out.println("  -V, --version                    Versión");
        System.out.println();
        System.out.println(t(L, "examples") + ":");
        System.out.println("  alcobendas search sac");
        System.out.println("  alcobendas search cultura --district Norte");
        System.out.println("  alcobendas list --category Seguridad --json");
        System.out.println("  alcobendas show policia-central");
        System.out.println("  alcobendas people --party PSOE");
        System.out.println("  alcobendas person rocio-garcia");
        System.out.println("  alcobendas check-sources --lang en");
    }
}
