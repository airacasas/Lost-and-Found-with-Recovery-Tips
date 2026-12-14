using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Reclaim_MiniCapstone
{
    public class RecoveryTip
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Tip { get; set; }

        public DateTime DateCreated { get; set; }

        public bool IsActive { get; set; }
    }
}