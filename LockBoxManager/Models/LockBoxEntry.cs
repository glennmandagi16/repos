using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LockBoxManager.Models
{
    [DataContract]
    public class LockBoxEntry
    {
        [DataMember]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [DataMember]
        public string Title { get; set; }
        
        [DataMember]
        public string Username { get; set; }
        
        [DataMember]
        public string Password { get; set; }
        
        [DataMember]
        public string Notes { get; set; }
        
        [DataMember]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public override string ToString() => Title;
    }

    [DataContract]
    public class LockBoxData
    {
        [DataMember]
        public List<LockBoxEntry> Entries { get; set; } = new List<LockBoxEntry>();
        
        [DataMember]
        public string Salt { get; set; }
    }
}
