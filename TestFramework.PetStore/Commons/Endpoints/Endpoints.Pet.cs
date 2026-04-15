namespace TestFramework.PetStore.Commons.Endpoints
{
    public static class Endpoints
    {
        public static class Pet
        {
            public const string Base = "/v2/pet";
            public static string ById(long petId) => $"/v2/pet/{petId}";
        }
    }
}