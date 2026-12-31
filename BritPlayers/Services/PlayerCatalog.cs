namespace BritPlayers.Services;

using BritPlayers.Models;

public static class PlayerCatalog
{
    public static readonly IReadOnlyList<PlayerEntry> All =
    [
        new("Stewart G. Haslinger", "stewart-g-haslinger", "Grandmaster", "b. 1981"),
        new("David W. L. Howell", "david-w-l-howell", "Grandmaster", "b. 1990"),
        new("Jacob Aagaard", "jacob-aagaard", "Grandmaster", "b. 1973"),
        new("Daniel W. Gormally", "daniel-w-gormally", "Grandmaster", "b. 1976"),
        new("John Shaw", "john-shaw", "Grandmaster", "b. 1968"),
        new("Matthew J. Turner", "matthew-j-turner", "Grandmaster", "b. 1975"),
        new("Nicholas Pert", "nicholas-pert", "Grandmaster", "b. 1981"),
        new("Jonathan F Parker", "jonathan-f-parker", "Grandmaster", "b. 1984"),
        new("Luke J McShane", "luke-j-mcshane", "Grandmaster", "b. 1984"),
        new("Jonathan Rowson", "jonathan-rowson", "Grandmaster", "b. 1977"),
        new("Aaron P Summerscale", "aaron-p-summerscale", "Grandmaster", "b. 1969"),
        new("Dharshan Kumaran", "dharshan-kumaran", "Grandmaster", "b. 1975"),
        new("Neil McDonald", "neil-mcdonald", "Grandmaster", "b. 1967"),
        new("Chris G Ward", "chris-g-ward", "Grandmaster", "b. 1968"),
        new("James C Howell", "james-c-howell", "Grandmaster", "b. 1967"),
        new("John M Emms", "john-m-emms", "Grandmaster", "b. 1967"),
        new("Keith C Arkell", "keith-c-arkell", "Grandmaster", "b. 1961"),
        new("Peter K Wells", "peter-k-wells", "Grandmaster", "b. 1965"),
        new("Matthew D Sadler", "matthew-d-sadler", "Grandmaster", "b. 1974"),
        new("Nigel R Davies", "nigel-r-davies", "Grandmaster", "b. 1960"),
        new("Colin A McNab", "colin-a-mcnab", "Grandmaster", "b. 1961"),
        new("Paul Motwani", "paul-motwani", "Grandmaster", "b. 1962"),
        new("Mark L Hebden", "mark-l-hebden", "Grandmaster", "b. 1958"),
        new("Stuart C Conquest", "stuart-c-conquest", "Grandmaster", "b. 1967"),
        new("Jonathan P Levitt", "jonathan-p-levitt", "Grandmaster", "b. 1963"),
        new("Anthony C Kosten", "anthony-c-kosten", "Grandmaster", "b. 1958"),
        new("Joseph G Gallagher", "joseph-g-gallagher", "Grandmaster", "b. 1964"),
        new("William N Watson", "william-n-watson", "Grandmaster", "b. 1962"),
        new("David R Norwood", "david-r-norwood", "Grandmaster", "b. 1968"),
        new("Daniel J King", "daniel-j-king", "Grandmaster", "b. 1963"),
        new("Michael Adams", "michael-adams", "Grandmaster", "b. 1971"),
        new("Julian M Hodgson", "julian-m-hodgson", "Grandmaster", "b. 1963"),
        new("Glenn C Flear", "glenn-c-flear", "Grandmaster", "b. 1959"),
        new("James H Plaskett", "james-h-plaskett", "Grandmaster", "b. 1960"),
        new("Jonathan A Mestel", "jonathan-a-mestel", "Grandmaster", "b. 1957"),
        new("Jon S Speelman", "jon-s-speelman", "Grandmaster", "b. 1956"),
        new("John D M Nunn", "john-d-m-nunn", "Grandmaster", "b. 1955"),
        new("Michael F Stean", "michael-f-stean", "Grandmaster", "b. 1953"),
        new("Raymond D Keene", "raymond-d-keene", "Grandmaster", "b. 1948"),
        new("Murray Chandler", "murray-chandler", "Grandmaster", "b. 1960"),
        new("Paul Littlewood", "paul-littlewood", "International Master", "b. 1956"),
        new("Anthony J Miles", "anthony-j-miles", "Grandmaster", "1955 – 2001"),
        new("Nigel Short", "nigel-short", "Grandmaster", "b. 1965"),
        new("Ian D Wells", "ian-d-wells", "FIDE Master", "1964 – 1982")
    ];

    public static PlayerEntry GetBySlug(string? slug) =>
        All.FirstOrDefault(p => p.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase)) ?? All[0];
}