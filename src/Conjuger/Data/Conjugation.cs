namespace Conjuger.Data;

/// <summary>One displayed piece of text; irregular pieces are highlighted.</summary>
public sealed record Piece(string Text, bool Irregular);

public sealed class Row
{
    public string Pronoun { get; set; } = "";
    public List<Piece> Primary { get; } = [];
    public List<VerbForm> Variants { get; } = [];
}

public sealed class TenseCard
{
    /// <summary>The anchor in the tense guide: "indicatif-passe-compose".</summary>
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string English { get; init; } = "";
    public bool Compound { get; init; }
    public List<Row> Rows { get; } = [];
    public string? Footnote { get; set; }
}

public sealed class MoodSection
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public List<TenseCard> Cards { get; } = [];
}

public sealed class NonFinite
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public bool Compound { get; init; }
    public List<Piece> Primary { get; } = [];
    public List<VerbForm> Variants { get; } = [];
}

public sealed class ConjugationView
{
    public List<NonFinite> NonFinite { get; } = [];
    public List<MoodSection> Moods { get; } = [];
    public string? AuxiliaryNote { get; set; }
    /// <summary>The auxiliary the compound tenses are shown with: avoir or être.</summary>
    public string Auxiliary { get; set; } = "avoir";
}

/// <summary>
/// Arranges the stored simple tenses into tables and builds the compound ones (not in the source
/// data) from avoir or être and the past participle, with the agreement être needs (allé(e)s) and the
/// reflexive pronoun (je me suis lavé(e)). Elides je and que before a vowel (j'aime, qu'il).
/// </summary>
public static class ConjugationBuilder
{
    private static readonly string[] Plain = ["", "je", "tu", "il/elle/on", "nous", "vous", "ils/elles"];
    private static readonly string[] Subj = ["", "que je", "que tu", "qu'il/elle/on", "que nous", "que vous", "qu'ils/elles"];
    private static readonly string[] Imper = ["", "", "(tu)", "", "(nous)", "(vous)", ""];
    private static readonly string[] Clitic = ["", "me", "te", "se", "nous", "vous", "se"];

    /// <param name="auxiliary">For verbs that take both (sortir, monter): the one to show. Null: être for them.</param>
    public static ConjugationView Build(VerbDetail verb, IReadOnlyDictionary<(string Aux, int Tense, int Person), string> auxForms,
        string? auxiliary = null)
    {
        var view = new ConjugationView();
        var cells = verb.Forms.GroupBy(f => (f.TenseId, f.Person)).ToDictionary(g => g.Key, g => g.ToList());
        List<VerbForm> Cell(int tense, int person) => cells.GetValueOrDefault((tense, person)) ?? [];

        var aux = verb.Reflexive ? "être" : verb.Auxiliary switch
        {
            "être" => "être",
            "avoir|être" => auxiliary ?? "être",
            _ => "avoir",
        };
        view.Auxiliary = aux;
        view.AuxiliaryNote = verb.Reflexive ? null : verb.Auxiliary switch
        {
            "avoir|être" => "This verb takes both auxiliaries: être when it has no direct object (elle est sortie, ils sont montés), avoir when it has one (elle a sorti le chien, ils ont monté les valises).",
            null => "The source gives no auxiliary; compound tenses are shown with avoir.",
            _ => null,
        };

        var participle = Cell(TenseId.PastParticiple, 0).FirstOrDefault();
        var ppIrregular = participle?.Irregular == true;
        string? Agree(bool plural) => participle is null ? null
            : aux != "être" ? participle.Value
            : plural && !participle.Value.EndsWith('s') && !participle.Value.EndsWith('x') ? participle.Value + "(e)s"
            : participle.Value + "(e)";
        bool Elides(string next) => next.Length > 0 && (RegularConjugator.IsVowel(next[0]) || (next[0] == 'h' && !verb.AspiratedH));
        string WithClitic(int person, string next) =>
            person is 1 or 2 or 3 or 6 && Elides(next) ? Clitic[person][0] + "'" + next : Clitic[person] + " " + next;

        string Pronoun(string[] set, int person, string next)
        {
            var pronoun = set[person];
            if (person == 1 && Elides(next)) return pronoun[..^1] + "'"; // j', que j'
            return pronoun;
        }

        // Non-finite forms.
        var infinitive = Cell(TenseId.Infinitive, 0);
        view.NonFinite.Add(Simple("infinitif", "infinitif", infinitive));
        if (participle is not null && auxForms.ContainsKey((aux, TenseId.PresentParticiple, 0)))
        {
            var auxInf = verb.Reflexive ? WithClitic(3, aux) : aux;
            view.NonFinite.Add(Compound("infinitif-passe", "infinitif passé", auxInf, Agree(false)!, ppIrregular));
        }
        var presentParticiple = Cell(TenseId.PresentParticiple, 0);
        view.NonFinite.Add(Simple("participe-present", "participe présent", presentParticiple));
        if (presentParticiple.Count > 0)
        {
            var g = new NonFinite { Id = "gerondif", Name = "gérondif" };
            g.Primary.Add(new("en ", false));
            g.Primary.Add(new(presentParticiple[0].Value, presentParticiple[0].Irregular == true));
            view.NonFinite.Add(g);
        }
        view.NonFinite.Add(Simple("participe-passe", "participe passé", Cell(TenseId.PastParticiple, 0)));
        if (participle is not null && auxForms.TryGetValue((aux, TenseId.PresentParticiple, 0), out var auxParticiple))
        {
            var prefix = verb.Reflexive ? WithClitic(3, auxParticiple) : auxParticiple;
            view.NonFinite.Add(Compound("participe-passe-compose", "participe passé composé", prefix, Agree(false)!, ppIrregular));
        }
        view.NonFinite.RemoveAll(n => n.Primary.Count == 0);

        TenseCard SimpleCard(string id, int tense, string name, string english, string[] pronouns)
        {
            var card = new TenseCard { Id = id, Name = name, English = english };
            for (var p = 1; p <= 6; p++)
            {
                if (tense == TenseId.Imperative && p is 1 or 3 or 6) continue;
                var forms = Cell(tense, p);
                var row = new Row();
                if (forms.Count > 0)
                {
                    row.Primary.Add(new(forms[0].Value, forms[0].Irregular == true));
                    row.Variants.AddRange(forms.Skip(1));
                }
                row.Pronoun = Pronoun(pronouns, p, forms.FirstOrDefault()?.Value ?? "");
                card.Rows.Add(row);
            }
            return card;
        }

        TenseCard? CompoundCard(string id, int auxTense, string name, string english, string[] pronouns)
        {
            if (participle is null) return null;
            var card = new TenseCard { Id = id, Name = name, English = english, Compound = true };
            for (var p = 1; p <= 6; p++)
            {
                if (auxTense == TenseId.Imperative && p is 1 or 3 or 6) continue;
                var row = new Row();
                // Defective verbs (pleuvoir: only il pleut) get compounds only where the simple tense exists.
                if (Cell(TenseId.Present, p).Count > 0 && auxForms.TryGetValue((aux, auxTense, p), out var a))
                {
                    var prefix = verb.Reflexive ? WithClitic(p, a) : a;
                    row.Primary.Add(new(prefix + " ", false));
                    row.Primary.Add(new(Agree(p >= 4)!, ppIrregular));
                    row.Pronoun = Pronoun(pronouns, p, prefix);
                }
                else row.Pronoun = pronouns[p];
                card.Rows.Add(row);
            }
            return card.Rows.Any(r => r.Primary.Count > 0) ? card : null;
        }

        var indicative = new MoodSection { Id = "indicatif", Name = "Indicatif" };
        indicative.Cards.Add(SimpleCard("indicatif-present", TenseId.Present, "présent", "present", Plain));
        indicative.Cards.AddIfNotNull(CompoundCard("indicatif-passe-compose", TenseId.Present, "passé composé", "perfect", Plain));
        indicative.Cards.Add(SimpleCard("indicatif-imparfait", TenseId.Imperfect, "imparfait", "imperfect", Plain));
        indicative.Cards.AddIfNotNull(CompoundCard("indicatif-plus-que-parfait", TenseId.Imperfect, "plus-que-parfait", "pluperfect", Plain));
        indicative.Cards.Add(SimpleCard("indicatif-passe-simple", TenseId.PastHistoric, "passé simple", "past historic", Plain));
        indicative.Cards.AddIfNotNull(CompoundCard("indicatif-passe-anterieur", TenseId.PastHistoric, "passé antérieur", "past anterior", Plain));
        indicative.Cards.Add(SimpleCard("indicatif-futur-simple", TenseId.Future, "futur simple", "future", Plain));
        indicative.Cards.AddIfNotNull(CompoundCard("indicatif-futur-anterieur", TenseId.Future, "futur antérieur", "future perfect", Plain));

        var subjunctive = new MoodSection { Id = "subjonctif", Name = "Subjonctif" };
        subjunctive.Cards.Add(SimpleCard("subjonctif-present", TenseId.SubjPresent, "présent", "present", Subj));
        subjunctive.Cards.AddIfNotNull(CompoundCard("subjonctif-passe", TenseId.SubjPresent, "passé", "perfect", Subj));
        subjunctive.Cards.Add(SimpleCard("subjonctif-imparfait", TenseId.SubjImperfect, "imparfait", "imperfect", Subj));
        subjunctive.Cards.AddIfNotNull(CompoundCard("subjonctif-plus-que-parfait", TenseId.SubjImperfect, "plus-que-parfait", "pluperfect", Subj));

        var conditional = new MoodSection { Id = "conditionnel", Name = "Conditionnel" };
        conditional.Cards.Add(SimpleCard("conditionnel-present", TenseId.Conditional, "présent", "present", Plain));
        conditional.Cards.AddIfNotNull(CompoundCard("conditionnel-passe", TenseId.Conditional, "passé", "perfect", Plain));

        var imperative = new MoodSection { Id = "imperatif", Name = "Impératif" };
        imperative.Cards.Add(SimpleCard("imperatif-present", TenseId.Imperative, "présent", "present", Imper));
        // The past imperative (aie fini avant midi) is hardly used with reflexive verbs.
        if (!verb.Reflexive)
            imperative.Cards.AddIfNotNull(CompoundCard("imperatif-passe", TenseId.Imperative, "passé", "perfect", Imper));

        view.Moods.AddRange([indicative, subjunctive, conditional, imperative]);
        foreach (var mood in view.Moods)
            mood.Cards.RemoveAll(c => c.Rows.All(r => r.Primary.Count == 0));
        view.Moods.RemoveAll(m => m.Cards.Count == 0);
        return view;
    }

    private static NonFinite Simple(string id, string name, List<VerbForm> forms)
    {
        var n = new NonFinite { Id = id, Name = name };
        if (forms.Count > 0)
        {
            n.Primary.Add(new(forms[0].Value, forms[0].Irregular == true));
            n.Variants.AddRange(forms.Skip(1));
        }
        return n;
    }

    private static NonFinite Compound(string id, string name, string aux, string pp, bool irregular)
    {
        var n = new NonFinite { Id = id, Name = name, Compound = true };
        n.Primary.Add(new(aux + " ", false));
        n.Primary.Add(new(pp, irregular));
        return n;
    }

    private static void AddIfNotNull<T>(this List<T> list, T? item) where T : class
    {
        if (item is not null) list.Add(item);
    }
}
