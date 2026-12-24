namespace HandballManager.Engine2D;

/// <summary>
/// What the two sides wear on the 2D court. The colours come from each club's logo (see
/// tools/kit_colours.py); a clash is settled the way a referee settles it, by sending the away
/// side out in its second kit.
/// </summary>
public static partial class KitColours
{
    /// <summary>
    /// Hand corrections, keyed like the generated table ("Country/logo.png"), for the clubs whose
    /// badge is not in the colours they play in. These win over the logo.
    /// </summary>
    private static readonly Dictionary<string, (string Primary, string Secondary)> Overrides = new(StringComparer.OrdinalIgnoreCase)
    {
        // Partizan's crest carries a red star and flame, which the reader takes for the club's
        // colour; Partizan play in black and white.
        ["Serbia/partizan.png"] = ("#111111", "#FFFFFF"),
        // Oviedo's and Pozuelo's crests are white and grey line art on transparency, so the
        // reader calls both clubs white. Oviedo play in dark blue (the 40th-anniversary kit
        // restored "the traditional darker blue"), Pozuelo in red and white.
        ["Spain/oviedo.png"] = ("#1B2F6B", "#FFFFFF"),
        ["Spain/pozuelo.png"] = ("#C8102E", "#FFFFFF"),
        // Naisa's crest is a white figure outlined in yellow on transparency, so the reader lands
        // on a washed-out cream. Yellow with a dark second kit is what the crest says.
        ["Serbia/zrk_naisa.png"] = ("#F2E300", "#1A1A4E"),
        // Mladost's second colour came out pink from the red-and-white border's anti-aliasing.
        ["Serbia/mladost.png"] = ("#EC1F2A", "#FFFFFF"),
        // The same anti-aliasing turned Atzgersdorf's and Dornbirn's white into pink.
        ["Austria/wat_atzgersdorf.png"] = ("#E11E24", "#FFFFFF"),
        ["Austria/dornbirn.png"] = ("#932929", "#FFFFFF"),
        // Austria's men: the reader takes Hard's black band for maroon, Linz's white fan for the kit and Krems' lettering over its
        // yellow and red (the club colours the league site gives); the Lipizzanerheimat's two blues cannot carry a number.
        ["Austria/alpla_hc_hard.png"] = ("#C0102E", "#FFFFFF"),
        ["Austria/hc_linz.png"] = ("#0067B1", "#FFFFFF"),
        ["Austria/uhk_krems.png"] = ("#FFD100", "#E30613"),
        ["Austria/hsg_lipizzanerheimat.png"] = ("#00A4D3", "#FFFFFF"),
        // Târgu Mureș's crest sits on an opaque white disc, so the reader picks white; the club is navy and red.
        ["Romania/targumures.png"] = ("#194280", "#C41230"),
        // The men's: Politehnica Timișoara's crest is white line art and the club are the violet-and-whites; Steaua's second colour
        // came out a pale blue though they play in red and blue; Minaur's orange border reads washed out through its anti-aliasing.
        ["Romania/scm_politehnica_timisoara.png"] = ("#5B2A86", "#FFFFFF"),
        ["Romania/csa_steaua_bucuresti.png"] = ("#025095", "#D8232A"),
        ["Romania/minaur_baia_mare_men.png"] = ("#FF6A13", "#111111"),
        // Benfica's crest is mostly the gold eagle and wheel, so the reader lands on beige;
        // Benfica play in red and white.
        ["Portugal/benfica.png"] = ("#E3001B", "#FFFFFF"),
        // Feirense's crest is a white shield with a blue border and yellow trim; the club play in blue and white.
        ["Portugal/feirense.png"] = ("#1B5BB5", "#FFFFFF"),
        // The men's: Porto's crown and arms dull the second colour to brown and Porto play blue and white; Marítimo's wheel reads
        // maroon and cream, the men's team plays red and green.
        ["Portugal/fc_porto.png"] = ("#00529F", "#FFFFFF"),
        ["Portugal/maritimo_madeira.png"] = ("#C8102E", "#046A38"),
        // Croatia's men: Karlovac's navy disc gives a grey second colour for its white lettering, Rudar's yellow net reads olive
        // through its anti-aliasing, and Spačva's white on yellow would leave the numbers unreadable (the crest's green).
        ["Croatia/hrk_karlovac.png"] = ("#151C36", "#FFFFFF"),
        ["Croatia/rk_rudar_rude.png"] = ("#1E8A4C", "#FFD91A"),
        ["Croatia/rk_spacva_vinkovci.png"] = ("#FBC734", "#1E7A3C"),
        // Westlandia's crest is white lettering and a green bowl; handbalinside calls the team "de groen-zwarten".
        ["Netherlands/westlandia.png"] = ("#55AB26", "#111111"),
        // The crests read grey or brown; the OXE roster gives the clubs' colours as yellow and
        // blue (Kamatero), white, blue and green (Nea Ionia) and red and blue (Panellinios).
        ["Greece/gas_kamaterou.png"] = ("#FFD200", "#1F3C88"),
        ["Greece/ofn_ionias.png"] = ("#1D4E9E", "#FFFFFF"),
        ["Greece/panellinios.png"] = ("#C8102E", "#0F1552"),
        // The men's: Zafeirakis reads brown; the rosters article gives orange and blue.
        ["Greece/zafeirakis_naousas.png"] = ("#F26A21", "#1F3C88"),
        // Iceland: Fram's crest is gold on blue but the team plays in blue, and Haukar's badge
        // is mostly blue while the club is the red of Hafnarfjörður.
        ["Iceland/fram.png"] = ("#175DA2", "#FFFFFF"),
        ["Iceland/haukar.png"] = ("#D14434", "#FFFFFF"),
        // Montenegro's men: the reader takes Budućnost's navy outline over its sky blue, washes Lovćen's red out against its white
        // disc, and reads Partizan Tivat's yellow as khaki (the crest is yellow and blue).
        ["Montenegro/buducnost_men.png"] = ("#3797D6", "#FFFFFF"),
        ["Montenegro/lovcen_cetinje.png"] = ("#AA0700", "#FFFFFF"),
        ["Montenegro/partizan_tivat.png"] = ("#F5E700", "#26357A"),
        // Türkiye's men: the reader takes Beşiktaş's red flag over its black and white, and Giresunspor's grey gloss over its white.
        ["Turkey/besiktas_men.png"] = ("#111111", "#FFFFFF"),
        ["Turkey/giresunspor_men.png"] = ("#1A4B1A", "#FFFFFF"),
        // Men's crests where the reader caught a white plate (Butel, Karlskrona, Stäfa), an ornament, wreath or ball
        // (Šamot, Hammarby, Vardar, Víkingur) or anti-aliasing instead of the colours the badge is plainly in.
        ["NorthMacedonia/butel_skopje_men.png"] = ("#111111", "#D8232A"),
        ["NorthMacedonia/vardar_1961_men.png"] = ("#D8141C", "#111111"),
        ["NorthMacedonia/eurofarm_pelister_2_men.png"] = ("#00A650", "#FFFFFF"),
        ["Norway/bergsoy_men.png"] = ("#EC1C24", "#FFFFFF"),
        ["Norway/viking_tif_men.png"] = ("#111111", "#FFFFFF"),
        ["Serbia/samot_65.png"] = ("#105BA2", "#FFFFFF"),
        ["Serbia/metaloplastika.png"] = ("#2E3093", "#FFFFFF"),
        ["Sweden/hammarby_if_men.png"] = ("#1E7A3C", "#FFFFFF"),
        ["Sweden/hf_karlskrona_men.png"] = ("#F2A900", "#2B2B2B"),
        ["Sweden/hk_malmo_men.png"] = ("#C8102E", "#FFFFFF"),
        ["Sweden/skanela_if_men.png"] = ("#B50A34", "#FFFFFF"),
        ["Switzerland/handball_staefa_men.png"] = ("#F5D000", "#111111"),
        ["Iceland/vikingur.png"] = ("#C8102E", "#111111"),
    };

    private const string DefaultPrimary = "#3355AA";
    private const string DefaultSecondary = "#FFFFFF";

    /// <summary>Keeper shirts: loud, and chosen to stand apart from both outfield kits.</summary>
    private static readonly string[] KeeperPalette = ["#C6FF00", "#FF8F00", "#00E5FF", "#E040FB", "#FFEA00", "#FF1744"];

    public sealed record Kit(string Shirt, string Number);

    public sealed record MatchKits(Kit Home, Kit Away, Kit HomeKeeper, Kit AwayKeeper);

    public static (string Primary, string Secondary) For(string? logoPath)
    {
        if (string.IsNullOrWhiteSpace(logoPath)) return (DefaultPrimary, DefaultSecondary);
        if (Overrides.TryGetValue(logoPath, out var o) || FromLogos.TryGetValue(logoPath, out o)) return o;

        // Some logo paths are stored without their country folder; match on the file alone.
        string file = Path.GetFileName(logoPath);
        foreach (var (key, value) in Overrides) if (Path.GetFileName(key).Equals(file, StringComparison.OrdinalIgnoreCase)) return value;
        foreach (var (key, value) in FromLogos) if (Path.GetFileName(key).Equals(file, StringComparison.OrdinalIgnoreCase)) return value;
        return (DefaultPrimary, DefaultSecondary);
    }

    /// <summary>The four kits for a match: home in first colours, away in whichever does not clash.</summary>
    public static MatchKits Resolve(string? homeLogo, string? awayLogo)
    {
        var (hp, _) = For(homeLogo);
        var (ap, asec) = For(awayLogo);

        string away = ap;
        if (Distance(hp, ap) < ClashDistance)
        {
            away = Distance(hp, asec) >= ClashDistance ? asec
                 : Distance(hp, "#FFFFFF") > Distance(hp, "#1A1A2E") ? "#FFFFFF" : "#1A1A2E";
        }

        var homeKeeper = KeeperPalette.OrderByDescending(k => Math.Min(Distance(k, hp), Distance(k, away))).First();
        var awayKeeper = KeeperPalette.Where(k => k != homeKeeper)
            .OrderByDescending(k => Math.Min(Math.Min(Distance(k, hp), Distance(k, away)), Distance(k, homeKeeper))).First();

        return new MatchKits(Dress(hp), Dress(away), Dress(homeKeeper), Dress(awayKeeper));
    }

    /// <summary>How far apart two colours must be to tell the sides apart at a glance, in weighted RGB.</summary>
    private const double ClashDistance = 60;

    private static Kit Dress(string shirt) => new(shirt, Luminance(shirt) > 0.55 ? "#111111" : "#FFFFFF");

    private static (int R, int G, int B) Rgb(string hex)
    {
        hex = hex.TrimStart('#');
        return (Convert.ToInt32(hex[..2], 16), Convert.ToInt32(hex[2..4], 16), Convert.ToInt32(hex[4..6], 16));
    }

    /// <summary>A "redmean" colour distance: cheap, and much closer to what the eye sees than plain RGB.</summary>
    public static double Distance(string a, string b)
    {
        var (r1, g1, b1) = Rgb(a);
        var (r2, g2, b2) = Rgb(b);
        double rm = (r1 + r2) / 2.0;
        int dr = r1 - r2, dg = g1 - g2, db = b1 - b2;
        return Math.Sqrt((2 + rm / 256) * dr * dr + 4 * dg * dg + (2 + (255 - rm) / 256) * db * db) / 3.0;
    }

    public static double Luminance(string hex)
    {
        var (r, g, b) = Rgb(hex);
        return (0.299 * r + 0.587 * g + 0.114 * b) / 255.0;
    }
}
