namespace VeloPortal.Application.DTOs.Authentication
{
    public class DtoCustomer
    {
        public long sup_user_id { get; set; }
        public string comcod { get; set; } = string.Empty;
        public string gencode { get; set; } = string.Empty;
        public string fullname { get; set; } = string.Empty;
        public string username { get; set; } = string.Empty;
        public string suser_email { get; set; } = string.Empty;
        public string cust_address { get; set; } = string.Empty;
        public string suser_phone { get; set; } = string.Empty;
        public string secondary_contact { get; set; } = string.Empty;
        public string tertiary_contact { get; set; } = string.Empty;
        public bool is_active { get; set; }
        public string acccode { get; set; } = string.Empty;
        public string units { get; set; } = string.Empty;
        public string user_role { get; set; } = string.Empty;
        public string rolename { get; set; } = string.Empty;    
        public int created_by { get; set; }
        public DateTime created_date { get; set; }
    }
}
