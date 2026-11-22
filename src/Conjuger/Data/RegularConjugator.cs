namespace Conjuger.Data;

/// <summary>
/// Generates the regular forms of a French verb's pattern, so that every form from Wiktionary can be
/// marked regular or irregular (the source has no such flag). The patterns are the first group (-er:
/// parler), the second (-ir, -issons: finir), and two 3rd-group patterns, -re like vendre and -ir like
/// partir. -oir verbs have no pattern. The spelling changes grammars count as regular in the first
/// group are accepted: commençons, mangeons, appelle, jette, achète, cède, paie.
/// </summary>
public static class RegularConjugator
{
    public readonly record struct Slot(int Tense, int Person);

    private const string Vowels = "aeiouyéèêëâàîïôûüœæ";

    /// <summary>"se laver" → "laver", "s'appeler" → "appeler".</summary>
    public static (string Base, bool Reflexive) SplitReflexive(string infinitive) =>
        infinitive.StartsWith("se ", StringComparison.Ordinal) ? (infinitive[3..], true)
        : infinitive.StartsWith("s'", StringComparison.Ordinal) || infinitive.StartsWith("s’", StringComparison.Ordinal) ? (infinitive[2..], true)
        : (infinitive, false);

    /// <summary>"me lave" → "lave", "nous lavons" → "lavons", "lave-toi" → "lave", "se lavant" → "lavant".</summary>
    public static string StripReflexive(string form)
    {
        foreach (var p in new[] { "me ", "te ", "se ", "nous ", "vous ", "m'", "t'", "s'", "m’", "t’", "s’" })
            if (form.StartsWith(p, StringComparison.Ordinal)) return form[p.Length..];
        foreach (var s in new[] { "-toi", "-nous", "-vous" })
            if (form.EndsWith(s, StringComparison.Ordinal)) return form[..^s.Length];
        return form;
    }

    public static bool IsVowel(char c) => Vowels.Contains(char.ToLowerInvariant(c));

    public static Dictionary<Slot, HashSet<string>>? Generate(string baseInfinitive, string? cls)
    {
        if (baseInfinitive.Contains(' ')) return null;
        var map = new Dictionary<Slot, HashSet<string>>();
        void Add(int tense, int person, IEnumerable<string> forms)
        {
            var key = new Slot(tense, person);
            if (!map.TryGetValue(key, out var set)) map[key] = set = new(StringComparer.Ordinal);
            set.UnionWith(forms);
        }

        string[] P(string a, string b, string c, string d, string e, string f) => [a, b, c, d, e, f];

        switch (cls)
        {
            case "er" when baseInfinitive.EndsWith("er"):
            {
                var stem = baseInfinitive[..^2];
                // Stems for the endings with a silent e (je lève, j'appelle, je paie; the future: je lèverai).
                var stressed = StressedStems(stem).Prepend(stem).Distinct().ToList();
                IEnumerable<string> J(string ending, bool silentE) =>
                    (silentE ? stressed : [stem]).Select(s => Join(s, ending));
                string[][] endings =
                [
                    P("e", "es", "e", "ons", "ez", "ent"),
                    P("ais", "ais", "ait", "ions", "iez", "aient"),
                    P("ai", "as", "a", "âmes", "âtes", "èrent"),
                    P("erai", "eras", "era", "erons", "erez", "eront"),
                    P("erais", "erais", "erait", "erions", "eriez", "eraient"),
                    P("e", "es", "e", "ions", "iez", "ent"),
                    P("asse", "asses", "ât", "assions", "assiez", "assent"),
                ];
                int[] tenses = [TenseId.Present, TenseId.Imperfect, TenseId.PastHistoric, TenseId.Future, TenseId.Conditional, TenseId.SubjPresent, TenseId.SubjImperfect];
                for (var t = 0; t < tenses.Length; t++)
                    for (var p = 1; p <= 6; p++)
                    {
                        var silent = tenses[t] is TenseId.Future or TenseId.Conditional
                            || (tenses[t] is TenseId.Present or TenseId.SubjPresent && p is 1 or 2 or 3 or 6);
                        Add(tenses[t], p, J(endings[t][p - 1], silent));
                    }
                Add(TenseId.PresentParticiple, 0, J("ant", false));
                Add(TenseId.PastParticiple, 0, J("é", false));
                Add(TenseId.Imperative, 2, J("e", true));
                break;
            }
            case "ir-iss" when baseInfinitive.EndsWith("ir"):
            {
                var stem = baseInfinitive[..^2];
                AddAll(Add, stem,
                    P("is", "is", "it", "issons", "issez", "issent"),
                    P("issais", "issais", "issait", "issions", "issiez", "issaient"),
                    P("is", "is", "it", "îmes", "îtes", "irent"),
                    P("irai", "iras", "ira", "irons", "irez", "iront"),
                    P("irais", "irais", "irait", "irions", "iriez", "iraient"),
                    P("isse", "isses", "isse", "issions", "issiez", "issent"),
                    P("isse", "isses", "ît", "issions", "issiez", "issent"),
                    "issant", "i", "is");
                break;
            }
            case "re" when baseInfinitive.EndsWith("re"):
            {
                // vendre: vends, vend, vendons; vendis; vendrai; vendu.
                var stem = baseInfinitive[..^2];
                AddAll(Add, stem,
                    P("s", "s", "", "ons", "ez", "ent"),
                    P("ais", "ais", "ait", "ions", "iez", "aient"),
                    P("is", "is", "it", "îmes", "îtes", "irent"),
                    P("rai", "ras", "ra", "rons", "rez", "ront"),
                    P("rais", "rais", "rait", "rions", "riez", "raient"),
                    P("e", "es", "e", "ions", "iez", "ent"),
                    P("isse", "isses", "ît", "issions", "issiez", "issent"),
                    "ant", "u", "s");
                break;
            }
            case "ir" when baseInfinitive.EndsWith("ir") && baseInfinitive.Length > 4:
            {
                // partir, dormir, sentir, servir: the singular present drops the stem's last consonant (je pars, il dort).
                var stem = baseInfinitive[..^2];
                if (IsVowel(stem[^1])) return null;
                AddAll(Add, stem,
                    P("s", "s", "t", "ons", "ez", "ent"),
                    P("ais", "ais", "ait", "ions", "iez", "aient"),
                    P("is", "is", "it", "îmes", "îtes", "irent"),
                    P("irai", "iras", "ira", "irons", "irez", "iront"),
                    P("irais", "irais", "irait", "irions", "iriez", "iraient"),
                    P("e", "es", "e", "ions", "iez", "ent"),
                    P("isse", "isses", "ît", "issions", "issiez", "issent"),
                    "ant", "i", "s");
                var shortStem = stem[..^1];
                for (var p = 1; p <= 3; p++)
                    map[new(TenseId.Present, p)] = [shortStem + (p == 3 ? "t" : "s")];
                map[new(TenseId.Imperative, 2)] = [shortStem + "s"];
                break;
            }
            default:
                return null;
        }

        Add(TenseId.Infinitive, 0, [baseInfinitive]);
        Add(TenseId.Imperative, 4, map[new(TenseId.Present, 4)]);
        Add(TenseId.Imperative, 5, map[new(TenseId.Present, 5)]);
        return map;
    }

    private static void AddAll(Action<int, int, IEnumerable<string>> add, string stem,
        string[] present, string[] imperfect, string[] pastHistoric, string[] future, string[] conditional,
        string[] subjPresent, string[] subjImperfect, string presentParticiple, string pastParticiple, string imperative)
    {
        (int Tense, string[] Endings)[] tenses =
        [
            (TenseId.Present, present), (TenseId.Imperfect, imperfect), (TenseId.PastHistoric, pastHistoric),
            (TenseId.Future, future), (TenseId.Conditional, conditional), (TenseId.SubjPresent, subjPresent),
            (TenseId.SubjImperfect, subjImperfect),
        ];
        foreach (var (tense, endings) in tenses)
            for (var p = 1; p <= 6; p++) add(tense, p, [stem + endings[p - 1]]);
        add(TenseId.PresentParticiple, 0, [stem + presentParticiple]);
        add(TenseId.PastParticiple, 0, [stem + pastParticiple]);
        add(TenseId.Imperative, 2, [stem + imperative]);
    }

    /// <summary>The first-group stem changes before a silent e: lever → lève, céder → cède, appeler → appelle, jeter → jette, payer → paie.</summary>
    private static IEnumerable<string> StressedStems(string stem)
    {
        if (stem.EndsWith('y')) yield return stem[..^1] + "i";
        var i = stem.Length - 1;
        // The u of gu and qu is silent: empéguer → empègue, compléter-like.
        var end = stem.EndsWith("gu") || stem.EndsWith("qu") ? i - 1 : i;
        i = end;
        while (i >= 0 && (!IsVowel(stem[i]) || (stem[i] == 'u' && i > 0 && stem[i - 1] is 'g' or 'q'))) i--;
        if (i <= 0 || i == end) yield break;
        if ((stem[i] == 'e' && (!IsVowel(stem[i - 1]) || (stem[i - 1] == 'u' && i > 1 && stem[i - 2] is 'g' or 'q'))) || stem[i] == 'é')
            yield return stem[..i] + "è" + stem[(i + 1)..];
        if (stem[i] == 'e' && i == stem.Length - 2 && stem[^1] is 'l' or 't')
            yield return stem + stem[^1];
    }

    /// <summary>commencer → commençons, manger → mangeons: c and g stay soft before a and o.</summary>
    private static string Join(string stem, string ending)
    {
        if (ending.Length > 0 && ending[0] is 'a' or 'â' or 'o')
        {
            if (stem.EndsWith('c')) return stem[..^1] + "ç" + ending;
            if (stem.EndsWith('g')) return stem + "e" + ending;
        }
        return stem + ending;
    }
}
