using System;
using System.ComponentModel.DataAnnotations;

namespace IletisimProjesi.Models
{
    public class IletisimFormu
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçersiz e-posta.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Departman seçiniz.")]
        public string Departman { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj zorunludur.")]
        public string Mesaj { get; set; } = string.Empty;

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}