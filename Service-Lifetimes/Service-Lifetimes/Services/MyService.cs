namespace Service_Lifetimes.Services
{
    public class MyService : IMyService
    {
        // Generate the GUID once when the instance is constructed so each instance keeps a unique ID.
        // If Guid.NewGuid() were called inside GetInstanceId(), every call would return a new GUID
        // even for Singleton and Scoped lifetimes.
        private readonly Guid _instanceId = Guid.NewGuid();

        public Guid GetInstanceId()
        {
            return _instanceId;
        }
    }
}
