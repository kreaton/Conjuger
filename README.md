# Conjuger

[![Live app](https://img.shields.io/badge/live%20app-open-2ea44f)](https://kreaton.github.io/Conjuger/)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![Data: CC BY-SA 4.0](https://img.shields.io/badge/data-CC%20BY--SA%204.0-lightgrey)](#license--authorship)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 11](https://img.shields.io/badge/.NET-11-lightgrey)
![SQLite](https://img.shields.io/badge/SQLite-in%20the%20browser-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/Conjuger?style=flat&logo=github&color=yellow)](https://github.com/kreaton/Conjuger/stargazers)

⭐ If Conjuger helps you with your French, [star it on GitHub](https://github.com/kreaton/Conjuger). It's free, it's made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![Conjuger: every French verb, every tense, with the irregular forms in red](images/banner.png)

**Conjugation tables for 7,500 French verbs, with the irregular forms in red and every tense explained.**

**Open it: <https://kreaton.github.io/Conjuger/>**

Conjuger is the French sister of [Coniuga](https://github.com/kreaton/Coniuga) (Italian) and is built the
same way.

Type a verb and you get its full table: all moods and tenses, the compound tenses with the right
auxiliary, the infinitive, participles and gerund, definitions and pronunciation. Every form that
doesn't follow the regular pattern of its group is shown in red, so *vais, vas, va … vont* stands out
from *allons, allez*.

- **Search by infinitive or by any form.** Typing *vais*, *fut* or *puisse* finds *aller*, *être* and
  *pouvoir*, and says which tense and person the form is. Typing *laver* also finds *se laver*.
- **Every tense, compound ones included.** *Avoir* or *être* is chosen per verb, the past participle
  agrees with *être* (*je suis allé(e)*, *nous sommes allé(e)s*), reflexive verbs get their pronouns
  (*je me suis lavé(e)*), and *je* and *que* are elided where French elides them (*j'aime*,
  *qu'il*). Verbs that take both auxiliaries (*sortir*, *monter*, *passer*) have a switch.
- **Irregular forms in red.** Each verb is compared with the regular pattern of its group, so you see
  exactly which forms you have to learn by heart. The badge counts them.
- **The tenses explained.** The [tense guide](https://kreaton.github.io/Conjuger/guide) says in plain
  English what each mood and tense is used for (including which ones you only need to read, like the
  *passé simple*), how the regular forms are built (with endings for *parler*, *finir* and *vendre*)
  and gives example sentences. Every table on a verb page links to its section.
- **Variants.** Where French has two forms, both are shown (*je paie / je paye*). The compound tenses
  can be hidden if you only want the simple ones.
- **Nothing to install.** It's a static web app: the whole database is downloaded once (3.5 MB) and
  queried in the browser with SQLite compiled to WebAssembly. It can be installed as an app on
  Windows, Android and iOS.

## The data

The verbs come from [Wiktionary](https://en.wiktionary.org/), as extracted by
[kaikki.org](https://kaikki.org/) (wiktextract) and turned into SQLite by KaikkiVerbs, a separate tool
that builds the same kind of database for Italian, Spanish, Portuguese, French, German and Danish. The
app ships that database as it is (`src/Conjuger/wwwroot/data/verbs.sqlite.gz`, a copy of KaikkiVerbs'
`verbs-fr.sqlite.gz`).

What the source has, and what it lacks:

- **Simple tenses only.** Infinitive, the two participles, the seven simple tenses × six persons and
  the imperative, plus the auxiliary. The compound tenses (*passé composé*, *plus-que-parfait*,
  *futur antérieur*, …) and the gerund are not there; the app builds them.
- **Every form in full.** Regular and irregular forms are stored the same way, with no flag saying
  which is which. Conjuger works that out itself (below).
- **The group**, which KaikkiVerbs reads from the ending and the *nous* form: `er`, `ir-iss`, `re`,
  `ir`, `oir`.
- **7,512 full tables and 42 alternative forms.** Reflexive verbs are entries of their own
  (*se laver*, *s'appeler*), and their forms carry the pronoun (*me lave*, *lave-toi*).

### What Conjuger adds for French

`VerbDatabase` and `ConjugationBuilder` add:

- the compound tenses, with *avoir* or *être*, agreement with *être*, and the reflexive pronoun,
  which elides before a vowel (*tu t'es lavé(e)*, *il s'était lavé*);
- the gerund (*en parlant*), the past infinitive (*avoir parlé*) and the compound participle
  (*ayant parlé*);
- the elision of *je* and *que*, except before an aspirated h (*je hais*, *je hurle*), from a list of
  the common h-aspiré verbs, since the source doesn't mark it;
- an *être*/*avoir* switch for the 24 verbs Wiktionary gives both auxiliaries;
- the regular/irregular marking, worked out per verb when it is first shown.

### Regular or irregular?

`RegularConjugator` generates the regular forms of the verb's pattern: the 1st group (*parler*), the
2nd group (*finir*), and two 3rd-group patterns, *-re* like *vendre* and *-ir* like *partir*. It
includes the spelling changes grammars count as regular in the 1st group: *commençons*, *mangeons*;
*lève*, *cède*, *achète*; *appelle*, *jette*; *paie*, *emploie*, also in the future (*j'appellerai*).
Reflexive forms are compared without their pronoun.

| Group | Verbs | Marked irregular |
|-------|------:|-----------------:|
| 1st group (-er) | 6,678 | 15 |
| 2nd group (-ir, -issons) | 337 | 2 |
| -re (like *vendre*) | 326 | 267 |
| -ir (like *partir*) | 108 | 81 |
| -oir | 56 | not marked |

That most 3rd-group verbs come out irregular is real: *prendre, mettre, venir, tenir* and their
compounds really are. The *-oir* verbs (*voir, pouvoir, devoir, recevoir*) are too varied for one
pattern, so their forms are not marked. The 15 red 1st-group verbs are *aller*, *envoyer* and
*renvoyer* (*enverrai*), verbs with a hard *gg* (*bugger*), and a few old spellings that Wiktionary
conjugates in Old French (*resver*). A 1st- or 2nd-group verb with 25 or more red forms gets a
warning on its page.

### The database

The KaikkiVerbs schema:

| Table | Holds |
|-------|-------|
| `verb` | infinitive, group, reflexive, auxiliary, alternative-form link (`lemma_id`), etymology, Wiktionary URL |
| `form` | one row per form: verb, tense, person, variant, value, note |
| `tense`, `person` | the tenses (French and English names) and persons |
| `definition`, `example`, `pronunciation` | senses with their usage labels, example sentences, IPA |
| `meta` | source, date and licence |

It has 364,780 forms and comes to 10.9 MB, or 3.5 MB gzipped. The app inflates it into the in-memory
file system of the WebAssembly runtime and opens it read-only with `Microsoft.Data.Sqlite`. There is
no index on the form values: a full scan for the reverse lookup is fast enough.

To update the data, rebuild it with KaikkiVerbs (`download fr`, then `build fr`) and copy
`data/fr/verbs-fr.sqlite.gz` over `src/Conjuger/wwwroot/data/verbs.sqlite.gz`.

## Run

```powershell
dotnet workload install wasm-tools
dotnet run --project src/Conjuger
```

The app then runs at http://localhost:5043. The `wasm-tools` workload is needed because the native
SQLite library is linked into the WebAssembly runtime (`WasmBuildNative`).

## Icons

The app icon (iOS home screen, Windows/Android install via the web app manifest, and the browser
favicon) is drawn by a script into `src/Conjuger/wwwroot/icons` and `wwwroot/favicon.ico`:

```powershell
powershell -File tools\make-icons.ps1
```

The README banner (`images/banner.png`) is `tools/banner.html` rendered by headless Edge, using the
app's own stylesheet:

```powershell
powershell -File tools\make-banner.ps1
```

## Version

`Directory.Build.props` sets the version: Major.Minor by hand, and the patch is the GitHub Actions
run number (0 for local builds). The footer shows the version, build time and git commit.

## Deploy

`.github/workflows/deploy.yml` publishes to [GitHub Pages](https://kreaton.github.io/Conjuger/) on every
push to `main` (or manually from the Actions tab).

The app has real routes (`/verb/aller`, `/guide`), so the `<base href>` can't be relative: the
workflow sets it to `/Conjuger/` and copies `index.html` to `404.html`, so that deep links and reloads
work on GitHub Pages.

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/Conjuger/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

The code in this repository is distributed under the terms of the [MIT License](LICENSE).

The verb data (`src/Conjuger/wwwroot/data/verbs.sqlite.gz`) comes from
[Wiktionary](https://en.wiktionary.org/), via [kaikki.org](https://kaikki.org/), and is licensed under
[CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/), not MIT. If you reuse it, credit
Wiktionary and share it under the same licence. The compound tenses and the regular/irregular marking
are derived by Conjuger.

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

Conjuger is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by Microsoft, the Wikimedia Foundation or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, data source and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons and images came from and how they are licensed.
<!-- notices:end -->
