using TestFramework.PetStore.Commons;
using TestFramework.PetStore.Commons.Endpoints;
using TestFramework.PetStore.Commons.HttpClient;
using TestFramework.PetStore.Models;

namespace TestFramework.PetStore.Actions
{
    public class PetStoreActions : Actions
    {
        public PetStoreActions(BaseHttpClient client, AppConfig config)
            : base(client, config.Config.Services?.PetStoreBaseUrl
                ?? throw new ArgumentNullException("PetStoreBaseUrl is not configured"))
        {
        }

        public async Task<Pet> AddPetAsync(Pet pet) =>
            await Client.PostAsync<Pet>(Endpoints.Pet.Base, pet);

        public async Task<Pet> GetPetByIdAsync(long petId) =>
            await Client.GetAsync<Pet>(Endpoints.Pet.ById(petId));

        public async Task<HttpResponseMessage> DeletePetAsync(long petId, string? apiKey = null) =>
            await Client.DeleteRawAsync(Endpoints.Pet.ById(petId), apiKey);

        public async Task<HttpResponseMessage> GetPetByIdRawAsync(long petId) =>
            await Client.GetRawAsync(Endpoints.Pet.ById(petId));

        public async Task<HttpResponseMessage> AddPetRawAsync(object body) =>
            await Client.PostRawAsync(Endpoints.Pet.Base, body);
        public async Task<HttpResponseMessage> GetRawWithStringIdAsync(string id) =>
            await Client.GetRawAsync($"/v2/pet/{id}");
        public async Task<HttpResponseMessage> DeleteRawWithStringIdAsync(string id) =>
            await Client.DeleteRawAsync($"/v2/pet/{id}");
    }
}