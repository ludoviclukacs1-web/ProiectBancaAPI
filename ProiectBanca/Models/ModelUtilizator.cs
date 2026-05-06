using System.ComponentModel.DataAnnotations;

namespace ProiectBanca.Models;

public class ModelUtilizator
{
    
    public int Id{get; set;}
    [Required (ErrorMessage = "Campul este obligatoriu")]
    public string? Nume{get; set;}
    [Required(ErrorMessage = "Campul este obligatoriu")]
    public string? Prenume{get; set;}
    [Required(ErrorMessage = "Campul este obligatoriu")]
    [StringLength(10,MinimumLength = 8, ErrorMessage = "Campul trebuie sa fie de cel putin 8 caractere")]
    public string? Iban{get; set;}
    public bool Exista{get; set;}
   [ Required(ErrorMessage = "Campul este obligatoriu")]
    [StringLength(30, MinimumLength = 10 , ErrorMessage = "email-ul din minim 10 caractere")]
    public string? Email{get; set;}
    [Required(ErrorMessage = "Campul este obligatoriu")]
    [StringLength(20, MinimumLength =8,ErrorMessage = "Parola trebuie sa contina cel putin 8 caractere!")]
    public string? Parola{get; set;}
    public decimal Sold{get;set;}
    public decimal SoldEuro{get;set;}
    public decimal SoldLireSterline{get; set;}
}