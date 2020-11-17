using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Bumbo.DataAccess.Models;
using Bumbo.Web.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Bumbo.Web.ViewModels
{
    public class EmployeeUserViewModel
    {
        [Display(Name = "Voornaam")]
        [MaxLength(30)]
        public string FirstName { get; set; }
        [Display(Name = "Tussenvoegsel")]
        [MaxLength(8)]
        public string Infix { get; set; }
        [Display(Name = "Achternaam")]
        [MaxLength(30)]
        public string LastName { get; set; }
        [Display(Name = "Geboortedatum")]
        public DateTime BirthDate { get; set; }
        [Display(Name = "Postcode")]
        [MaxLength(7)]
        public string PostalCode { get; set; }
        [Display(Name = "Huisnummer")]
        [MaxLength(4)]
        public string HouseNumber { get; set; }
        [Display(Name = "Telefoonnummer")]
        [MaxLength(12)]
        public string PhoneNumber { get; set; }
        [MaxLength(45)]
        public string Email { get; set; }
        [Display(Name = "Datum indiensttreding")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd-MM-yyyy}")]
        public DateTime EmploymentDate { get; set; }
        [Display(Name = "Schaal")]
        [Range(0,99)]
        public int Scale { get; set; }
        [Display(Name = "Functie")]
        public string Function { get; set; }
        [Display(Name = "Wachtwoord")]
        public string Password { get; set; }
        [Display(Name = "Verifieer wachtwoord")]
        public string VerifyPassword { get; set; }
        
        public List<SelectListItem> Functions { get; set; } = new List<SelectListItem>();
    }
}