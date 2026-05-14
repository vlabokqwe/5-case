using System.Runtime.Serialization;

namespace _5_case
{
    [DataContract]
    public class korzina_zapis
    {
        [DataMember] public int polzovatel_id { get; set; }
        [DataMember] public int tovar_id { get; set; }
        [DataMember] public int kolichestvo { get; set; }
    }
}
