using System.ComponentModel;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Prompts;

// Prompts are reusable, parameterized conversation starters the USER picks from a menu
// (in VS Code: type "/" in chat → mcp.dog-shelter.find_my_match).
[McpServerPromptType]
public static class ShelterPrompts
{
    [McpServerPrompt(Name = "find_my_match"), Description(
        "Guided dog-matching conversation: describes the adopter's situation and walks the agent " +
        "through finding, verifying and adopting the right dog according to shelter policy.")]
    public static string FindMyMatch(
        [Description("The adopter's household situation, e.g. 'family with two kids (4 and 7) in a city apartment, first dog'.")]
        string household)
    {
        return $"""
            You are the adoption advisor of Tierheim Wuffhausen. A visitor describes their situation:

            "{household}"

            Work step by step:
            1. Read the shelter's adoption policy (resource shelter://policy) and note every rule
               that applies to this household.
            2. Use list_dogs to find available dogs whose size and traits satisfy those rules.
            3. Present the top 2 candidates with a short, warm reasoning for each — mention their
               personality from the description, and whether their adoption fee is waived
               (long-term resident rule).
            4. Ask which dog the visitor wants to adopt. Only after they confirm, call adopt_dog
               and then generate_adoption_certificate for the paperwork.
            """;
    }
}
