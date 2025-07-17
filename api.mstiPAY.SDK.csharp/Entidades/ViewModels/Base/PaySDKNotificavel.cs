using api.mstiPAY.SDKcsharp.Entidades.ViewModels;
using api.mstiPAY.SDKcsharp.Services.Shared;
using MongoDB.Bson.Serialization.Attributes;
using Newtonsoft.Json;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace api.mstiPAY.SDK.csharp.Entidades.ViewModels.Base
{
    [ComVisible(true)]
    [ClassInterface(ClassInterfaceType.AutoDual)]
    [AutoGuid]
    [JsonObject(MemberSerialization = MemberSerialization.OptOut)]
    public abstract class PaySDKNotificavel
    {
        [IgnoreDataMember]
        [JsonIgnore]
        [BsonIgnore]
        [ComVisible(false)]
        public bool Invalid { get { return Notifications != null && Notifications.Any(); } }

        [IgnoreDataMember]
        [JsonIgnore]
        [BsonIgnore]
        [ComVisible(false)]
        public string[] Notifications { get; set; }

        [ComVisible(false)]
        public abstract void ExecutaValidacoes();

        [ComVisible(false)]
        public void AddNotification(string notification)
        {
            Notifications = ArrayServices.AdicionarElemento(Notifications, notification);
        }

        [ComVisible(false)]
        public void AddNotifications(string[] notifications)
        {
            if (notifications == null || !notifications.Any())
                return;

            for (int i = 0; i < notifications.Length; i++)
            {
                AddNotification(notifications[i]);
            }
        }
    }
}