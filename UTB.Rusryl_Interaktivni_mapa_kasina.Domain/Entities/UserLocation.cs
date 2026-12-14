
using System.ComponentModel.DataAnnotations.Schema;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities
{
    public class UserLocation : Entity<int>
    {
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public IUser<int>? User { get; set; }

        [ForeignKey(nameof(Location))]
        public int LocationId { get; set; }
        public Location? Location { get; set; }
        public bool Visited { get; set; }
        public int CreatorId { get; set; }

    }
}
