using System.Runtime.Serialization;

namespace _5_case
{
    [DataContract]
    public class tovar_zapis
    {
        [DataMember] public int id { get; set; }
        [DataMember] public string nazvanie_услуги { get; set; }
        [DataMember] public string opisanie_текст { get; set; }
        [DataMember] public decimal цена_руб { get; set; }
    }
}
