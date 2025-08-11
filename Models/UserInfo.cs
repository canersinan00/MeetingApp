using System.ComponentModel.DataAnnotations;

namespace MeetingApp.Models
{
    public class UserInfo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Adınız ve Soyadınız boş bırakılamaz.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email adresiniz boş bırakılamaz.")]
        [EmailAddress]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Telefon numaranız boş bırakılamaz.")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Lütfen katılım durumunuzu seçiniz.")]
        public bool? WillAttend { get; set; }
    }
}