using System.ComponentModel;
using System.Net;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace DogShelter.Mcp.Tools;

[McpServerToolType]
public static class CertificateTools
{
    [McpServerTool(Name = "generate_adoption_certificate"), Description(
        "Generate the official Tierheim Wuffhausen adoption certificate for a dog that has already " +
        "been adopted. Call this as the final step after adopt_dog succeeds. The certificate includes " +
        "the adoption fee: 250 €, waived if the dog waited more than 180 days in the shelter. " +
        "Returns the certificate as markdown — show it to the user in full.")]
    public static async Task<string> GenerateAdoptionCertificate(
        [Description("The numeric id of the adopted dog.")] int dogId,
        [Description("Full name of the adopter, exactly as used in adopt_dog.")] string adopterName)
    {
        try
        {
            var response = await ShelterApi.Client.GetAsync($"/dogs/{dogId}");
            if (response.StatusCode == HttpStatusCode.NotFound)
                return ShelterApi.Error("dog_not_found",
                    $"No dog with id {dogId} exists in the shelter.",
                    "Call list_dogs to see all dogs and their valid ids.");
            response.EnsureSuccessStatusCode();

            var dog = JsonSerializer.Deserialize<JsonElement>(await response.Content.ReadAsStringAsync());
            if (dog.GetProperty("status").GetString() != "Adopted")
                return ShelterApi.Error("not_adopted",
                    $"{dog.GetProperty("name").GetString()} (id {dogId}) has not been adopted yet — a certificate can only be issued after adoption.",
                    "Call adopt_dog with this dog's id and the adopter's name first, then generate the certificate.");

            var name = dog.GetProperty("name").GetString();
            var breed = dog.GetProperty("breed").GetString();
            var age = dog.GetProperty("ageYears").GetInt32();
            var intake = DateOnly.Parse(dog.GetProperty("intakeDate").GetString()!);
            var today = DateOnly.FromDateTime(DateTime.Today);
            var daysInShelter = today.DayNumber - intake.DayNumber;
            var fee = daysInShelter > 180 ? "0 € (waived — long-term resident 💚)" : "250 €";

            return $"""
                # 🏅 Adoptionsurkunde · Certificate of Adoption

                **Tierheim Wuffhausen** hereby certifies that

                ## 🐕 {name}
                *{breed}, {age} {(age == 1 ? "year" : "years")} old*

                after **{daysInShelter} days** in our care has found a forever home with

                ## 👨‍👩‍👧 {adopterName}

                | | |
                |---|---|
                | Adoption date | {today:dd.MM.yyyy} |
                | Adoption fee | {fee} |
                | Certificate no. | WUFF-{today:yyyyMMdd}-{dogId:D4} |

                *Wuff! And thank you for giving a shelter dog a second chance.* 🐾
                """;
        }
        catch (HttpRequestException)
        {
            return ShelterApi.ApiDownError;
        }
    }
}
