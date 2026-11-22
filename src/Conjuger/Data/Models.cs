namespace Conjuger.Data;

public sealed record VerbSummary(string Infinitive, bool HasConjugation, bool? IsIrregular);

public sealed record FormHit(string Infinitive, string TenseName, int Person);

public sealed record VerbForm(int TenseId, int Person, string Value, string? Note, bool? Irregular);

public sealed class VerbDetail
{
    public int Id { get; init; }
    public string Infinitive { get; init; } = "";
    /// <summary>KaikkiVerbs' class: er, ir-iss, re, ir, oir.</summary>
    public string? ConjugationClass { get; init; }
    public bool Reflexive { get; init; }
    public string? Auxiliary { get; init; }
    public bool HasConjugation { get; init; }
    public bool? IsIrregular { get; init; }
    public int? IrregularForms { get; init; }
    /// <summary>se laver → laver, when that verb is in the dictionary.</summary>
    public string? BaseInfinitive { get; init; }
    public string? LemmaInfinitive { get; init; }
    public string? Etymology { get; init; }
    public string? Url { get; init; }
    /// <summary>The verb starts with an aspirated h (haïr, hurler): je hais, not j'hais.</summary>
    public bool AspiratedH { get; init; }
    public List<string> Definitions { get; } = [];
    public List<string> Pronunciations { get; } = [];
    public List<VerbForm> Forms { get; } = [];

    /// <summary>A first- or second-group verb where most forms miss the model: the Wiktionary table is most likely broken.</summary>
    public bool LooksUnreliable => IrregularForms >= 25 && ConjugationClass is "er" or "ir-iss";
}

/// <summary>The KaikkiVerbs tense ids of the French database.</summary>
public static class TenseId
{
    public const int Infinitive = 1, PresentParticiple = 3, PastParticiple = 4,
        Present = 10, Imperfect = 11, PastHistoric = 12, Future = 13, Conditional = 20,
        SubjPresent = 30, SubjImperfect = 31, Imperative = 40;
}
