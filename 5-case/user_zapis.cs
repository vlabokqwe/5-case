using System.Runtime.Serialization;

namespace _5_case
{
    [DataContract]
    public class user_zapis
    {
        [DataMember] public int id { get; set; }
        [DataMember] public string еmail_polz { get; set; }
        [DataMember] public string fio_полное { get; set; }
        [DataMember] public string parol_sol { get; set; }
        [DataMember] public string parol_hash { get; set; }
        [DataMember] public string putь_к_фото { get; set; }
    }
}
