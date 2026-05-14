using System.Collections.Generic;
using System.Runtime.Serialization;

namespace _5_case
{
    [DataContract]
    public class ves_dannie_json
    {
        [DataMember] public List<user_zapis> users { get; set; }
        [DataMember] public List<tovar_zapis> tovars { get; set; }
        [DataMember] public List<korzina_zapis> korzina { get; set; }

        public ves_dannie_json()
        {
            users = new List<user_zapis>();
            tovars = new List<tovar_zapis>();
            korzina = new List<korzina_zapis>();
        }
    }
}
