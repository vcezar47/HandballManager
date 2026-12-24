using System.Globalization;

namespace HandballManager.Engine2D;

/// <summary>
/// Three-letter codes for a scoreboard: "BUC", "ESB", "GYŐ".
/// </summary>
/// <remarks>
/// The game stores no short names, and a broadcast board has room for three letters, so they are
/// made from the club's name: the first word of three letters or more left once the club-type
/// words (HC, CSM, Håndbold, ŽRK and the rest) are taken out, which is nearly always the town.
/// Clubs known by something else, or carrying a sponsor's name in front of their town, are listed
/// by hand. Two clubs from the same town would still collide, so <see cref="ForMatch"/> keeps the
/// two codes of a match apart.
/// </remarks>
public static class TeamCodes
{
    /// <summary>Clubs whose code is not the first letters of their first word.</summary>
    /// <remarks>
    /// Mostly clubs with a sponsor's name in front of their town — Spain's and Poland's above all
    /// — where the first word is the sponsor's, and two clubs sharing a sponsor (Energa and Enea,
    /// two Madeiras) would otherwise be told apart by guesswork.
    /// </remarks>
    private static readonly Dictionary<string, string> Known = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Borussia Dortmund"] = "BVB",
        ["FTC-Rail Cargo Hungaria"] = "FTC",
        ["Ferencváros"] = "FTC",
        ["MOL Esztergom"] = "ESZ",
        ["Eszterházy SC"] = "EGR", // Eger; the same first letters as Esztergom

        ["Rapid București"] = "RAP",
        ["Dinamo București"] = "DIN",
        ["SCM Universitatea Craiova"] = "CRA",
        ["Brest Bretagne Handball"] = "BRE",
        ["Paris 92"] = "P92",
        ["ESBF Besançon"] = "BES",
        ["JDA Bourgogne Dijon Handball"] = "DIJ",
        ["OGC Nice Côte d'Azur Handball"] = "NIC",
        ["Thüringer HC"] = "THC",
        // The men's Bundesliga. Frisch Auf Göppingen's code is the women's entry above: same club.
        ["Füchse Berlin"] = "BER",
        ["Bergischer HC"] = "BHC",
        ["THW Kiel"] = "KIE",
        ["TBV Lemgo"] = "LEM",
        ["TVB Stuttgart"] = "STU",
        ["HBW Balingen-Weilstetten"] = "BAL",
        ["ThSV Eisenach"] = "EIS",
        ["SG BBM Bietigheim"] = "BIE",
        ["Rhein-Neckar Löwen"] = "RNL",
        ["FRISCH AUF Göppingen"] = "GÖP",
        // The men's Liga ASOBAL: the first word is mostly a sponsor's, so the codes are written out.
        ["FC Barcelona"] = "BAR",
        ["Irudek Bidasoa Irún"] = "BID",
        ["BM Logroño La Rioja"] = "LOG",
        ["Fraikin BM Granollers"] = "GRA",
        // Hungary's men. Ferencváros's code is the women's entry above: same club.
        ["ONE Veszprém HC"] = "VES",
        ["OTP Bank-PICK Szeged"] = "SZE",
        // Romania's men: the club names start with the municipal prefixes CS, CSM, CSU and HC. CSM București is the women's entry's club.
        ["CS Dinamo București"] = "DIN",
        ["HC Buzău"] = "BUZ",
        ["AHC Potaissa Turda"] = "TUR",
        ["SCM Politehnica Timișoara"] = "POL",
        ["CS Minaur Baia Mare"] = "MIN",
        ["CSM Constanța"] = "CON",
        ["CSM Vaslui"] = "VAS",
        ["CSU Suceava"] = "SUC",
        ["CS Universitatea Cluj"] = "UCJ",
        ["CSA Steaua București"] = "STE",
        ["CSO Teutonii Ghimbav"] = "TEU",
        // Poland's men.
        ["Industria Kielce"] = "KIE",
        ["ORLEN Wisła Płock"] = "WIS",
        ["PGE Wybrzeże Gdańsk"] = "GDA",
        ["REBUD KPR Ostrovia Ostrów Wlkp."] = "OST",
        ["NETLAND MKS Kalisz"] = "KAL",
        ["KGHM Chrobry Głogów"] = "CHR",
        ["Energa Bank PBS MMTS Kwidzyn"] = "KWI",
        ["Handball Stal Mielec"] = "MIE",
        ["COROTOP Gwardia Opole"] = "GWA",
        ["Zepter KPR Legionowo"] = "LEG",
        ["Piotrkowianin Piotrków Trybunalski"] = "PIO",
        ["WKS Śląsk Wrocław"] = "WRO",
        ["MOL Tatabánya KC"] = "TAT",
        ["ETO University HT"] = "ETO",
        ["Balatonfüredi KSE"] = "BFÜ",
        ["PLER-Budapest"] = "PLE",
        ["HE-DO B. Braun Gyöngyös"] = "GYÖ",
        ["Csurgói KK"] = "CSU",
        ["Dabas KC"] = "DAB",
        ["Budai Farkasok-Rév"] = "BFR",
        ["Szigetszentmiklósi KSK"] = "SZI",
        ["LIQUI MOLY NEKA"] = "NEK",
        ["Eger"] = "EGR",
        ["Ferencvárosi TC"] = "FTC",
        // Denmark's men, by the codes the league's own sheets use.
        ["Aalborg Håndbold"] = "AAH",
        ["Skanderborg Aarhus Håndbold"] = "SAH",
        ["Bjerringbro-Silkeborg"] = "BSH",
        ["Mors-Thy Håndbold"] = "MTH",
        ["Ribe-Esbjerg HH"] = "REH",
        ["Fredericia HK"] = "FHK",
        ["Skjern Håndbold"] = "SKH",
        ["Nordsjælland Håndbold"] = "NSH",
        ["Skive fH"] = "SFH",
        ["TMS Ringsted"] = "TMS",
        ["Bathco BM Torrelavega"] = "TOR",
        ["Recoletas Atlético Valladolid"] = "VAL",
        ["Abanca Ademar León"] = "ADE",
        ["BM Caserío Ciudad Real"] = "CRE",
        ["Horneo Eón Alicante"] = "ALI",
        ["Tubos Aranda Villa de Aranda"] = "ARA",
        ["Rebi Balonmano Cuenca"] = "CUE",
        ["Frigoríficos del Morrazo"] = "MOR",
        ["Ángel Ximénez Puente Genil"] = "PGE",
        ["Viveros Herol BM Nava"] = "NAV",
        ["Cajasol Sevilla BM Proin"] = "SEV",
        ["Fertiberia Puerto Sagunto"] = "SAG",
        // The men's Starligue, in the codes the LNH's own calendar uses.
        ["Paris Saint-Germain Handball"] = "PSG",
        ["HBC Nantes"] = "NAN",
        ["Montpellier Handball"] = "MON",
        ["USAM Nîmes Gard"] = "NIM",
        ["Chambéry Savoie Mont-Blanc Handball"] = "CHA",
        ["Fenix Toulouse Handball"] = "TOU",
        ["Limoges Handball"] = "LIM",
        ["Provence Aix Université Club"] = "AIX",
        ["Saint-Raphaël Var Handball"] = "STR",
        ["Dunkerque Handball Grand Littoral"] = "DUN",
        ["Cesson Rennes Métropole Handball"] = "CES",
        ["C' Chartres Métropole Handball"] = "CCH",
        ["Caen Handball"] = "CAE",
        ["Saran Loiret Handball"] = "SAR",
        ["Sélestat Alsace Handball"] = "SEL",
        ["Tremblay Handball"] = "TRE",
        ["ŽRK Z'dežele Celje"] = "CEL",
        ["Energa Start Elbląg"] = "ELB",
        ["Enea MKS Gniezno"] = "GNI",
        ["TAURON Ruch Szczypiorno Kalisz"] = "KAL",
        ["Szczypiorno Kalisz"] = "KAL",          // the 2026/27 name
        ["ELMAS-KPS APR Radom"] = "RAD",
        ["KPR Gminy Kobierzyce"] = "KOB",
        ["Piłka Ręczna Koszalin"] = "KOS",
        ["PGE MKS El-Volt Lublin"] = "LUB",
        ["KRASOŃ MKS Piotrcovia"] = "PIO",
        ["KGHM MKS Zagłębie Lubin"] = "ZAG",
        ["Caja Rural Aula Valladolid"] = "VAL",
        ["Super Amara Bera Bera"] = "BER",
        ["Replasa Beti-Onak"] = "BET",
        ["CICAR Lanzarote Ciudad de Arrecife"] = "LAN",
        ["AtticGo Elche"] = "ELC",
        ["KH-7 BM Granollers"] = "GRA",
        ["Mecalia Atlético Guardés"] = "GUA",
        ["Grafometal Sporting La Rioja"] = "RIO",
        ["Costa del Sol Málaga"] = "MÁL",
        ["Conservas Orbe Zendal Porriño"] = "POR",
        ["Lobas Alimerka Oviedo"] = "OVI",
        ["Soliss Pozuelo de CVA"] = "POZ",
        ["DHK Baník Most"] = "MOS",
        ["DHK Zora Olomouc"] = "OLO",
        ["TJ Sokol Písek"] = "PÍS",
        ["DHC Sokol Poruba"] = "POR",
        ["MŠK Iuventa Michalovce"] = "MIC",
        ["HK Slovan Duslo Šaľa"] = "ŠAĽ",
        ["HC Tatran Stupava"] = "STU",
        ["DHB Rotweiss Thun"] = "THU",
        ["GKL Krems-Langenlois"] = "KRE",
        ["Fortes Venlo"] = "VEN",
        ["E&O"] = "E&O",
        ["OF Nea Ionia"] = "ION",
        ["CS Madeira"] = "CSM",
        ["Madeira SAD"] = "MAD",
        // Croatia's men: MRK and HRK are the club-type words in front of the town.
        ["MRK Sesvete"] = "SES",
        ["MRK Dugo Selo-Polet"] = "DUG",
        ["MRK Trogir"] = "TRO",
        ["MRK Čakovec"] = "ČAK",
        ["HRK Gorica"] = "GOR",
        ["HRK Karlovac"] = "KAR",
        // Sweden's men; where a club also plays in the women's league the code is the women's.
        ["Alingsås HK"] = "AHK",
        ["Amo HK"] = "AMO",
        ["Hammarby IF"] = "HIF",
        ["HF Karlskrona"] = "KRN",
        ["IFK Kristianstad"] = "IFK",
        ["IFK Skövde"] = "SKÖ",
        ["Lugi HF"] = "LUG",
        ["HK Malmö"] = "MAL",
        ["Skånela IF"] = "SKÅ",
        // Slovakia's men.
        ["Tatran Prešov"] = "TAT",
        ["MŠK Považská Bystrica"] = "PBY",
        ["HK Bojnice"] = "BOJ",
        ["HC Sporta Hlohovec"] = "HLO",
        ["ŠKP Bratislava"] = "ŠKP",
        ["MHC Štart Nové Zámky"] = "NZA",
        ["Slovan Modra"] = "MOD",
        ["HC Záhoráci"] = "ZÁH",
        ["HK Košice"] = "KOŠ",
        ["HK Agro Topoľčany"] = "TOP",
        // Czechia's men.
        ["HCB Karviná"] = "KAR",
        ["Talent Plzeň"] = "PLZ",
        ["HC Dukla Praha"] = "DUK",
        ["HC Robe Zubří"] = "ZUB",
        ["HK FCC Město Lovosice"] = "LOV",
        ["Handball Brno"] = "BRN",
        ["Sokol Nové Veselí"] = "NVE",
        ["Pepino Frýdek-Místek"] = "FRM",
        ["HBC Jičín"] = "JIČ",
        ["KH ISMM Kopřivnice"] = "KOP",
        ["HC Zlín"] = "ZLI",
        ["HBC Strakonice 1921"] = "STR",
        // Bosnia and Herzegovina's men: RK, MRK and SRK are club-type words, and Gračanica and Gradačac begin alike.
        ["RK Izviđač"] = "IZV",
        ["RK Borac m:tel"] = "BOR",
        ["MRK Sloga Doboj"] = "SLO",
        ["RK Konjuh Živinice"] = "KON",
        ["RK Gradačac"] = "GRD",
        ["MRK Goražde"] = "GOR",
        ["SRK Zrinjski Mostar"] = "ZRI",
        ["RK Gračanica"] = "GRČ",
        ["RK Bosna Visoko"] = "BOS",
        ["RK Krivaja Zavidovići"] = "KRI",
        ["RK Maglaj"] = "MAG",
        ["RK Vogošća"] = "VOG",
        ["RK Velež Mostar"] = "VEL",
        // Switzerland's men; GC Amicitia shares the women's code.
        ["HC Kriens-Luzern"] = "KRL",
        ["Kadetten Schaffhausen"] = "KAD",
        ["Pfadi Winterthur"] = "PFA",
        ["BSV Bern"] = "BSV",
        ["Wacker Thun"] = "WAC",
        ["TSV St. Otmar St. Gallen"] = "OTM",
        ["RTV 1879 Basel"] = "RTV",
        ["HSC Suhr Aarau"] = "SUA",
        ["Handball Stäfa"] = "STÄ",
        // Slovenia's men: RK, RD, MRK and ŠRD are the club-type words, and two clubs are called Slov-.
        ["RK Celje Pivovarna Laško"] = "CEL",
        ["RD LL Grosist Slovan"] = "SLV",
        ["RK Trimo Trebnje"] = "TRI",
        ["RK Gorenje Velenje"] = "VEL",
        ["RK Slovenj Gradec"] = "SLG",
        ["MRK Krka"] = "KRK",
        ["RD Škofja Loka"] = "LOK",
        ["RK Jeruzalem Ormož"] = "ORM",
        ["RD Riko Ribnica"] = "RIB",
        ["ŠRD Škofljica"] = "ŠKO",
        ["RK Ajdovščina"] = "AJD",
        ["RK SVIŠ Ivančna Gorica"] = "SVI",
        // Serbia's men.
        ["RK Partizan"] = "PAR",
        ["RK Vojvodina"] = "VOJ",
        ["RK Dinamo Pančevo"] = "DIN",
        ["RK Dubočica 54"] = "DUB",
        ["RK Metaloplastika"] = "MET",
        ["RK Crvena zvezda"] = "CZV",
        ["RK Jugović"] = "JUG",
        ["RK Radnički Kragujevac"] = "RAD",
        ["ORK Šamot 65"] = "ŠAM",
        ["SU Lavovi"] = "LAV",
        ["MRK Loznica"] = "LOZ",
        ["RK Železničar Jug"] = "ŽEL",
        // Austria's men.
        ["JAGS Vöslau"] = "JGS",
        ["Alpla HC Hard"] = "HAR",
        ["HC Fivers WAT Margareten"] = "FIV",
        ["SC Ferlach"] = "FER",
        ["UHK Krems"] = "KRE",
        ["Handball Tirol"] = "TIR",
        ["HC Linz AG"] = "LIN",
        ["HSG Lipizzanerheimat"] = "LIP",
        ["BT Füchse Bruck"] = "BTF",
        ["Bregenz Handball"] = "BRE",
        ["HSG Graz"] = "GRA",
        ["MADx WAT Atzgersdorf"] = "ATZ",
        // Greece's men (PAOK, AEK Athens and Athinaikos code themselves as the women's clubs do).
        // Türkiye's men (Göztepe SK codes itself as the women's club does).
        ["Beşiktaş"] = "BJK",
        ["Nilüfer Belediyespor"] = "NIL",
        ["Spor Toto SK"] = "STO",
        ["İstanbul Gençlik SK"] = "IGS",
        ["Giresunspor"] = "GIR",
        ["Trabzon Büyükşehir Belediyespor"] = "TRA",
        ["Beykoz Belediyespor"] = "BEY",
        ["Güneysuspor"] = "GNY",
        ["Mihalıççık Belediyespor"] = "MIH",
        ["Olympiacos"] = "OLY",
        ["Ionikos"] = "IKS",
        ["Drama 1986"] = "DRM",
        ["Diomidis Argous"] = "DIO",
        ["GAS Kilkis"] = "KIL",
        ["Zafeirakis Naousas"] = "ZAF",
        ["ASE Douka"] = "DOU",
        ["XANTH"] = "XAN",
        ["Aris Nikaias"] = "ARS",
        // Montenegro's men: Budvanska rivijera and Budućnost share their first letters.
        ["RK Lovćen"] = "LOV",
        ["RK Budvanska rivijera"] = "BRB",
        ["RK Budućnost Podgorica"] = "BUD",
        ["MRK Sutjeska"] = "SUT",
        ["RK Partizan 1949"] = "PAR",
        ["ORK Rudar"] = "RUD",
        ["RK Mornar 7"] = "MOR",
        ["RK Berane 1949"] = "BER",
        ["RK Jedinstvo Bemax"] = "JED",
        ["RK Brskovo"] = "BRS",
        // North Macedonia's men: two Pelisters, and RK, GRK and MRK are the club-type words.
        ["RK Vardar 1961"] = "VAR",
        ["RK Eurofarm Pelister"] = "PEL",
        ["RK Eurofarm Pelister 2"] = "PE2",
        ["GRK Ohrid"] = "OHR",
        ["RK Alkaloid"] = "ALK",
        ["RK Butel Skopje"] = "BUT",
        ["GRK Tikveš"] = "TIK",
        ["RK Prilep"] = "PRI",
        ["RK Struga"] = "STR",
        ["MRK Kumanovo"] = "KUM",
        ["RK Mladost 1977"] = "MLA",
        ["RK Multi Esens"] = "MUL",
        // Norway's men: Sandefjord and Sandnes, Bergen and Bergsøy share their first letters.
        ["Elverum Håndball"] = "ELV",
        ["Kolstad Håndball"] = "KOL",
        ["Runar Håndball"] = "RUN",
        ["Bergen Håndball"] = "BER",
        ["Drammen HK"] = "DRA",
        ["Fjellhammer Håndball"] = "FJE",
        ["Nærbø IL"] = "NÆR",
        ["Kristiansand Topphåndball"] = "KRS",
        ["Sandefjord Håndball"] = "SFJ",
        ["ØIF Arendal"] = "ARE",
        ["Follo HK"] = "FOL",
        ["Viking TIF"] = "VIK",
        ["Bergsøy Håndball"] = "BGS",
        ["Sandnes HK"] = "SNE",
        // Portugal's men: Sporting's name is the city's club-word, and three clubs carry initials in front of their town.
        ["Sporting CP"] = "SCP",
        ["AA Águas Santas"] = "AGS",
        ["Póvoa AC"] = "POV",
        ["GC Santo Tirso"] = "TIR",
        ["Marítimo Madeira Andebol SAD"] = "MAR",
        ["KA/Þór"] = "KA",
        ["KA"] = "KA",
        ["FH"] = "FH",
    };

    /// <summary>Words that say what kind of club it is, not which one.</summary>
    private static readonly HashSet<string> ClubWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "HC", "HK", "HB", "HBC", "HF", "IK", "IF", "KH", "KHF", "KC", "KS", "KPR", "MKS", "SPR", "UKS", "AZS",
        "CSM", "CS", "SCM", "ACS", "CSU", "SC", "SG", "SV", "TV", "TuS", "VfL", "BSV", "HSG", "TSV", "TSG", "DJK",
        "DHC", "DHK", "UHC", "MŠK", "SSV", "SE", "NKSE", "KKA", "Házená",
        "RK", "ŽRK", "ZRK", "ŽRKM", "GRK", "ŽORK", "HAC", "HAK", "AC", "ASC", "GS", "SK", "SKP", "TJ", "HBM",
        "Handball", "Håndbold", "Handbold", "Håndball", "Handboll", "Handbal", "Handbol", "Hándbol", "Balonmano",
        "Club", "Clube", "Team", "Damen", "Frauen", "Women", "Ladies", "Femenino", "Féminin", "ženske", "žene",
        "Kvinder", "Dam", "Damer", "Sport", "Sports", "Sporting", "Spor", "Kulübü", "Klub", "Kluby", "Asociația",
        "Association", "Union", "Unión", "Real", "AD", "CD", "CB", "BM", "SD", "GD", "UD", "VC", "AS", "ES", "US",
    };

    private static readonly char[] Separators = [' ', '-', '/', '.'];

    /// <summary>A club's code on its own.</summary>
    public static string For(string? name) => Candidates(name).FirstOrDefault() ?? "???";

    /// <summary>
    /// The two codes for a match, kept apart: if both clubs' first choice is the same, the away
    /// side falls back to its next candidate.
    /// </summary>
    public static (string Home, string Away) ForMatch(string? home, string? away)
    {
        string h = For(home);
        string a = Candidates(away).FirstOrDefault(c => c != h) ?? For(away);
        return (h, a);
    }

    private static IEnumerable<string> Candidates(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) yield break;
        if (Known.TryGetValue(name.Trim(), out var known)) yield return known;

        // Apostrophes join a word rather than split it; dots split initials, and a lone letter
        // left over ("Ž.U.R.D.") says nothing.
        var words = name.Replace("'", "").Split(Separators, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Count(char.IsLetter) >= 2)
            .ToList();

        // Words long enough to give three letters first: "EH Aalborg" is AAL, not EH.
        var meaningful = words.Where(w => !ClubWords.Contains(w) && w.Count(char.IsLetter) >= 3).ToList();
        if (meaningful.Count == 0) meaningful = words.Where(w => !ClubWords.Contains(w)).ToList();
        if (meaningful.Count == 0) meaningful = words;

        foreach (var word in meaningful)
            yield return Code(word);

        // Two words' initials and a third letter, as a last resort: "Nykøbing Falster" → "NFA".
        if (meaningful.Count >= 2)
            yield return Code(meaningful[0][..1] + meaningful[1]);
    }

    private static string Code(string word)
    {
        var letters = word.Where(char.IsLetterOrDigit).Take(3).ToArray();
        return new string(letters).ToUpper(CultureInfo.InvariantCulture);
    }
}
