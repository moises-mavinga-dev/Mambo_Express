using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace Mambo_Express.Models.Entidades
{
    public class Usuario:IdentityUser
    {
       
        public string? NomeUsuario{  get; set; }
        public DateTime DataCriacao { get; set; }=DateTime.Now;
        //  relacionamento
     
    }
}
