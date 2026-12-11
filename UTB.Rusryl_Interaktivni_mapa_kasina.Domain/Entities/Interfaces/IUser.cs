
using System.ComponentModel.DataAnnotations.Schema;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces
{
    public interface IUser<TKey> : IEntity<TKey>
    {
        string? UserName { get; set; }
        string? Email { get; set; }
        string? FirstName { get; set; }
        string? LastName { get; set; }
        string? Address { get; set; }
        string? City { get; set; }
        string? ZipCode { get; set; }
        string? Country { get; set; }
        double? Balance { get; set; }
        [ForeignKey(nameof(Card))]
        int? CardId { get; set; }
        Card? Card { get; set; }
    }
}
