using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace Api_AgViagem.Models.Entidades
{
    public class Usuario:IdentityUser
    {
       
        public string? NomeUsuario{  get; set; }
        public DateTime DataCriacao { get; set; }=DateTime.Now;
        //  relacionamento
     
    }
}
