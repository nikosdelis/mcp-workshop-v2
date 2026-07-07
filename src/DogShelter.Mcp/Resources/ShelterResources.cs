using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Resources;

// Resources are read-only context the host can attach to a conversation.
// Unlike tools, the MODEL doesn't fetch them on its own — the USER (or host app) does.
[McpServerResourceType]
public static class ShelterResources
{
    [McpServerResource(UriTemplate = "shelter://policy", Name = "adoption_policy",
        Title = "Tierheim Wuffhausen adoption policy", MimeType = "text/markdown")]
    [Description("The shelter's official adoption policy: matching rules, fees and requirements. " +
        "Attach this when advising adopters so recommendations follow shelter rules.")]
    public static string AdoptionPolicy() => """
        # Tierheim Wuffhausen — Adoption Policy

        ## Matching rules
        1. Households with children under 10 may only adopt dogs with the `good-with-kids` trait.
        2. Apartment households (no garden) may only adopt dogs with the `apartment-ok` trait;
           dogs with `needs-yard` are excluded.
        3. First-time dog owners should be matched with `calm` dogs, not `energetic` ones.
        4. Senior adopters (65+) are matched with dogs aged 5 years or older — calm companions, not puppies.

        ## Fees
        - Standard adoption fee: **250 €**
        - The fee is **waived** for long-term residents (more than 180 days in the shelter).
          These dogs are our "Langzeitbewohner" and finding them a home is our highest priority.

        ## Process
        - Every adoption is recorded with the adopter's full name.
        - Every adopted dog receives an official adoption certificate.
        - Adoptions are final in this workshop — there is no un-adopt endpoint. Choose wisely. 🐾
        """;
}
