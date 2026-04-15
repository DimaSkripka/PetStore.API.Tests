using TestFramework.PetStore.Commons.HttpClient;

namespace TestFramework.PetStore.Actions
{
    public abstract class Actions
    {
        protected readonly BaseHttpClient Client;
        protected readonly string BaseUrl;

        protected Actions(BaseHttpClient client, string baseUrl)
        {
            Client = client;
            BaseUrl = baseUrl;
        }
    }
}