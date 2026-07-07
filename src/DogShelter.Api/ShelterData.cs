namespace DogShelter.Api;

// In-memory "database". Resets on every restart — perfect for a workshop, terrible for production.
public class ShelterData
{
    public List<Dog> Dogs { get; } =
    [
        new Dog { Id = 1, Name = "Bruno", Breed = "Deutscher Schäferhund", AgeYears = 4, Size = DogSize.Large,
            Traits = ["loyal", "needs-yard", "guard-dog"],
            Description = "Bruno takes his job very seriously: guarding the sofa. Former police academy dropout (too friendly).",
            IntakeDate = new DateOnly(2026, 1, 12) },

        new Dog { Id = 2, Name = "Frieda", Breed = "Dackel", AgeYears = 7, Size = DogSize.Small,
            Traits = ["calm", "good-with-kids", "apartment-ok"],
            Description = "Frieda is a dignified senior lady who enjoys slow walks and long naps. Unimpressed by squirrels.",
            IntakeDate = new DateOnly(2025, 11, 3) },

        new Dog { Id = 3, Name = "Kaiser", Breed = "Dobermann", AgeYears = 2, Size = DogSize.Large,
            Traits = ["energetic", "needs-yard", "smart"],
            Description = "Kaiser has two speeds: full sprint and asleep. Learns tricks faster than most interns learn Git.",
            IntakeDate = new DateOnly(2026, 3, 21) },

        new Dog { Id = 4, Name = "Lumpi", Breed = "Mischling", AgeYears = 3, Size = DogSize.Medium,
            Traits = ["good-with-kids", "playful", "apartment-ok"],
            Description = "Lumpi is everyone's best friend within 30 seconds. Will trade loyalty for Leberwurst.",
            IntakeDate = new DateOnly(2026, 2, 8) },

        new Dog { Id = 5, Name = "Waldi", Breed = "Dackel", AgeYears = 5, Size = DogSize.Small,
            Traits = ["stubborn", "apartment-ok", "calm"],
            Description = "Waldi hears every command perfectly and ignores most of them. Connoisseur of sunbeams.",
            IntakeDate = new DateOnly(2026, 4, 2) },

        new Dog { Id = 6, Name = "Heidi", Breed = "Berner Sennenhund", AgeYears = 1, Size = DogSize.Large,
            Traits = ["good-with-kids", "gentle", "needs-yard"],
            Description = "Heidi is a 40kg puppy who believes she is a lapdog. Gentle giant, moderate drool warning.",
            IntakeDate = new DateOnly(2026, 5, 15) },

        new Dog { Id = 7, Name = "Rex", Breed = "Deutscher Schäferhund", AgeYears = 6, Size = DogSize.Large,
            Traits = ["loyal", "smart", "guard-dog"],
            Description = "Rex, retired customs dog. Will inspect your groceries thoroughly and without a warrant.",
            IntakeDate = new DateOnly(2025, 12, 20) },

        new Dog { Id = 8, Name = "Mia", Breed = "Zwergspitz", AgeYears = 2, Size = DogSize.Small,
            Traits = ["energetic", "apartment-ok", "vocal"],
            Description = "Mia is 3kg of confidence. Announces every visitor, delivery, and falling leaf.",
            IntakeDate = new DateOnly(2026, 6, 1) },

        new Dog { Id = 9, Name = "Otto", Breed = "Boxer", AgeYears = 4, Size = DogSize.Medium,
            Traits = ["playful", "good-with-kids", "energetic"],
            Description = "Otto never figured out he is not a kangaroo. Bounces with joy, occasionally into furniture.",
            IntakeDate = new DateOnly(2026, 3, 5) },

        new Dog { Id = 10, Name = "Senta", Breed = "Mischling", AgeYears = 9, Size = DogSize.Medium,
            Traits = ["calm", "gentle", "apartment-ok"],
            Description = "Senta, the shelter's longest resident, is a wise old soul looking for a quiet retirement home.",
            IntakeDate = new DateOnly(2025, 9, 10) },
    ];

    public List<Adoption> Adoptions { get; } = [];

    public int NextDogId() => Dogs.Max(d => d.Id) + 1;

    public int NextAdoptionId() => Adoptions.Count == 0 ? 1 : Adoptions.Max(a => a.Id) + 1;
}
