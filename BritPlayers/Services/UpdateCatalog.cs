namespace BritPlayers.Services;

using BritPlayers.Models;

public static class UpdateCatalog
{
    public static readonly IReadOnlyList<UpdateEntry> All =
    [
        new(new DateOnly(2026, 12, 31), "Stewart G. Haslinger", UpdateType.AddedPlayer, "Player added with 779 games"),
        new(new DateOnly(2026, 12, 30), "David W. L. Howell", UpdateType.AddedPlayer, "Player added with 2199 games"),
        new(new DateOnly(2026, 12, 28), "Jacob Aagaard", UpdateType.AddedPlayer, "Player added with 1166 games"),
        new(new DateOnly(2026, 12, 27), "Daniel W. Gormally", UpdateType.AddedPlayer, "Player added with 2014 games"),
        new(new DateOnly(2026, 12, 26), "John Shaw", UpdateType.AddedPlayer, "Player added with 1020 games"),
        new(new DateOnly(2026, 12, 25), "Matthew J. Turner", UpdateType.AddedPlayer, "Player added with 1338 games"),
        new(new DateOnly(2026, 12, 24), "Nicholas Pert", UpdateType.AddedPlayer, "Player added with 1158 games"),
        new(new DateOnly(2026, 12, 23), "Jonathan F Parker", UpdateType.AddedPlayer, "Player added with 565 games"),
        new(new DateOnly(2026, 12, 23), "Luke J McShane", UpdateType.AddedPlayer, "Player added with 1942 games"),
        new(new DateOnly(2026, 12, 21), "Jonathan Rowson", UpdateType.AddedPlayer, "Player added with 1099 games"),
        new(new DateOnly(2026, 11, 21), "Aaron P Summerscale", UpdateType.AddedPlayer, "Player added with 920 games"),
        new(new DateOnly(2026, 11, 20), "Dharshan Kumaran", UpdateType.AddedPlayer, "Player added with 337 games"),
        new(new DateOnly(2026, 11, 20), "Neil McDonald", UpdateType.AddedPlayer, "Player added with 1158 games"),
        new(new DateOnly(2026, 11, 19), "Chis G Ward", UpdateType.AddedPlayer, "Player added with 1416 games"),
        new(new DateOnly(2026, 11, 18), "James C Howell", UpdateType.AddedPlayer, "Player added with 825 games"),
        new(new DateOnly(2026, 11, 17), "John M Emms", UpdateType.AddedPlayer, "Player added with 1582 games"),
        new(new DateOnly(2026, 11, 16), "Keith C Arkell", UpdateType.AddedPlayer, "Player added with 3428 games"),
        new(new DateOnly(2026, 11, 13), "Peter K Wells", UpdateType.AddedPlayer, "Player added with 2823 games"),
        new(new DateOnly(2026, 11, 12), "Matthew D Sadler", UpdateType.AddedPlayer, "Player added with 1071 games"),
        new(new DateOnly(2026, 11, 11), "Nigel R Davies", UpdateType.AddedPlayer, "Player added with 1619 games"),
        new(new DateOnly(2026, 11, 09), "Colin A McNab", UpdateType.AddedPlayer, "Player added with 2179 games"),
        new(new DateOnly(2026, 11, 04), "Paul Motwani", UpdateType.AddedPlayer, "Player added with 916 games"),
        new(new DateOnly(2026, 11, 04), "Mark L Hebden", UpdateType.AddedPlayer, "Player added with 4029 games"),
        new(new DateOnly(2026, 10, 30), "Stuart C Conquest", UpdateType.AddedPlayer, "Player added with 2465 games"),
        new(new DateOnly(2026, 10, 30), "Jonathan P Levitt", UpdateType.AddedPlayer, "Player added with 875 games"),
        new(new DateOnly(2026, 10, 30), "Anthony C Kosten", UpdateType.AddedPlayer, "Player added with 1878 games"),
        new(new DateOnly(2026, 10, 29), "Joseph G Gallagher", UpdateType.AddedPlayer, "Player added with 2563 games"),
        new(new DateOnly(2026, 10, 27), "William N Watson", UpdateType.AddedPlayer, "Player added with 901 games"),
        new(new DateOnly(2026, 10, 25), "David R Norwood", UpdateType.AddedPlayer, "Player added with 588 games"),
        new(new DateOnly(2026, 10, 24), "Daniel J King", UpdateType.AddedPlayer, "Player added with 1308 games"),
        new(new DateOnly(2026, 10, 23), "Michael Adams", UpdateType.AddedPlayer, "Player added with 3936 games"),
        new(new DateOnly(2026, 10, 21), "Julian M Hodgson", UpdateType.AddedPlayer, "Player added with 1960 games"),
        new(new DateOnly(2026, 10, 21), "Glenn C Flear", UpdateType.AddedPlayer, "Player added with 2621 games"),
        new(new DateOnly(2026, 10, 20), "James H Plaskett", UpdateType.AddedPlayer, "Player added with 1492 games"),
        new(new DateOnly(2026, 10, 19), "Jonathan A Mestel", UpdateType.AddedPlayer, "Player added with 1153 games"),
        new(new DateOnly(2026, 10, 18), "Jon S Speelman", UpdateType.AddedPlayer, "Player added with 2836 games"),
        new(new DateOnly(2026, 10, 18), "John D M Nunn", UpdateType.AddedPlayer, "Player added with 2370 games"),
        new(new DateOnly(2026, 10, 16), "Michael F Stean", UpdateType.AddedPlayer, "Player added with 824 games"),
        new(new DateOnly(2026, 10, 15), "Raymond D Keene", UpdateType.AddedPlayer, "Player added with 1257 games"),
        new(new DateOnly(2026, 10, 14), "Paul Littlewood", UpdateType.DeletedGames, "Deleted 11 games which had no moves"),
        new(new DateOnly(2026, 10, 14), "Nigel Short",     UpdateType.DeletedGames, "Deleted 19 games which had no moves"),
        new(new DateOnly(2026, 10, 13), "Anthony J Miles",      UpdateType.DeletedGames, "Deleted 18 games which had no moves"),
        new(new DateOnly(2026, 10, 10), "Murray Chandler", UpdateType.DeletedGames, "Deleted 43 games which had no moves, such as the 1972 game against Thomson, O"),
        new(new DateOnly(2026, 10, 10), "Murray Chandler", UpdateType.ScoreFix,
            "NZL Schoolboys (1974.09.02, Round 2) • Wansink, Robert vs Chandler, Murray G",
            "Corrected game result from 1-0 to 0-1.")
    ];
}