using System.ComponentModel.DataAnnotations;

namespace AI_asedQuizApplication.Models
{
    public class Login
    {
        public string email {  get; set; }

        public string password { get; set; }

        public string code { get; set; }

    }
}
